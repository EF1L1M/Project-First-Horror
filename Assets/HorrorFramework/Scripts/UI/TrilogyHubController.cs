using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using HorrorFramework.Core;
using HorrorFramework.Platform;

namespace HorrorFramework.UI
{
    /// <summary>
    /// Dedicated Trilogy Main Menu Hub controller (v0.9.0-rc.1):
    /// Studio Splash Logo (fade + skippable, once per launch) -> Photosensitivity Warning (with quick Reduce Motion toggle)
    /// -> Main Hub (Continue Save, Start Trilogy, Chapter Select, Settings, Auto-Scrolling Credits, Platform/Achievements badge).
    /// </summary>
    public class TrilogyHubController : MonoBehaviour
    {
        private static bool s_HasPlayedBootSequence;

        [Header("Panels")]
        [SerializeField] private GameObject splashPanel;
        [SerializeField] private CanvasGroup splashCanvasGroup;
        [SerializeField] private GameObject warningPanel;
        [SerializeField] private Toggle warningReduceMotionToggle;
        [SerializeField] private GameObject hubMainPanel;
        [SerializeField] private GameObject chapterSelectPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject creditsPanel;
        [SerializeField] private RectTransform creditsScrollContent;

        [Header("Status Badges")]
        [SerializeField] private Text platformStatusText;
        [SerializeField] private Text saveSummaryText;

        [Header("Buttons")]
        [SerializeField] private Button acceptWarningBtn;
        [SerializeField] private Button continueSaveBtn;
        [SerializeField] private Button startTrilogyBtn;
        [SerializeField] private Button openChaptersBtn;
        [SerializeField] private Button openSettingsBtn;
        [SerializeField] private Button openCreditsBtn;
        [SerializeField] private Button quitBtn;

        [SerializeField] private Button jilid1Btn;
        [SerializeField] private Button jilid2Btn;
        [SerializeField] private Button jilid3Btn;
        [SerializeField] private Button sandboxBtn;
        [SerializeField] private Button chaptersBackBtn;
        [SerializeField] private Button settingsBackBtn;
        [SerializeField] private Button creditsBackBtn;

        [Header("Audio Sliders")]
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider mouseSlider;
        [SerializeField] private Slider gamepadSlider;
        [SerializeField] private Toggle invertYToggle;

        private bool _isPlayingSplash;
        private bool _skipSplashRequested;
        private Vector2 _creditsInitialPos;
        private bool _hasCapturedCreditsStart;

        public void ConfigurePanels(GameObject warn, GameObject main, GameObject chap, GameObject set, GameObject cred)
        {
            warningPanel = warn; hubMainPanel = main; chapterSelectPanel = chap; settingsPanel = set; creditsPanel = cred;
        }

        public void ConfigureReleaseCandidateUI(
            GameObject splash,
            CanvasGroup splashCg,
            Toggle warnReduceMotion,
            Button contBtn,
            Text platformTxt,
            Text saveSumTxt,
            RectTransform creditsScrollRect)
        {
            splashPanel = splash;
            splashCanvasGroup = splashCg;
            warningReduceMotionToggle = warnReduceMotion;
            continueSaveBtn = contBtn;
            platformStatusText = platformTxt;
            saveSummaryText = saveSumTxt;
            creditsScrollContent = creditsScrollRect;
        }

        public void ConfigureButtons(Button accWarn, Button startTril, Button openChap, Button openSet, Button openCred, Button quit,
            Button j1, Button j2, Button j3, Button sand, Button cBack, Button sBack, Button crBack)
        {
            acceptWarningBtn = accWarn; startTrilogyBtn = startTril; openChaptersBtn = openChap;
            openSettingsBtn = openSet; openCreditsBtn = openCred; quitBtn = quit;
            jilid1Btn = j1; jilid2Btn = j2; jilid3Btn = j3; sandboxBtn = sand;
            chaptersBackBtn = cBack; settingsBackBtn = sBack; creditsBackBtn = crBack;
        }

        public void ConfigureAudioSliders(Slider m, Slider sfx, Slider mus, Slider mouse, Slider gp, Toggle inv)
        {
            masterSlider = m; sfxSlider = sfx; musicSlider = mus; mouseSlider = mouse; gamepadSlider = gp; invertYToggle = inv;
        }

