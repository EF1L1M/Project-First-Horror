using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using HorrorFramework.Core;
using HorrorFramework.Story.Jilid3;

namespace HorrorFramework.UI
{
    /// <summary>
    /// Manages Main Menu, Pause Menu, Settings Panel, Game Over, and Escape Victory screens
    /// with automatic Gamepad focus selection.
    /// </summary>
    public class MenuManager : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject victoryPanel;

        [Header("Main Menu Buttons")]
        [SerializeField] private Button continueButton;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button mainSettingsButton;
        [SerializeField] private Button quitButton;

        [Header("Pause Buttons")]
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button pauseSettingsButton;
        [SerializeField] private Button pauseRestartButton;
        [SerializeField] private Button pauseMainMenuButton;

        [Header("Game Over & Victory Buttons")]
        [SerializeField] private Button retryCheckpointButton;
        [SerializeField] private Button gameOverMainMenuButton;
        [SerializeField] private Button victoryPlayAgainButton;
        [SerializeField] private Button victoryNextChapterButton;
        [SerializeField] private Button victoryMainMenuButton;

        [Header("Settings Controls")]
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Slider mouseSensSlider;
        [SerializeField] private Slider gamepadSensSlider;
        [SerializeField] private Toggle invertYToggle;
        [SerializeField] private Button settingsBackButton;

        [Header("Version Watermark")]
        [SerializeField] private Text mainMenuVersionText;
        [SerializeField] private Text pauseVersionText;

        [Header("Dynamic Ending Labels (Optional — Jilid III 3 Endings)")]
        [SerializeField] private Text victoryTitleText;
        [SerializeField] private Text victorySubtitleText;

        private GameState _stateBeforeSettings = GameState.MainMenu;

        public void ConfigurePanels(GameObject main, GameObject pause, GameObject settings, GameObject gameOver, GameObject victory)
        {
            mainMenuPanel = main;
            pausePanel = pause;
            settingsPanel = settings;
            gameOverPanel = gameOver;
            victoryPanel = victory;
        }

        public void ConfigureMainButtons(Button cont, Button newGame, Button settingsBtn, Button quit)
        {
            continueButton = cont;
            newGameButton = newGame;
            mainSettingsButton = settingsBtn;
            quitButton = quit;
        }

        public void ConfigurePauseButtons(Button resume, Button settingsBtn, Button restart, Button mainMenu)
        {
            resumeButton = resume;
            pauseSettingsButton = settingsBtn;
            pauseRestartButton = restart;
            pauseMainMenuButton = mainMenu;
        }

        public void ConfigureEndButtons(Button retry, Button goMain, Button vicPlayAgain, Button vicMain, Button vicNextChapter = null)
        {
            retryCheckpointButton = retry;
            gameOverMainMenuButton = goMain;
            victoryPlayAgainButton = vicPlayAgain;
            victoryMainMenuButton = vicMain;
            victoryNextChapterButton = vicNextChapter;
        }

        public void ConfigureSettings(Slider master, Slider sfx, Slider music, Slider mouse, Slider gamepad, Toggle invertY, Button back)
        {
            masterVolumeSlider = master;
            sfxVolumeSlider = sfx;
            musicVolumeSlider = music;
            mouseSensSlider = mouse;
            gamepadSensSlider = gamepad;
            invertYToggle = invertY;
            settingsBackButton = back;
        }

        public void ConfigureVersionLabels(Text mainVersion, Text pauseVersion, Text vicTitle = null, Text vicSub = null)
        {
            mainMenuVersionText = mainVersion;
            pauseVersionText = pauseVersion;
            victoryTitleText = vicTitle;
            victorySubtitleText = vicSub;
        }

