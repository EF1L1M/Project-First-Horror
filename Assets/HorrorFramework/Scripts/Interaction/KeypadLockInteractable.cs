using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Player;
using HorrorFramework.UI;

namespace HorrorFramework.Interaction
{
    /// <summary>
    /// Interactive 4-digit PIN Keypad puzzle that unlocks a linked door or secret supply alcove.
    /// Clue PINs are placed inside nearby story notes (NoteData).
    /// </summary>
    public class KeypadLockInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string keypadTitle = "Kunci Kombinasi 4-Digit";
        [SerializeField] private string correctPin = "1016";
        [SerializeField] private InteractableDoor targetDoor;
        [SerializeField] private GameObject targetBarrierToDisable;
        [SerializeField] private Renderer statusLedRenderer;

        public bool IsUnlocked { get; private set; }
        public string KeypadTitle => keypadTitle;
        public string CorrectPin => correctPin;

        private KeypadUI _keypadUI;

        public void Configure(string title, string pin, InteractableDoor door, GameObject barrier, Renderer led)
        {
            keypadTitle = title;
            correctPin = pin;
            targetDoor = door;
            targetBarrierToDisable = barrier;
            statusLedRenderer = led;
        }

        private void Start()
        {
            _keypadUI = FindFirstObjectByType<KeypadUI>();
            UpdateLedVisual();
        }

        public bool CanInteract(PlayerContext context) => !IsUnlocked;

        public string GetInteractPrompt(PlayerContext context)
        {
            return InputDevicePrompt.FormatInteract($"Masukkan Kode PIN ({keypadTitle})");
        }

        public void Interact(PlayerContext context)
        {
            if (IsUnlocked) return;
            if (_keypadUI == null) _keypadUI = FindFirstObjectByType<KeypadUI>();
            if (_keypadUI != null)
            {
                _keypadUI.OpenKeypad(this);
            }
        }

        public bool SubmitPin(string entered)
        {
            if (entered == correctPin)
            {
                IsUnlocked = true;
                UpdateLedVisual();
                HorrorAudioManager.Instance?.PlayFuseInsert(transform.position);
                if (targetDoor != null) targetDoor.SetOpenImmediate(true);
                if (targetBarrierToDisable != null) targetBarrierToDisable.SetActive(false);
                GameManager.Instance?.ShowToast($"Kode PIN benar ({correctPin}) — Pintu terbuka!");
                return true;
            }

            HorrorAudioManager.Instance?.PlayDoorLocked(transform.position);
            return false;
        }

        private void UpdateLedVisual()
        {
            if (statusLedRenderer == null || statusLedRenderer.material == null) return;
            Color c = IsUnlocked ? new Color(0.2f, 1f, 0.35f) : new Color(0.95f, 0.18f, 0.15f);
            statusLedRenderer.material.color = c;
            if (statusLedRenderer.material.HasProperty("_EmissionColor"))
            {
                statusLedRenderer.material.EnableKeyword("_EMISSION");
                statusLedRenderer.material.SetColor("_EmissionColor", c * 2.2f);
            }
        }
    }
}