        private void Start()
        {
            SettingsManager.Load();
            PlatformServiceManager.EnsureInstance();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 1f;

            if (creditsScrollContent != null)
            {
                _creditsInitialPos = creditsScrollContent.anchoredPosition;
                _hasCapturedCreditsStart = true;
            }

            if (warningReduceMotionToggle != null)
            {
                warningReduceMotionToggle.SetIsOnWithoutNotify(SettingsManager.ReduceMotion);
                warningReduceMotionToggle.onValueChanged.AddListener(v =>
                {
                    SettingsManager.SetReduceMotion(v);
                    SettingsManager.SavePrefs();
                });
            }

            if (acceptWarningBtn != null) acceptWarningBtn.onClick.AddListener(() => ShowPanel(hubMainPanel, startTrilogyBtn?.gameObject));
            if (continueSaveBtn != null) continueSaveBtn.onClick.AddListener(ContinueLastSavedChapter);
            if (startTrilogyBtn != null) startTrilogyBtn.onClick.AddListener(() => SceneTransitionManager.EnsureInstance().LoadChapter(SceneTransitionManager.SceneJilid1));
            if (openChaptersBtn != null) openChaptersBtn.onClick.AddListener(() => ShowPanel(chapterSelectPanel, jilid1Btn?.gameObject));
            if (openSettingsBtn != null) openSettingsBtn.onClick.AddListener(() => ShowPanel(settingsPanel, settingsBackBtn?.gameObject));
            if (openCreditsBtn != null) openCreditsBtn.onClick.AddListener(OpenCredits);
            if (quitBtn != null) quitBtn.onClick.AddListener(Quit);

            if (jilid1Btn != null) jilid1Btn.onClick.AddListener(() => SceneTransitionManager.EnsureInstance().LoadChapter(SceneTransitionManager.SceneJilid1));
            if (jilid2Btn != null) jilid2Btn.onClick.AddListener(() => SceneTransitionManager.EnsureInstance().LoadChapter(SceneTransitionManager.SceneJilid2));
            if (jilid3Btn != null) jilid3Btn.onClick.AddListener(() => SceneTransitionManager.EnsureInstance().LoadChapter(SceneTransitionManager.SceneJilid3));
            if (sandboxBtn != null) sandboxBtn.onClick.AddListener(() => SceneTransitionManager.EnsureInstance().LoadChapter(SceneTransitionManager.SceneSandbox));

            if (chaptersBackBtn != null) chaptersBackBtn.onClick.AddListener(() => ShowPanel(hubMainPanel, startTrilogyBtn?.gameObject));
            if (settingsBackBtn != null) settingsBackBtn.onClick.AddListener(() => { SettingsManager.SavePrefs(); ShowPanel(hubMainPanel, startTrilogyBtn?.gameObject); });
            if (creditsBackBtn != null) creditsBackBtn.onClick.AddListener(() => ShowPanel(hubMainPanel, startTrilogyBtn?.gameObject));

            if (masterSlider != null) { masterSlider.SetValueWithoutNotify(SettingsManager.MasterVolume); masterSlider.onValueChanged.AddListener(SettingsManager.SetMasterVolume); }
            if (sfxSlider != null) { sfxSlider.SetValueWithoutNotify(SettingsManager.SfxVolume); sfxSlider.onValueChanged.AddListener(SettingsManager.SetSfxVolume); }
            if (musicSlider != null) { musicSlider.SetValueWithoutNotify(SettingsManager.MusicVolume); musicSlider.onValueChanged.AddListener(SettingsManager.SetMusicVolume); }
            if (mouseSlider != null) { mouseSlider.SetValueWithoutNotify(SettingsManager.MouseSensitivity); mouseSlider.onValueChanged.AddListener(SettingsManager.SetMouseSensitivity); }
            if (gamepadSlider != null) { gamepadSlider.SetValueWithoutNotify(SettingsManager.GamepadSensitivity); gamepadSlider.onValueChanged.AddListener(SettingsManager.SetGamepadSensitivity); }
            if (invertYToggle != null) { invertYToggle.SetIsOnWithoutNotify(SettingsManager.InvertY); invertYToggle.onValueChanged.AddListener(SettingsManager.SetInvertY); }

            RefreshPlatformAndSaveStatus();

            if (!s_HasPlayedBootSequence && splashPanel != null)
            {
                s_HasPlayedBootSequence = true;
                StartCoroutine(PlayStudioSplashRoutine());
            }
            else if (!s_HasPlayedBootSequence)
            {
                s_HasPlayedBootSequence = true;
                ShowPanel(warningPanel, acceptWarningBtn?.gameObject);
            }
            else
            {
                ShowPanel(hubMainPanel, startTrilogyBtn?.gameObject);
            }
        }

