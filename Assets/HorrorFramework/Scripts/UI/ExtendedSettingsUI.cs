using UnityEngine;
using UnityEngine.UI;
using HorrorFramework.Core;
using HorrorFramework.Input;

namespace HorrorFramework.UI
{
    /// <summary>
    /// Full Beta Settings panel with Graphics (Resolution, Fullscreen, VSync, Quality, FPS Cap, FOV),
    /// interactive Gamma/Brightness Calibration preview, Accessibility (Subtitle Size, Reduce Motion),
    /// and Interactive Key Rebinding via Unity New Input System.
    /// </summary>
    public class ExtendedSettingsUI : MonoBehaviour
    {
        [Header("Tab Panels")]
        [SerializeField] private GameObject audioTabPanel;
        [SerializeField] private GameObject graphicsTabPanel;
        [SerializeField] private GameObject accessTabPanel;
        [SerializeField] private Button audioTabBtn;
        [SerializeField] private Button graphicsTabBtn;
        [SerializeField] private Button accessTabBtn;

        [Header("Graphics & Gamma Calibration")]
        [SerializeField] private Button resolutionCycleBtn;
        [SerializeField] private Text resolutionLabel;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Toggle vsyncToggle;
        [SerializeField] private Button qualityCycleBtn;
        [SerializeField] private Text qualityLabel;
        [SerializeField] private Button fpsCapCycleBtn;
        [SerializeField] private Text fpsCapLabel;
        [SerializeField] private Slider fovSlider;
        [SerializeField] private Text fovValueText;
        [SerializeField] private Slider gammaSlider;
        [SerializeField] private Text gammaValueText;
        [SerializeField] private Image gammaPreviewDarkBox;
        [SerializeField] private Image gammaPreviewMidBox;

        [Header("Accessibility & Key Rebinding")]
        [SerializeField] private Button subtitleSizeBtn;
        [SerializeField] private Text subtitleSizeLabel;
        [SerializeField] private Toggle reduceMotionToggle;
        [SerializeField] private Button[] rebindButtons;
        [SerializeField] private Text[] rebindButtonLabels;
        [SerializeField] private Button resetBindingsBtn;

        private static readonly string[] RebindActionNames =
        {
            "Interact", "Flashlight", "Crouch", "SprintHold", "HoldBreath", "TearVision"
        };
        private static readonly string[] RebindDisplayNames =
        {
            "Interaksi", "Senter", "Jongkok", "Lari (Sprint)", "Tahan Napas", "Air Mata"
        };
        private static readonly int[] FpsOptions = { 0, 60, 120, 144 };

        private Resolution[] _resolutions;
        private int _resIndex;
        private int _fpsIndex;
        private PlayerInputHandler _inputHandler;

        public void ConfigureTabs(GameObject audioP, GameObject gfxP, GameObject accP, Button aBtn, Button gBtn, Button accBtn)
        {
            audioTabPanel = audioP;
            graphicsTabPanel = gfxP;
            accessTabPanel = accP;
            audioTabBtn = aBtn;
            graphicsTabBtn = gBtn;
            accessTabBtn = accBtn;
        }

        public void ConfigureGraphics(Button resBtn, Text resLbl, Toggle fs, Toggle vs, Button qBtn, Text qLbl, Button fpsBtn, Text fpsLbl,
            Slider fov, Text fovTxt, Slider gam, Text gamTxt, Image darkPrev, Image midPrev)
        {
            resolutionCycleBtn = resBtn; resolutionLabel = resLbl;
            fullscreenToggle = fs; vsyncToggle = vs;
            qualityCycleBtn = qBtn; qualityLabel = qLbl;
            fpsCapCycleBtn = fpsBtn; fpsCapLabel = fpsLbl;
            fovSlider = fov; fovValueText = fovTxt;
            gammaSlider = gam; gammaValueText = gamTxt;
            gammaPreviewDarkBox = darkPrev; gammaPreviewMidBox = midPrev;
        }

        public void ConfigureAccessibility(Button subBtn, Text subLbl, Toggle redMot, Button[] rebBtns, Text[] rebLbls, Button resetBtn)
        {
            subtitleSizeBtn = subBtn; subtitleSizeLabel = subLbl;
            reduceMotionToggle = redMot;
            rebindButtons = rebBtns; rebindButtonLabels = rebLbls;
            resetBindingsBtn = resetBtn;
        }

