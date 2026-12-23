using System.Collections.Generic;
using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Inventory;
using HorrorFramework.Player;

namespace HorrorFramework.Story
{
    public enum ManifestationBehavior
    {
        CrawlAndFlee,    // Babak 1: Gumpalan Lidah (flee slowly around TVs so player corners & cuts)
        MirrorAndWeep,   // Babak 2: Boneka Kain Basah (stares & mimics; requires 3.5s hold while weeping)
        HideFromNoise    // Babak 3: Bayangan Anak Kecil (flees to alcove if player walks loudly; requires crouch!)
    }

    /// <summary>
    /// Interactive manifestation of Nara's shame that must be severed using Aksa's Surgical Scissors.
    /// </summary>
    public class ShameManifestation : MonoBehaviour, IHoldInteractable
    {
        [Header("Identity")]
        [SerializeField] private string manifestationName = "Gumpalan Lidah";
        [SerializeField] private string shameId = "shame_tongue";
        [SerializeField] private ManifestationBehavior behavior = ManifestationBehavior.CrawlAndFlee;
        [SerializeField] private ItemData severedItemReward;
        [SerializeField] private float holdDuration = 1.6f;
        [SerializeField] private bool triggerEmbraceDirectlyOnCut = false;

        [Header("Movement Bounds / Retreat Spots")]
        [SerializeField] private List<Transform> retreatAnchors = new List<Transform>();
        [SerializeField] private float moveSpeed = 1.85f;
        [SerializeField] private float fleeTriggerDistance = 4.2f;

        public float HoldDuration => holdDuration;
        public string HoldActionLabel => $"MEMOTONG {manifestationName.ToUpperInvariant()}...";

        private bool _severed;
        private int _currentAnchorIndex;
        private PlayerContext _player;
        private float _sobSoundCooldown;
        private float _noiseFleeCooldown;

        public void Configure(
            string displayName,
            string id,
            ManifestationBehavior mode,
            ItemData reward,
            float duration,
            List<Transform> anchors,
            bool triggerEmbraceOnCut = false)
        {
            manifestationName = displayName;
            shameId = id;
            behavior = mode;
            severedItemReward = reward;
            holdDuration = duration;
            retreatAnchors = anchors ?? new List<Transform>();
            triggerEmbraceDirectlyOnCut = triggerEmbraceOnCut;
        }

        private void Start()
        {
            _player = FindFirstObjectByType<PlayerContext>();
        }

        private void OnEnable()
        {
            NoiseSystem.OnNoiseEmitted += HandleNoise;
        }

        private void OnDisable()
        {
            NoiseSystem.OnNoiseEmitted -= HandleNoise;
        }

        private void Update()
        {
            if (_severed || _player == null) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;

            if (_sobSoundCooldown > 0f) _sobSoundCooldown -= Time.deltaTime;
            if (_noiseFleeCooldown > 0f) _noiseFleeCooldown -= Time.deltaTime;

            switch (behavior)
            {
                case ManifestationBehavior.CrawlAndFlee:
                    UpdateCrawlAndFlee();
                    break;

                case ManifestationBehavior.MirrorAndWeep:
                    // Does not attack — turns quietly to stare & mirror Nara's height/facing
                    Vector3 lookDir = _player.transform.position - transform.position;
                    lookDir.y = 0f;
                    if (lookDir.sqrMagnitude > 0.01f)
                    {
                        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 4f);
                    }
                    break;

                case ManifestationBehavior.HideFromNoise:
                    UpdateHideFromNoise();
                    break;
            }
        }

        private void UpdateCrawlAndFlee()
        {
            if (retreatAnchors.Count == 0) return;
            float distToPlayer = Vector3.Distance(transform.position, _player.transform.position);
            Transform target = retreatAnchors[_currentAnchorIndex];
            if (target == null) return;

            if (distToPlayer < fleeTriggerDistance && Vector3.Distance(transform.position, target.position) < 0.6f)
            {
                _currentAnchorIndex = (_currentAnchorIndex + 1) % retreatAnchors.Count;
                target = retreatAnchors[_currentAnchorIndex];
            }

            Vector3 flatTarget = new Vector3(target.position.x, transform.position.y, target.position.z);
            transform.position = Vector3.MoveTowards(transform.position, flatTarget, moveSpeed * Time.deltaTime);
        }

