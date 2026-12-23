using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using HorrorFramework.AI;
using HorrorFramework.Audio;
using HorrorFramework.Interaction;
using HorrorFramework.Inventory;
using HorrorFramework.Platform;
using HorrorFramework.Player;

namespace HorrorFramework.Core
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        ReadingNote,
        Jumpscare,
        GameOver,
        Victory
    }

    /// <summary>
    /// Central gameplay coordinator managing state transitions, checkpoints, save/load, and win/loss flow.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Scene References (Auto-found if empty)")]
        [SerializeField] private PlayerContext player;
        [SerializeField] private StalkerAI stalker;
        [SerializeField] private AIDirector aiDirector;
        [SerializeField] private FuseBoxObjective fuseBox;

        [Header("Flow Settings")]
        [SerializeField] private bool startInMainMenu = true;
        [SerializeField] private float jumpscareDuration = 1.35f;

        private static bool s_LoadSaveOnNextSceneStart = false;
        private static bool s_SkipMainMenuOnNextSceneStart = false;

        public static void RequestLoadSaveOnNextScene()
        {
            s_LoadSaveOnNextSceneStart = true;
            s_SkipMainMenuOnNextSceneStart = true;
        }

        public GameState CurrentState { get; private set; } = GameState.MainMenu;
        public string CurrentObjectiveText { get; private set; } = "Find 3 Fuses and power the Generator to unlock the Exit.";

        public event Action<GameState> OnStateChanged;
        public event Action<string> OnObjectiveChanged;
        public event Action<string> OnToastMessage;
        public event Action<NoteData> OnNoteOpened;
        public event Action OnNoteClosed;

        private readonly HashSet<string> _collectedPickups = new HashSet<string>();
        private readonly HashSet<string> _triggeredCheckpoints = new HashSet<string>();
        private float _jumpscareTimer;
        private bool _diedInThisChapter;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            SettingsManager.Load();
            PlatformServiceManager.EnsureInstance();
            ResolveSceneReferences();
        }

        private void Start()
        {
            if (player != null && player.Vitals != null)
            {
                player.Vitals.OnPlayerDied += HandlePlayerDied;
            }

            if (fuseBox != null)
            {
                fuseBox.OnProgressChanged += UpdateFuseObjectiveText;
                UpdateFuseObjectiveText(fuseBox.InsertedFuses, fuseBox.RequiredFuses, fuseBox.IsPowerActivated);
            }

            if (s_LoadSaveOnNextSceneStart)
            {
                s_LoadSaveOnNextSceneStart = false;
                s_SkipMainMenuOnNextSceneStart = false;
                LoadCheckpointAndPlay();
            }
            else if (s_SkipMainMenuOnNextSceneStart || !startInMainMenu)
            {
                s_SkipMainMenuOnNextSceneStart = false;
                SetState(GameState.Playing);
            }
            else
            {
                SetState(GameState.MainMenu);
            }
        }

        private void OnDestroy()
        {
            if (player != null && player.Vitals != null)
            {
                player.Vitals.OnPlayerDied -= HandlePlayerDied;
            }
            if (fuseBox != null)
            {
                fuseBox.OnProgressChanged -= UpdateFuseObjectiveText;
            }
        }

        private void Update()
        {
            if (CurrentState == GameState.Jumpscare)
            {
                _jumpscareTimer -= Time.unscaledDeltaTime;
                if (_jumpscareTimer <= 0f)
                {
                    SetState(GameState.GameOver);
                }
            }
        }

        private void ResolveSceneReferences()
        {
            if (player == null) player = FindFirstObjectByType<PlayerContext>();
            if (stalker == null) stalker = FindFirstObjectByType<StalkerAI>();
            if (aiDirector == null) aiDirector = FindFirstObjectByType<AIDirector>();
            if (fuseBox == null) fuseBox = FindFirstObjectByType<FuseBoxObjective>();
        }

        public void SetState(GameState newState)
        {
            CurrentState = newState;

            bool gameplayActive = newState == GameState.Playing;
            bool freezeTime = newState == GameState.MainMenu
                              || newState == GameState.Paused
                              || newState == GameState.ReadingNote
                              || newState == GameState.GameOver
                              || newState == GameState.Victory;

            Time.timeScale = freezeTime ? 0f : 1f;
            Cursor.lockState = gameplayActive ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !gameplayActive;

            OnStateChanged?.Invoke(newState);
        }

        public void StartNewGame()
        {
            SaveSystem.DeleteSave();
            if (CurrentState == GameState.MainMenu)
            {
                SetState(GameState.Playing);
                SaveCheckpoint("Facility Entrance", silent: true);
            }
            else
            {
                s_SkipMainMenuOnNextSceneStart = true;
                s_LoadSaveOnNextSceneStart = false;
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }

        public void ContinueFromSave()
        {
            if (!SaveSystem.HasSave())
            {
                StartNewGame();
                return;
            }

            if (CurrentState == GameState.MainMenu)
            {
                LoadCheckpointAndPlay();
            }
            else
            {
                s_LoadSaveOnNextSceneStart = true;
                s_SkipMainMenuOnNextSceneStart = true;
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }

        public void RetryFromCheckpoint()
        {
            if (SaveSystem.HasSave())
            {
                s_LoadSaveOnNextSceneStart = true;
                s_SkipMainMenuOnNextSceneStart = true;
            }
            else
            {
                s_LoadSaveOnNextSceneStart = false;
                s_SkipMainMenuOnNextSceneStart = true;
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void ReturnToMainMenu()
        {
            s_LoadSaveOnNextSceneStart = false;
            s_SkipMainMenuOnNextSceneStart = false;
            Time.timeScale = 1f;
            if (Application.CanStreamedLevelBeLoaded(SceneTransitionManager.SceneHub))
            {
                SceneTransitionManager.EnsureInstance().LoadChapter(SceneTransitionManager.SceneHub);
                return;
            }
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void ProceedToNextChapter()
        {
            s_LoadSaveOnNextSceneStart = false;
            s_SkipMainMenuOnNextSceneStart = true;
            Time.timeScale = 1f;
            string current = SceneManager.GetActiveScene().name;
            string next = SceneTransitionManager.GetNextChapterScene(current);
            if (Application.CanStreamedLevelBeLoaded(next))
            {
                SceneTransitionManager.EnsureInstance().LoadChapter(next);
            }
            else
            {
                ShowToast($"Scene '{next}' belum di Build Settings. Jalankan 'Build Full Trilogy + Main Hub (Beta)' di Unity.");
            }
        }

        public void TogglePause()
        {
            if (CurrentState == GameState.Playing)
            {
                SetState(GameState.Paused);
            }
            else if (CurrentState == GameState.Paused)
            {
                SetState(GameState.Playing);
            }
            else if (CurrentState == GameState.ReadingNote)
            {
                CloseNote();
            }
        }

        public void OpenNote(NoteData note)
        {
            if (note == null) return;
            if (player != null && player.Inventory != null)
            {
                player.Inventory.RecordNote(note);
            }
            SetState(GameState.ReadingNote);
            OnNoteOpened?.Invoke(note);
        }

        public void CloseNote()
        {
            if (CurrentState != GameState.ReadingNote) return;
            OnNoteClosed?.Invoke();
            SetState(GameState.Playing);
        }

        public void TriggerVictory()
        {
            if (CurrentState == GameState.Victory) return;
            if (!_diedInThisChapter)
            {
                PlatformServiceManager.EnsureInstance().UnlockAchievement(TrilogyAchievements.SurvivorNoDeath);
            }
            HorrorAudioManager.Instance?.PlayVictory();
            SetState(GameState.Victory);
        }

        public void ShowToast(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                OnToastMessage?.Invoke(message);
            }
        }

        public void SetObjectiveText(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            CurrentObjectiveText = text;
            OnObjectiveChanged?.Invoke(CurrentObjectiveText);
        }

        public void RegisterPickupCollected(string saveId)
        {
            if (!string.IsNullOrEmpty(saveId))
            {
                _collectedPickups.Add(saveId);
            }
        }

        public bool IsPickupCollected(string saveId)
        {
            return _collectedPickups.Contains(saveId);
        }

        public bool HasTriggeredCheckpoint(string checkpointId)
        {
            return _triggeredCheckpoints.Contains(checkpointId);
        }

        public void MarkCheckpointTriggered(string checkpointId)
        {
            if (!string.IsNullOrEmpty(checkpointId))
            {
                _triggeredCheckpoints.Add(checkpointId);
            }
        }

        public void SaveCheckpoint(string checkpointName = "Checkpoint", bool silent = false)
        {
            ResolveSceneReferences();
            if (player == null) return;

            var data = new GameSaveData
            {
                sceneName = SceneManager.GetActiveScene().name,
                checkpointName = checkpointName,
                playerPosition = player.transform.position,
                playerYaw = player.transform.eulerAngles.y,
                playerHealth = player.Vitals != null ? player.Vitals.CurrentHealth : 3,
                playerStamina = player.Vitals != null ? player.Vitals.CurrentStamina : 100f,
                flashlightBattery = player.Flashlight != null ? player.Flashlight.BatteryPercent : 100f,
                flashlightOn = player.Flashlight != null && player.Flashlight.IsOn,
                collectedPickupIds = new List<string>(_collectedPickups),
                triggeredCheckpointIds = new List<string>(_triggeredCheckpoints)
            };

            if (player.Inventory != null)
            {
                data.inventoryItemIds = player.Inventory.ExportItemIds();
                data.collectedNoteIds = player.Inventory.ExportNoteIds();
            }

            if (fuseBox != null)
            {
                data.insertedFuses = fuseBox.InsertedFuses;
                data.generatorActivated = fuseBox.IsPowerActivated;
            }

            var doors = FindObjectsByType<InteractableDoor>(FindObjectsSortMode.None);
            foreach (var door in doors)
            {
                if (door.IsOpen && !string.IsNullOrEmpty(door.SaveId))
                {
                    data.openedDoorIds.Add(door.SaveId);
                }
            }

            if (stalker != null)
            {
                data.hasAiState = true;
                data.stalkerPosition = stalker.transform.position;
            }

            if (aiDirector != null)
            {
                data.directorMenace = aiDirector.MenaceGauge;
            }

            bool savedOk = SaveSystem.WriteSave(data);

            if (!silent)
            {
                ShowToast(savedOk
                    ? $"Checkpoint Tersimpan (.bak aman): {checkpointName}"
                    : "Peringatan: Gagal menulis file checkpoint.");
            }
        }

        private void LoadCheckpointAndPlay()
        {
            ResolveSceneReferences();
            GameSaveData data = SaveSystem.ReadSave();
            if (data == null)
            {
                SetState(GameState.Playing);
                if (SaveSystem.LastReadStatus == SaveReadStatus.CorruptedAll)
                {
                    ShowToast("File save rusak dan cadangan tidak valid. Memulai ulang dari awal babak.");
                }
                return;
            }

            _collectedPickups.Clear();
            foreach (string id in data.collectedPickupIds) _collectedPickups.Add(id);

            _triggeredCheckpoints.Clear();
            foreach (string id in data.triggeredCheckpointIds) _triggeredCheckpoints.Add(id);

            // Restore player transform & stats
            if (player != null)
            {
                if (player.Hiding != null && player.Hiding.IsHiding)
                {
                    player.Hiding.ForceExitImmediate();
                }

                if (player.Controller != null)
                {
                    player.Controller.TeleportTo(data.playerPosition, data.playerYaw);
                }

                if (player.Vitals != null)
                {
                    player.Vitals.RestoreState(data.playerHealth, data.playerStamina);
                }

                if (player.Flashlight != null)
                {
                    player.Flashlight.RestoreState(data.flashlightBattery, data.flashlightOn);
                }

                if (player.Inventory != null)
                {
                    player.Inventory.ImportState(data.inventoryItemIds, data.collectedNoteIds);
                }
            }

            // Restore pickups
            var pickups = FindObjectsByType<WorldPickup>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var pickup in pickups)
            {
                if (_collectedPickups.Contains(pickup.SaveId))
                {
                    pickup.SetCollectedVisual(true);
                }
            }

            // Restore checkpoints
            var checkpoints = FindObjectsByType<CheckpointTrigger>(FindObjectsSortMode.None);
            foreach (var cp in checkpoints)
            {
                if (_triggeredCheckpoints.Contains(cp.CheckpointId))
                {
                    cp.MarkConsumed();
                }
            }

            // Restore doors
            var doors = FindObjectsByType<InteractableDoor>(FindObjectsSortMode.None);
            var openSet = new HashSet<string>(data.openedDoorIds);
            foreach (var door in doors)
            {
                if (!string.IsNullOrEmpty(door.SaveId) && openSet.Contains(door.SaveId))
                {
                    door.SetOpenImmediate(true);
                }
            }

            // Restore FuseBox
            if (fuseBox != null)
            {
                fuseBox.RestoreState(data.insertedFuses, data.generatorActivated);
            }

            // Restore Stalker at a safe distance if saved too close
            if (stalker != null && data.hasAiState)
            {
                Vector3 targetPos = data.stalkerPosition;
                if (player != null && Vector3.Distance(targetPos, player.transform.position) < 8f)
                {
                    stalker.WarpToFarthestPatrolPoint(player.transform.position);
                }
                else
                {
                    stalker.WarpToPosition(targetPos);
                }
            }

            if (aiDirector != null)
            {
                aiDirector.RestoreMenace(data.directorMenace);
            }

            SetState(GameState.Playing);
            if (SaveSystem.LastLoadRecoveredFromBackup)
            {
                ShowToast($"Save utama rusak — dipulihkan otomatis dari .bak ({data.checkpointName})");
            }
            else
            {
                ShowToast($"Dimuat: {data.checkpointName}");
            }
        }

        private void UpdateFuseObjectiveText(int inserted, int required, bool powerOn)
        {
            if (powerOn)
            {
                CurrentObjectiveText = "Power restored! Reach the Exit Airlock and escape!";
            }
            else if (inserted >= required)
            {
                CurrentObjectiveText = "All Fuses inserted. Activate the Generator in the East Wing!";
            }
            else
            {
                CurrentObjectiveText = $"Find & insert Fuses into the Generator ({inserted}/{required})";
            }

            OnObjectiveChanged?.Invoke(CurrentObjectiveText);
        }

        private void HandlePlayerDied(Vector3 killerLookTarget)
        {
            if (CurrentState == GameState.Jumpscare || CurrentState == GameState.GameOver) return;
            _diedInThisChapter = true;

            if (player != null && player.Controller != null)
            {
                player.Controller.SnapLookAt(killerLookTarget);
            }

            HorrorAudioManager.Instance?.PlayJumpscare();
            _jumpscareTimer = jumpscareDuration;
            SetState(GameState.Jumpscare);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