        private void Start()
        {
            if (mainMenuVersionText != null) mainMenuVersionText.text = $"{GameVersion.DisplayVersion}  ({GameVersion.StageLabel})";
            if (pauseVersionText != null) pauseVersionText.text = GameVersion.DisplayVersion;

            if (Jilid3StateManager.Instance != null)
            {
                Jilid3StateManager.Instance.OnEndingFinalized += HandleTrilogyEnding;
            }

            BindButtons();
            BindSettingsControls();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged += HandleGameStateChanged;
                HandleGameStateChanged(GameManager.Instance.CurrentState);
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged -= HandleGameStateChanged;
            }
            if (Jilid3StateManager.Instance != null)
            {
                Jilid3StateManager.Instance.OnEndingFinalized -= HandleTrilogyEnding;
            }
        }

        private void HandleTrilogyEnding(TrilogyEndingType ending, string title, string subtitle)
        {
            if (victoryTitleText != null)
            {
                victoryTitleText.text = title;
                victoryTitleText.color = ending switch
                {
                    TrilogyEndingType.GoldenCracks_Whole => new Color(1f, 0.86f, 0.36f),
                    TrilogyEndingType.Black_DrownedInMud => new Color(0.68f, 0.64f, 0.78f),
                    _ => Color.white
                };
            }
            if (victorySubtitleText != null)
            {
                victorySubtitleText.text = subtitle;
            }
        }

        private void BindButtons()
        {
            if (continueButton != null) continueButton.onClick.AddListener(() => GameManager.Instance?.ContinueFromSave());
            if (newGameButton != null) newGameButton.onClick.AddListener(() => GameManager.Instance?.StartNewGame());
            if (mainSettingsButton != null) mainSettingsButton.onClick.AddListener(() => OpenSettings(GameState.MainMenu));
            if (quitButton != null) quitButton.onClick.AddListener(() => GameManager.Instance?.QuitGame());

            if (resumeButton != null) resumeButton.onClick.AddListener(() => GameManager.Instance?.TogglePause());
            if (pauseSettingsButton != null) pauseSettingsButton.onClick.AddListener(() => OpenSettings(GameState.Paused));
            if (pauseRestartButton != null) pauseRestartButton.onClick.AddListener(() => GameManager.Instance?.StartNewGame());
            if (pauseMainMenuButton != null) pauseMainMenuButton.onClick.AddListener(() => GameManager.Instance?.ReturnToMainMenu());

            if (retryCheckpointButton != null) retryCheckpointButton.onClick.AddListener(() => GameManager.Instance?.RetryFromCheckpoint());
            if (gameOverMainMenuButton != null) gameOverMainMenuButton.onClick.AddListener(() => GameManager.Instance?.ReturnToMainMenu());

            if (victoryPlayAgainButton != null) victoryPlayAgainButton.onClick.AddListener(() => GameManager.Instance?.StartNewGame());
            if (victoryNextChapterButton != null) victoryNextChapterButton.onClick.AddListener(() => GameManager.Instance?.ProceedToNextChapter());
            if (victoryMainMenuButton != null) victoryMainMenuButton.onClick.AddListener(() => GameManager.Instance?.ReturnToMainMenu());

            if (settingsBackButton != null) settingsBackButton.onClick.AddListener(CloseSettings);
        }

        private void BindSettingsControls()
        {
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.SetValueWithoutNotify(SettingsManager.MasterVolume);
                masterVolumeSlider.onValueChanged.AddListener(SettingsManager.SetMasterVolume);
            }
            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.SetValueWithoutNotify(SettingsManager.SfxVolume);
                sfxVolumeSlider.onValueChanged.AddListener(SettingsManager.SetSfxVolume);
            }
            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.SetValueWithoutNotify(SettingsManager.MusicVolume);
                musicVolumeSlider.onValueChanged.AddListener(SettingsManager.SetMusicVolume);
            }
            if (mouseSensSlider != null)
            {
                mouseSensSlider.SetValueWithoutNotify(SettingsManager.MouseSensitivity);
                mouseSensSlider.onValueChanged.AddListener(SettingsManager.SetMouseSensitivity);
            }
            if (gamepadSensSlider != null)
            {
                gamepadSensSlider.SetValueWithoutNotify(SettingsManager.GamepadSensitivity);
                gamepadSensSlider.onValueChanged.AddListener(SettingsManager.SetGamepadSensitivity);
            }
            if (invertYToggle != null)
            {
                invertYToggle.SetIsOnWithoutNotify(SettingsManager.InvertY);
                invertYToggle.onValueChanged.AddListener(SettingsManager.SetInvertY);
            }
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (mainMenuPanel != null) mainMenuPanel.SetActive(state == GameState.MainMenu);
            if (pausePanel != null) pausePanel.SetActive(state == GameState.Paused);
            if (gameOverPanel != null) gameOverPanel.SetActive(state == GameState.GameOver);
            if (victoryPanel != null) victoryPanel.SetActive(state == GameState.Victory);

            if (state == GameState.MainMenu)
            {
                bool hasSave = SaveSystem.HasSave();
                if (continueButton != null) continueButton.interactable = hasSave;
                SelectUI(hasSave && continueButton != null ? continueButton.gameObject : newGameButton?.gameObject);
            }
            else if (state == GameState.Paused)
            {
                SelectUI(resumeButton?.gameObject);
            }
            else if (state == GameState.GameOver)
            {
                SelectUI(retryCheckpointButton?.gameObject);
            }
            else if (state == GameState.Victory)
            {
                SelectUI(victoryPlayAgainButton?.gameObject);
            }
        }

        private void OpenSettings(GameState returnState)
        {
            _stateBeforeSettings = returnState;
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(true);
            SelectUI(masterVolumeSlider != null ? masterVolumeSlider.gameObject : settingsBackButton?.gameObject);
        }

        private void CloseSettings()
        {
            SettingsManager.SavePrefs();
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (_stateBeforeSettings == GameState.MainMenu)
            {
                if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
                SelectUI(newGameButton?.gameObject);
            }
            else if (_stateBeforeSettings == GameState.Paused)
            {
                if (pausePanel != null) pausePanel.SetActive(true);
                SelectUI(resumeButton?.gameObject);
            }
        }

        private static void SelectUI(GameObject target)
        {
            if (target == null || EventSystem.current == null) return;
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(target);
        }
    }
}