        private void UpdateHideFromNoise()
        {
            if (retreatAnchors.Count == 0) return;
            Transform target = retreatAnchors[_currentAnchorIndex];
            if (target == null) return;

            Vector3 flatTarget = new Vector3(target.position.x, transform.position.y, target.position.z);
            if (Vector3.Distance(transform.position, flatTarget) > 0.15f)
            {
                transform.position = Vector3.MoveTowards(transform.position, flatTarget, moveSpeed * 1.9f * Time.deltaTime);
            }
        }

        private void HandleNoise(NoiseEvent noise)
        {
            if (_severed || behavior != ManifestationBehavior.HideFromNoise || _noiseFleeCooldown > 0f)
                return;

            // Shadow child panics whenever player steps loudly (non-crouch) nearby!
            if (noise.Loudness >= 0.4f && Vector3.Distance(transform.position, noise.Position) <= 8.5f)
            {
                _noiseFleeCooldown = 2.5f;
                if (retreatAnchors.Count > 1)
                {
                    _currentAnchorIndex = (_currentAnchorIndex + 1) % retreatAnchors.Count;
                }
                PorcelainStateManager.Instance?.ShowSubtitle("Bayangan", "\"Maaf! Maaf! Jangan marah!\"", 2.6f);
                HorrorAudioManager.Instance?.PlayChildSob(transform.position, 1.15f);
            }
        }

        public bool CanInteract(PlayerContext context)
        {
            if (_severed) return false;
            if (PorcelainStateManager.Instance != null && !PorcelainStateManager.Instance.HasSurgicalScissors)
                return false;
            return true;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            if (behavior == ManifestationBehavior.HideFromNoise && context != null && context.Controller != null && !context.Controller.IsCrouching)
            {
                return $"Jongkok ({InputDevicePrompt.CrouchKey}) agar Bayangan tidak kabur, lalu tahan {InputDevicePrompt.InteractKey}";
            }
            return $"Tahan {InputDevicePrompt.InteractKey} — Potong {manifestationName} (Gunting Bedah)";
        }

        public void OnHoldTick(PlayerContext context, float normalizedProgress)
        {
            if (_sobSoundCooldown <= 0f)
            {
                _sobSoundCooldown = 0.85f;
                // In Babak 2, sobbing pitch gradually shifts closer to Nara's own voice as cut progresses!
                float pitch = behavior == ManifestationBehavior.MirrorAndWeep
                    ? Mathf.Lerp(0.85f, 1.18f, normalizedProgress)
                    : 1.0f;
                HorrorAudioManager.Instance?.PlayChildSob(transform.position, pitch);

                if (behavior == ManifestationBehavior.MirrorAndWeep && normalizedProgress > 0.45f)
                {
                    PorcelainStateManager.Instance?.ShowSubtitle("Nara", "(Suara isakan boneka ini... kenapa terdengar persis seperti suaraku sendiri?!)", 2.8f);
                }
            }
        }

        public void OnHoldCancelled()
        {
            // Player hesitated mid-cut
        }

        public void Interact(PlayerContext context)
        {
            if (_severed || context == null) return;
            _severed = true;

            HorrorAudioManager.Instance?.PlayScissorSnip(transform.position);

            if (triggerEmbraceDirectlyOnCut)
            {
                gameObject.SetActive(false);
                PorcelainStateManager.Instance?.TriggerAct3EmbraceAndSpotlight(transform.position);
                return;
            }

            if (severedItemReward != null && context.Inventory != null)
            {
                context.Inventory.AddItem(severedItemReward);
                GameManager.Instance?.ShowToast($"Terpotong: {severedItemReward.displayName}. Buang ke Lubang Pembuangan di Dapur!");
            }

            gameObject.SetActive(false);
        }
    }
}
