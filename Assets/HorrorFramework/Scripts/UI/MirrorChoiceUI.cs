using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using HorrorFramework.Core;

namespace HorrorFramework.UI
{
    /// <summary>
    /// Interactive Prologue Mirror UI ("Susun Wajah Baru"):
    /// Player selects Posture, Calm Voice, and Tearless Gaze while Aksa's reflection desyncs.
    /// </summary>
    public class MirrorChoiceUI : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text promptHeaderText;
        [SerializeField] private Text stepDescriptionText;
        [SerializeField] private Button optionAButton;
        [SerializeField] private Text optionALabel;
        [SerializeField] private Button optionBButton;
        [SerializeField] private Text optionBLabel;

        private int _stepIndex;
        private Action<int> _onStepChosen;
        private Action _onAllStepsComplete;

        private readonly (string desc, string optA, string optB)[] _steps =
        {
            ("Langkah 1/3 — Postur Tubuh di Cermin Retak:", "Tegakkan bahu. Jangan terlihat gemetar.", "Kunci rahang. Sembunyikan rasa takut."),
            ("Langkah 2/3 — Suara yang Terdengar:", "Latih suara tenang tanpa gagap.", "Bisikkan kalimat yang sempurna dan dingin."),
            ("Langkah 3/3 — Tatapan Mata:", "Hapus semua air mata dari wajahmu.", "Tatap lurus tanpa berkedip hingga pantulan tersenyum.")
        };

        public void Configure(GameObject root, Text header, Text desc, Button btnA, Text lblA, Button btnB, Text lblB)
        {
            panelRoot = root;
            promptHeaderText = header;
            stepDescriptionText = desc;
            optionAButton = btnA;
            optionALabel = lblA;
            optionBButton = btnB;
            optionBLabel = lblB;
        }

        private void Start()
        {
            if (optionAButton != null) optionAButton.onClick.AddListener(AdvanceStep);
            if (optionBButton != null) optionBButton.onClick.AddListener(AdvanceStep);
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        public void BeginMirrorCreation(Action<int> onStepChosen, Action onComplete)
        {
            _stepIndex = 0;
            _onStepChosen = onStepChosen;
            _onAllStepsComplete = onComplete;
            GameManager.Instance?.SetState(GameState.ReadingNote);
            RefreshStepUI();
            if (panelRoot != null) panelRoot.SetActive(true);
            if (EventSystem.current != null && optionAButton != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(optionAButton.gameObject);
            }
        }

        private void AdvanceStep()
        {
            _stepIndex++;
            _onStepChosen?.Invoke(_stepIndex);

            if (_stepIndex >= _steps.Length)
            {
                if (panelRoot != null) panelRoot.SetActive(false);
                GameManager.Instance?.SetState(GameState.Playing);
                _onAllStepsComplete?.Invoke();
                return;
            }

            RefreshStepUI();
        }

        private void RefreshStepUI()
        {
            var step = _steps[_stepIndex];
            if (promptHeaderText != null) promptHeaderText.text = "SUSUN WAJAH BARU";
            if (stepDescriptionText != null) stepDescriptionText.text = step.desc;
            if (optionALabel != null) optionALabel.text = step.optA;
            if (optionBLabel != null) optionBLabel.text = step.optB;
        }
    }
}
