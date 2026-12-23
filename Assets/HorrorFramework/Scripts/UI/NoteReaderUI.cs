using UnityEngine;
using UnityEngine.UI;
using HorrorFramework.Core;
using HorrorFramework.Inventory;

namespace HorrorFramework.UI
{
    /// <summary>
    /// Full-screen document overlay for reading story notes found in the world.
    /// </summary>
    public class NoteReaderUI : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text titleText;
        [SerializeField] private Text authorText;
        [SerializeField] private Text bodyText;
        [SerializeField] private Text closeHintText;
        [SerializeField] private Button closeButton;

        public void Configure(GameObject root, Text title, Text author, Text body, Text hint, Button closeBtn)
        {
            panelRoot = root;
            titleText = title;
            authorText = author;
            bodyText = body;
            closeHintText = hint;
            closeButton = closeBtn;
        }

        private void Start()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(() => GameManager.Instance?.CloseNote());
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnNoteOpened += ShowNote;
                GameManager.Instance.OnNoteClosed += HideNote;
            }

            if (panelRoot != null) panelRoot.SetActive(false);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnNoteOpened -= ShowNote;
                GameManager.Instance.OnNoteClosed -= HideNote;
            }
        }

        private void ShowNote(NoteData note)
        {
            if (note == null || panelRoot == null) return;
            if (titleText != null) titleText.text = note.title;
            if (authorText != null) authorText.text = $"— {note.author}";
            if (bodyText != null) bodyText.text = note.bodyText;
            if (closeHintText != null)
                closeHintText.text = $"Press {InputDevicePrompt.InteractKey} or {InputDevicePrompt.PauseKey} to close";

            panelRoot.SetActive(true);
        }

        private void HideNote()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
        }
    }
}
