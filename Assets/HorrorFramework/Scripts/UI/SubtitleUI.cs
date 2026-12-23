using UnityEngine;
using UnityEngine.UI;
using HorrorFramework.Story;

namespace HorrorFramework.UI
{
    /// <summary>
    /// Displays story subtitles/monologues (Nara, Aksa, Ampas) and Hold-to-Interact progress ring/bar.
    /// </summary>
    public class SubtitleUI : MonoBehaviour
    {
        [SerializeField] private CanvasGroup subtitleGroup;
        [SerializeField] private Text speakerText;
        [SerializeField] private Text lineText;

        [Header("Hold-to-Interact Bar (e.g. Boneka Kain Basah)")]
        [SerializeField] private GameObject holdBarRoot;
        [SerializeField] private Image holdBarFill;
        [SerializeField] private Text holdBarLabel;

        private float _subtitleTimer;

        public void Configure(CanvasGroup grp, Text speaker, Text line, GameObject holdRoot, Image holdFill, Text holdLbl)
        {
            subtitleGroup = grp;
            speakerText = speaker;
            lineText = line;
            holdBarRoot = holdRoot;
            holdBarFill = holdFill;
            holdBarLabel = holdLbl;
        }

        private void Start()
        {
            if (PorcelainStateManager.Instance != null)
            {
                PorcelainStateManager.Instance.OnSubtitleRequested += ShowSubtitle;
            }
            if (subtitleGroup != null) subtitleGroup.alpha = 0f;
            if (holdBarRoot != null) holdBarRoot.SetActive(false);
        }

        private void OnDestroy()
        {
            if (PorcelainStateManager.Instance != null)
            {
                PorcelainStateManager.Instance.OnSubtitleRequested -= ShowSubtitle;
            }
        }

        private void Update()
        {
            if (_subtitleTimer > 0f && subtitleGroup != null)
            {
                _subtitleTimer -= Time.unscaledDeltaTime;
                subtitleGroup.alpha = Mathf.Clamp01(_subtitleTimer * 1.5f);
            }
        }

        public void ShowSubtitle(string speaker, string line, Color color, float duration)
        {
            if (speakerText != null)
            {
                speakerText.text = speaker.ToUpperInvariant();
                speakerText.color = color;
            }
            if (lineText != null)
            {
                lineText.fontSize = HorrorFramework.Core.SettingsManager.SubtitleFontSize;
                lineText.text = line;
            }
            if (subtitleGroup != null) subtitleGroup.alpha = 1f;
            _subtitleTimer = Mathf.Max(2f, duration);
        }

        public void UpdateHoldProgress(bool active, float normalized, string label = "")
        {
            if (holdBarRoot != null) holdBarRoot.SetActive(active);
            if (!active) return;
            if (holdBarFill != null) holdBarFill.fillAmount = Mathf.Clamp01(normalized);
            if (holdBarLabel != null) holdBarLabel.text = label;
        }
    }
}
