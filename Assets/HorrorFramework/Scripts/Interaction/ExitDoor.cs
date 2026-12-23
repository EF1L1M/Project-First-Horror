using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Player;

namespace HorrorFramework.Interaction
{
    /// <summary>
    /// Escape objective door unlocked once the Generator / FuseBox is powered.
    /// </summary>
    public class ExitDoor : MonoBehaviour, IInteractable
    {
        [SerializeField] private Renderer statusBeaconRenderer;
        [SerializeField] private Light statusBeaconLight;

        public bool IsPowered { get; private set; }

        private void Start()
        {
            UpdateBeaconVisual();
        }

        public void Configure(Renderer beaconRenderer, Light beaconLight)
        {
            statusBeaconRenderer = beaconRenderer;
            statusBeaconLight = beaconLight;
        }

        public void SetPowered(bool powered)
        {
            IsPowered = powered;
            UpdateBeaconVisual();
        }

        private void UpdateBeaconVisual()
        {
            Color c = IsPowered ? new Color(0.15f, 1f, 0.35f) : new Color(0.95f, 0.12f, 0.12f);

            if (statusBeaconLight != null)
            {
                statusBeaconLight.color = c;
                statusBeaconLight.intensity = IsPowered ? 4.0f : 2.2f;
            }

            if (statusBeaconRenderer != null && statusBeaconRenderer.material != null)
            {
                statusBeaconRenderer.material.color = c;
                if (statusBeaconRenderer.material.HasProperty("_EmissionColor"))
                {
                    statusBeaconRenderer.material.EnableKeyword("_EMISSION");
                    statusBeaconRenderer.material.SetColor("_EmissionColor", c * 2.5f);
                }
            }
        }

        public bool CanInteract(PlayerContext context) => true;

        public string GetInteractPrompt(PlayerContext context)
        {
            return IsPowered
                ? InputDevicePrompt.FormatInteract("Open Exit Airlock & ESCAPE")
                : "Exit Sealed - Restore Generator Power First";
        }

        public void Interact(PlayerContext context)
        {
            if (!IsPowered)
            {
                HorrorAudioManager.Instance?.PlayDoorLocked(transform.position);
                GameManager.Instance?.ShowToast("No power! Insert 3 Fuses and start the Generator first.");
                return;
            }

            GameManager.Instance?.TriggerVictory();
        }
    }
}
