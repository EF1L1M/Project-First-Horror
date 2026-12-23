using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using HorrorFramework.Core;
using HorrorFramework.Story.Jilid3;

namespace HorrorFramework.UI
{
    /// <summary>
    /// Final Trilogy Decision Overlay (Phase 3 of Babak 4):
    /// Offers Ending 1 (Putih), Ending 2 (Hitam), and True Ending 3 (Retakan Emas / Kintsugi).
    /// </summary>
    public class FinalEndingChoiceUI : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text statusSummaryText;
        [SerializeField] private Button whiteEndingButton;
        [SerializeField] private Button blackEndingButton;
        [SerializeField] private Button goldenEndingButton;
        [SerializeField] private Text goldenEndingLabel;

        public void Configure(GameObject root, Text summary, Button whiteBtn, Button blackBtn, Button goldBtn, Text goldLbl)
        {
            panelRoot = root;
            statusSummaryText = summary;
            whiteEndingButton = whiteBtn;
            blackEndingButton = blackBtn;
            goldenEndingButton = goldBtn;
            goldenEndingLabel = goldLbl;
        }

        private void Start()
        {
            if (whiteEndingButton != null)
                whiteEndingButton.onClick.AddListener(() => ChooseEnding(TrilogyEndingType.White_SoullessPeace));
            if (blackEndingButton != null)
                blackEndingButton.onClick.AddListener(() => ChooseEnding(TrilogyEndingType.Black_DrownedInMud));
            if (goldenEndingButton != null)
                goldenEndingButton.onClick.AddListener(() => ChooseEnding(TrilogyEndingType.GoldenCracks_Whole));

            if (panelRoot != null) panelRoot.SetActive(false);
        }

        public void ShowFinalTrilogyChoices()
        {
            if (panelRoot == null || Jilid3StateManager.Instance == null) return;

            var j3 = Jilid3StateManager.Instance;
            bool trueUnlocked = j3.CanUnlockTrueEnding;

            if (statusSummaryText != null)
            {
                statusSummaryText.text =
                    $"Jangkar Ingatan Terselamatkan: {j3.SavedMemoryAnchors}/3   |   " +
                    $"Rahasia Balik Takhta: {(j3.FoundAksaChildTruth ? "TERUNGKAP" : "TERLEWAT")}";
            }

            if (goldenEndingButton != null)
            {
                goldenEndingButton.interactable = trueUnlocked;
            }
            if (goldenEndingLabel != null)
            {
                goldenEndingLabel.text = trueUnlocked
                    ? "[TRUE ENDING: RETAKAN EMAS] Jatuhkan Gunting & Jarum — Rangkul Aksa dan Ampas"
                    : "[TERKUNCI] Retakan Emas (Butuh ≥2 Jangkar Ingatan + Rahasia Balik Takhta)";
            }

            GameManager.Instance?.SetState(GameState.ReadingNote);
            panelRoot.SetActive(true);

            if (EventSystem.current != null)
            {
                GameObject first = trueUnlocked && goldenEndingButton != null
                    ? goldenEndingButton.gameObject
                    : whiteEndingButton?.gameObject;
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(first);
            }
        }

        private void ChooseEnding(TrilogyEndingType ending)
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            GameManager.Instance?.SetState(GameState.Playing);
            Jilid3StateManager.Instance?.ResolveTrilogyEnding(ending);
        }
    }
}
