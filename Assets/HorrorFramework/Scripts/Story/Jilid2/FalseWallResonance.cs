using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;

namespace HorrorFramework.Story.Jilid2
{
    /// <summary>
    /// Babak 1 False Brick Wall: impenetrable until Nara stitches back the Trembling Hand.
    /// Hand tremors resonate with the airflow behind the fake wall, revealing and crumbling the secret passage.
    /// </summary>
    public class FalseWallResonance : MonoBehaviour, IInteractable
    {
        [SerializeField] private float resonanceDistance = 5.5f;
        [SerializeField] private Renderer wallRenderer;
        [SerializeField] private bool advanceToAct2OnOpen = true;

        private PlayerContext _player;
        private bool _opened;
        private float _humCooldown;

        public void Configure(Renderer rend, bool advanceAct2 = true)
        {
            wallRenderer = rend;
            advanceToAct2OnOpen = advanceAct2;
        }

        private void Start()
        {
            _player = FindFirstObjectByType<PlayerContext>();
            if (wallRenderer == null) wallRenderer = GetComponent<Renderer>();
        }

        private void Update()
        {
            if (_opened || _player == null || Jilid2StateManager.Instance == null) return;
            if (!Jilid2StateManager.Instance.HasTremblingHand) return;

            float dist = Vector3.Distance(transform.position, _player.transform.position);
            if (dist <= resonanceDistance)
            {
                float strength = 1f - Mathf.Clamp01(dist / resonanceDistance);
                Jilid2StateManager.Instance.SetResonanceProximity(strength);

                if (wallRenderer != null && wallRenderer.material != null && wallRenderer.material.HasProperty("_EmissionColor"))
                {
                    wallRenderer.material.EnableKeyword("_EMISSION");
                    wallRenderer.material.SetColor("_EmissionColor", new Color(0.85f, 0.55f, 0.25f) * (strength * 1.4f));
                }

                _humCooldown -= Time.deltaTime;
                if (_humCooldown <= 0f)
                {
                    _humCooldown = 1.6f;
                    HorrorAudioManager.Instance?.PlayResonanceHum(transform.position);
                }
            }
        }

        public bool CanInteract(PlayerContext context) => !_opened;

        public string GetInteractPrompt(PlayerContext context)
        {
            if (Jilid2StateManager.Instance != null && Jilid2StateManager.Instance.HasTremblingHand)
            {
                return InputDevicePrompt.FormatInteract("Tempelkan Tangan Gemetar & Runtuhkan Dinding Palsu");
            }
            return "Dinding Bata Rapat (Tidak ada celah yang terlihat...)";
        }

        public void Interact(PlayerContext context)
        {
            if (_opened) return;
            if (Jilid2StateManager.Instance == null || !Jilid2StateManager.Instance.HasTremblingHand)
            {
                HorrorAudioManager.Instance?.PlayDoorLocked(transform.position);
                Jilid2StateManager.Instance?.ShowSubtitle("Nara", "(Buntu... tanganku terlalu kaku untuk merasakan celah di balik tembok ini.)", 3.5f);
                return;
            }

            _opened = true;
            HorrorAudioManager.Instance?.PlayDoorCreak(transform.position);
            if (advanceToAct2OnOpen)
            {
                Jilid2StateManager.Instance.SetAct(Jilid2Act.Act2_SaltTearPool);
            }
            gameObject.SetActive(false);
        }
    }
}