        private void Start()
        {
            _resolutions = Screen.resolutions != null && Screen.resolutions.Length > 0
                ? Screen.resolutions
                : new[] { new Resolution { width = 1920, height = 1080 }, new Resolution { width = 1280, height = 720 } };
            _resIndex = _resolutions.Length - 1;
            _inputHandler = FindFirstObjectByType<PlayerInputHandler>();

            if (audioTabBtn != null) audioTabBtn.onClick.AddListener(() => ShowTab(0));
            if (graphicsTabBtn != null) graphicsTabBtn.onClick.AddListener(() => ShowTab(1));
            if (accessTabBtn != null) accessTabBtn.onClick.AddListener(() => ShowTab(2));

            BindGraphics();
            BindAccessibility();
            ShowTab(0);
        }

        private void ShowTab(int index)
        {
            if (audioTabPanel != null) audioTabPanel.SetActive(index == 0);
            if (graphicsTabPanel != null) graphicsTabPanel.SetActive(index == 1);
            if (accessTabPanel != null) accessTabPanel.SetActive(index == 2);
            if (index == 2) RefreshRebindLabels();
        }

        private void BindGraphics()
        {
            if (resolutionCycleBtn != null)
            {
                resolutionCycleBtn.onClick.AddListener(() =>
                {
                    _resIndex = (_resIndex + 1) % _resolutions.Length;
                    Resolution r = _resolutions[_resIndex];
                    SettingsManager.SetResolution(r.width, r.height, SettingsManager.IsFullscreen);
                    RefreshGraphicsLabels();
                });
            }
            if (fullscreenToggle != null)
            {
                fullscreenToggle.SetIsOnWithoutNotify(SettingsManager.IsFullscreen);
                fullscreenToggle.onValueChanged.AddListener(SettingsManager.SetFullscreen);
            }
            if (vsyncToggle != null)
            {
                vsyncToggle.SetIsOnWithoutNotify(SettingsManager.VSyncEnabled);
                vsyncToggle.onValueChanged.AddListener(SettingsManager.SetVSync);
            }
            if (qualityCycleBtn != null)
            {
                qualityCycleBtn.onClick.AddListener(() =>
                {
                    int count = Mathf.Max(1, QualitySettings.names.Length);
                    SettingsManager.SetQualityLevel((SettingsManager.QualityLevelIndex + 1) % count);
                    RefreshGraphicsLabels();
                });
            }
            if (fpsCapCycleBtn != null)
            {
                fpsCapCycleBtn.onClick.AddListener(() =>
                {
                    _fpsIndex = (_fpsIndex + 1) % FpsOptions.Length;
                    SettingsManager.SetTargetFps(FpsOptions[_fpsIndex]);
                    RefreshGraphicsLabels();
                });
            }
            if (fovSlider != null)
            {
                fovSlider.SetValueWithoutNotify(SettingsManager.FieldOfView);
                fovSlider.onValueChanged.AddListener(v =>
                {
                    SettingsManager.SetFieldOfView(v);
                    RefreshGraphicsLabels();
                });
            }
            if (gammaSlider != null)
            {
                gammaSlider.SetValueWithoutNotify(SettingsManager.GammaOffset);
                gammaSlider.onValueChanged.AddListener(v =>
                {
                    SettingsManager.SetGammaOffset(v);
                    RefreshGraphicsLabels();
                });
            }
            RefreshGraphicsLabels();
        }

