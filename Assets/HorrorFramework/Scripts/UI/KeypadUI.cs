using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;

namespace HorrorFramework.UI
{
    /// <summary>
    /// Interactive 4-digit PIN Keypad UI supporting Mouse clicks and Gamepad D-Pad/A navigation.
    /// </summary>
    public class KeypadUI : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text titleText;
        [SerializeField] private Text pinDisplayText;
        [SerializeField] private Text statusText;
        [SerializeField] private Button[] digitButtons; // 0..9
        [SerializeField] private Button clearButton;
        [SerializeField] private Button submitButton;
        [SerializeField] private Button closeButton;

        private KeypadLockInteractable _activeLock;
        private string _entered = string.Empty;

        public void Configure(GameObject root, Text title, Text display, Text status, Button[] digits, Button clearBtn, Button submitBtn, Button closeBtn)
        {
            panelRoot = root;
            titleText = title;
            pinDisplayText = display;
            statusText = status;
            digitButtons = digits;
            clearButton = clearBtn;
            submitButton = submitBtn;
            closeButton = closeBtn;
        }

        private void Start()
        {
            if (digitButtons != null)
            {
                for (int i = 0; i < digitButtons.Length; i++)
                {
                    int digit = i;
                    if (digitButtons[i] != null)
                        digitButtons[i].onClick.AddListener(() => AppendDigit(digit));
                }
            }
            if (clearButton != null) clearButton.onClick.AddListener(ClearPin);
            if (submitButton != null) submitButton.onClick.AddListener(TrySubmit);
            if (closeButton != null) closeButton.onClick.AddListener(CloseKeypad);

            if (panelRoot != null) panelRoot.SetActive(false);
        }

        public void OpenKeypad(KeypadLockInteractable lockTarget)
        {
            if (lockTarget == null || panelRoot == null) return;
            _activeLock = lockTarget;
            _entered = string.Empty;
            if (titleText != null) titleText.text = lockTarget.KeypadTitle.ToUpperInvariant();
            if (statusText != null) statusText.text = "Masukkan 4 digit kode (cari petunjuk di catatan).";
            RefreshDisplay();

            GameManager.Instance?.SetState(GameState.ReadingNote);
            panelRoot.SetActive(true);

            if (EventSystem.current != null && digitButtons != null && digitButtons.Length > 1 && digitButtons[1] != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(digitButtons[1].gameObject);
            }
        }

        public void CloseKeypad()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            _activeLock = null;
            GameManager.Instance?.SetState(GameState.Playing);
        }

        private void AppendDigit(int d)
        {
            if (_entered.Length >= 4) return;
            _entered += d.ToString();
            HorrorAudioManager.Instance?.PlayFlashlightClick();
            RefreshDisplay();
        }

        private void ClearPin()
        {
            _entered = string.Empty;
            if (statusText != null) statusText.text = "";
            RefreshDisplay();
        }

        private void TrySubmit()
        {
            if (_activeLock == null) return;
            if (_activeLock.SubmitPin(_entered))
            {
                CloseKeypad();
            }
            else
            {
                if (statusText != null) statusText.text = "KODE SALAH! Coba lagi.";
                _entered = string.Empty;
                RefreshDisplay();
            }
        }

        private void RefreshDisplay()
        {
            if (pinDisplayText == null) return;
            string padded = _entered.PadRight(4, '_');
            pinDisplayText.text = $"{padded[0]}  {padded[1]}  {padded[2]}  {padded[3]}";
        }
    }
}