        private void Update()
        {
            if (_isPlayingSplash && WasAnySkipPressed())
            {
                _skipSplashRequested = true;
            }

            // Gentle auto-scroll on Credits panel
            if (creditsPanel != null && creditsPanel.activeSelf && creditsScrollContent != null)
            {
                Vector2 pos = creditsScrollContent.anchoredPosition;
                pos.y += 32f * Time.unscaledDeltaTime;
                if (pos.y > 460f) pos.y = _hasCapturedCreditsStart ? _creditsInitialPos.y : -240f;
                creditsScrollContent.anchoredPosition = pos;
            }
        }

        private IEnumerator PlayStudioSplashRoutine()
        {
            _isPlayingSplash = true;
            _skipSplashRequested = false;
            ShowPanel(splashPanel, null);

            if (splashCanvasGroup != null) splashCanvasGroup.alpha = 0f;

            // Fade in (0.7s)
            float t = 0f;
            while (t < 0.7f && !_skipSplashRequested)
            {
                t += Time.unscaledDeltaTime;
                if (splashCanvasGroup != null) splashCanvasGroup.alpha = Mathf.Clamp01(t / 0.7f);
                yield return null;
            }
            if (splashCanvasGroup != null) splashCanvasGroup.alpha = 1f;

            // Hold (1.8s)
            t = 0f;
            while (t < 1.8f && !_skipSplashRequested)
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }

            // Fade out (0.55s)
            t = 0f;
            while (t < 0.55f && !_skipSplashRequested)
            {
                t += Time.unscaledDeltaTime;
                if (splashCanvasGroup != null) splashCanvasGroup.alpha = 1f - Mathf.Clamp01(t / 0.55f);
                yield return null;
            }

            _isPlayingSplash = false;
            ShowPanel(warningPanel, acceptWarningBtn?.gameObject);
        }

        private void OpenCredits()
        {
            if (creditsScrollContent != null && _hasCapturedCreditsStart)
            {
                creditsScrollContent.anchoredPosition = _creditsInitialPos;
            }
            ShowPanel(creditsPanel, creditsBackBtn?.gameObject);
        }

        private void RefreshPlatformAndSaveStatus()
        {
            var plat = PlatformServiceManager.Instance;
            if (platformStatusText != null && plat != null)
            {
                platformStatusText.text = $"Platform: {plat.PlatformDisplayName}  |  Trofi: {plat.UnlockedCount}/{plat.TotalAchievementCount}";
            }

            bool hasSave = SaveSystem.HasSave();
            if (continueSaveBtn != null)
            {
                continueSaveBtn.interactable = hasSave;
            }
            if (saveSummaryText != null)
            {
                saveSummaryText.text = hasSave
                    ? "Checkpoint Terakhir: " + SaveSystem.GetSaveSummary()
                    : "Belum ada checkpoint tersimpan.";
            }
        }

        private void ContinueLastSavedChapter()
        {
            GameSaveData data = SaveSystem.ReadSave();
            string targetScene = (data != null && !string.IsNullOrEmpty(data.sceneName))
                ? data.sceneName
                : SceneTransitionManager.SceneJilid1;

            GameManager.RequestLoadSaveOnNextScene();
            SceneTransitionManager.EnsureInstance().LoadChapter(targetScene);
        }

        private void ShowPanel(GameObject active, GameObject focusBtn)
        {
            if (splashPanel != null) splashPanel.SetActive(active == splashPanel);
            if (warningPanel != null) warningPanel.SetActive(active == warningPanel);
            if (hubMainPanel != null) hubMainPanel.SetActive(active == hubMainPanel);
            if (chapterSelectPanel != null) chapterSelectPanel.SetActive(active == chapterSelectPanel);
            if (settingsPanel != null) settingsPanel.SetActive(active == settingsPanel);
            if (creditsPanel != null) creditsPanel.SetActive(active == creditsPanel);

            if (active == hubMainPanel)
            {
                RefreshPlatformAndSaveStatus();
            }

            if (focusBtn != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(focusBtn);
            }
        }

        private static bool WasAnySkipPressed()
        {
#if ENABLE_INPUT_SYSTEM
            bool key = Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame);
            bool mouse = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            bool pad = Gamepad.current != null && (Gamepad.current.buttonSouth.wasPressedThisFrame || Gamepad.current.startButton.wasPressedThisFrame);
            return key || mouse || pad;
#else
            return UnityEngine.Input.anyKeyDown;
#endif
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
