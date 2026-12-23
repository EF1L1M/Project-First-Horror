using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;

namespace HorrorFramework.Story.Jilid2
{
    public enum OpticalIllusionKind
    {
        HiddenDoor,     // Looks like solid wall until Tear Vision reveals glowing passage
        HiddenLightTrap // Invisible white trap in Cathedral revealed by Tear Vision; hurts & triggers alarm if stepped in
    }

    /// <summary>
    /// Aksa's Optical Illusion: invisible to "perfect" eyes, revealed ONLY through Nara's Tear Refraction Vision.
    /// </summary>
    public class OpticalIllusionObject : MonoBehaviour, IInteractable
    {
        [SerializeField] private OpticalIllusionKind kind = OpticalIllusionKind.HiddenDoor;
        [SerializeField] private Renderer targetRenderer;
        [SerializeField] private Collider solidCollider;
        [SerializeField] private Color normalColor = new Color(0.84f, 0.86f, 0.9f);
        [SerializeField] private Color revealedEmission = new Color(0.35f, 0.78f, 1f);

        private bool _opened;
        private float _trapCooldown;

        public void Configure(OpticalIllusionKind illusionKind, Renderer rend, Collider col)
        {
            kind = illusionKind;
            targetRenderer = rend;
            solidCollider = col;
        }

        private void Start()
        {
            if (targetRenderer == null) targetRenderer = GetComponent<Renderer>();
            if (solidCollider == null) solidCollider = GetComponent<Collider>();
            if (Jilid2StateManager.Instance != null)
            {
                Jilid2StateManager.Instance.OnTearVisionChanged += ApplyVisionState;
                ApplyVisionState(Jilid2StateManager.Instance.TearVisionActive);
            }
        }

        private void OnDestroy()
        {
            if (Jilid2StateManager.Instance != null)
            {
                Jilid2StateManager.Instance.OnTearVisionChanged -= ApplyVisionState;
            }
        }

        private void Update()
        {
            if (_trapCooldown > 0f) _trapCooldown -= Time.deltaTime;
        }

        private void ApplyVisionState(bool tearVisionOn)
        {
            if (_opened || targetRenderer == null) return;

            if (kind == OpticalIllusionKind.HiddenLightTrap)
            {
                targetRenderer.enabled = tearVisionOn;
                if (tearVisionOn && targetRenderer.material != null && targetRenderer.material.HasProperty("_EmissionColor"))
                {
                    targetRenderer.material.EnableKeyword("_EMISSION");
                    targetRenderer.material.SetColor("_EmissionColor", new Color(1f, 0.25f, 0.25f) * 2.5f);
                }
                return;
            }

            // HiddenDoor: glows cyan-blue with translucent refraction when Tear Vision is active!
            if (targetRenderer.material != null)
            {
                targetRenderer.material.color = tearVisionOn ? new Color(0.35f, 0.7f, 0.95f) : normalColor;
                if (targetRenderer.material.HasProperty("_EmissionColor"))
                {
                    if (tearVisionOn)
                    {
                        targetRenderer.material.EnableKeyword("_EMISSION");
                        targetRenderer.material.SetColor("_EmissionColor", revealedEmission * 1.8f);
                    }
                    else
                    {
                        targetRenderer.material.SetColor("_EmissionColor", Color.black);
                    }
                }
            }
        }

        public bool CanInteract(PlayerContext context)
        {
            return kind == OpticalIllusionKind.HiddenDoor && !_opened;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            bool revealed = Jilid2StateManager.Instance != null && Jilid2StateManager.Instance.TearVisionActive;
            return revealed
                ? InputDevicePrompt.FormatInteract("Tembus Pintu Ilusi Optik Aksa")
                : $"Tembok Solid (Aktifkan Penglihatan Air Mata {InputDevicePrompt.TearVisionKey} untuk melihat ilusi)";
        }

        public void Interact(PlayerContext context)
        {
            if (kind != OpticalIllusionKind.HiddenDoor || _opened) return;
            bool revealed = Jilid2StateManager.Instance != null && Jilid2StateManager.Instance.TearVisionActive;
            if (!revealed)
            {
                HorrorAudioManager.Instance?.PlayDoorLocked(transform.position);
                return;
            }

            _opened = true;
            HorrorAudioManager.Instance?.PlayDoorCreak(transform.position);
            gameObject.SetActive(false);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (kind != OpticalIllusionKind.HiddenLightTrap || _trapCooldown > 0f) return;
            if (!other.CompareTag("Player")) return;

            _trapCooldown = 3.0f;
            HorrorAudioManager.Instance?.PlayOverseerAlarm(transform.position);
            NoiseSystem.EmitNoise(transform.position, 24f, 1.5f, NoiseType.Generator);
            var vitals = other.GetComponentInParent<PlayerVitals>();
            if (vitals != null)
            {
                vitals.TakeDamage(1, transform.position, transform.position + Vector3.up);
            }
            Jilid2StateManager.Instance?.ShowSubtitle("Nara", "(Jebakan cahaya Aksa! Aktifkan Penglihatan Air Mata agar bisa melihatnya!)", 3.5f);
        }
    }
}