        private void RefreshGraphicsLabels()
        {
            if (resolutionLabel != null && _resolutions != null && _resolutions.Length > 0)
            {
                Resolution r = _resolutions[_resIndex];
                resolutionLabel.text = $"Resolusi: {r.width} x {r.height}";
            }
            if (qualityLabel != null)
            {
                string qName = QualitySettings.names.Length > SettingsManager.QualityLevelIndex
                    ? QualitySettings.names[SettingsManager.QualityLevelIndex]
                    : "Standard";
                qualityLabel.text = $"Kualitas Grafis: {qName}";
            }
            if (fpsCapLabel != null)
            {
                fpsCapLabel.text = SettingsManager.TargetFps > 0 ? $"Batas FPS: {SettingsManager.TargetFps}" : "Batas FPS: Tanpa Batas";
            }
            if (fovValueText != null)
            {
                fovValueText.text = $"FOV: {SettingsManager.FieldOfView:F0}°";
            }
            if (gammaValueText != null)
            {
                gammaValueText.text = $"Gamma / Kecerahan: {(SettingsManager.GammaOffset >= 0 ? "+" : "")}{SettingsManager.GammaOffset:F2} EV";
            }
            // Live Gamma Calibration visual contrast preview
            float gNorm = Mathf.InverseLerp(-0.8f, 1.4f, SettingsManager.GammaOffset);
            if (gammaPreviewDarkBox != null)
            {
                float d = Mathf.Lerp(0.02f, 0.24f, gNorm);
                gammaPreviewDarkBox.color = new Color(d, d, d + 0.01f, 1f);
            }
            if (gammaPreviewMidBox != null)
            {
                float m = Mathf.Lerp(0.14f, 0.52f, gNorm);
                gammaPreviewMidBox.color = new Color(m, m, m + 0.01f, 1f);
            }
        }

        private void BindAccessibility()
        {
            if (subtitleSizeBtn != null)
            {
                subtitleSizeBtn.onClick.AddListener(() =>
                {
                    int next = ((int)SettingsManager.SubtitleSize + 1) % 3;
                    SettingsManager.SetSubtitleSize((SubtitleSizeMode)next);
                    RefreshAccessibilityLabels();
                });
            }
            if (reduceMotionToggle != null)
            {
                reduceMotionToggle.SetIsOnWithoutNotify(SettingsManager.ReduceMotion);
                reduceMotionToggle.onValueChanged.AddListener(SettingsManager.SetReduceMotion);
            }

            if (rebindButtons != null)
            {
                for (int i = 0; i < rebindButtons.Length && i < RebindActionNames.Length; i++)
                {
                    int idx = i;
                    if (rebindButtons[idx] != null)
                    {
                        rebindButtons[idx].onClick.AddListener(() => BeginRebind(idx));
                    }
                }
            }

            if (resetBindingsBtn != null)
            {
                resetBindingsBtn.onClick.AddListener(() =>
                {
                    if (_inputHandler == null) _inputHandler = FindFirstObjectByType<PlayerInputHandler>();
                    _inputHandler?.ResetAllBindings();
                    SettingsManager.ClearBindingOverrides();
                    RefreshRebindLabels();
                });
            }

            RefreshAccessibilityLabels();
            RefreshRebindLabels();
        }

        private void RefreshAccessibilityLabels()
        {
            if (subtitleSizeLabel != null)
            {
                string sz = SettingsManager.SubtitleSize switch
                {
                    SubtitleSizeMode.Small => "Kecil",
                    SubtitleSizeMode.Large => "Besar",
                    _ => "Sedang"
                };
                subtitleSizeLabel.text = $"Ukuran Subtitel: {sz}";
            }
        }

        private void BeginRebind(int idx)
        {
            if (_inputHandler == null) _inputHandler = FindFirstObjectByType<PlayerInputHandler>();
            if (_inputHandler == null)
            {
                if (rebindButtonLabels != null && idx < rebindButtonLabels.Length && rebindButtonLabels[idx] != null)
                    rebindButtonLabels[idx].text = $"{RebindDisplayNames[idx]}: (Buka di dalam Chapter untuk remap)";
                return;
            }

            if (rebindButtonLabels != null && idx < rebindButtonLabels.Length && rebindButtonLabels[idx] != null)
            {
                rebindButtonLabels[idx].text = $"{RebindDisplayNames[idx]}: [TEKAN TOMBOL BARU...]";
            }

            _inputHandler.StartInteractiveRebind(RebindActionNames[idx], newKey =>
            {
                RefreshRebindLabels();
            });
        }

        private void RefreshRebindLabels()
        {
            if (rebindButtonLabels == null) return;
            if (_inputHandler == null) _inputHandler = FindFirstObjectByType<PlayerInputHandler>();
            for (int i = 0; i < rebindButtonLabels.Length && i < RebindActionNames.Length; i++)
            {
                if (rebindButtonLabels[i] == null) continue;
                string keyStr = _inputHandler != null ? _inputHandler.GetActionDisplayKey(RebindActionNames[i]) : "Default";
                rebindButtonLabels[i].text = $"{RebindDisplayNames[i]}: [{keyStr}]";
            }
        }
    }
}
