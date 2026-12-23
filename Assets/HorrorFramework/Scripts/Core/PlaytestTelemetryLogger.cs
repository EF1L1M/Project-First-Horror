using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using HorrorFramework.AI;
using HorrorFramework.Player;

namespace HorrorFramework.Core
{
    [Serializable]
    public class PlaytestEventEntry
    {
        public float elapsedSeconds;
        public string category;
        public string details;
        public Vector3 playerPosition;
        public string objective;
        public float currentFps;
    }

    [Serializable]
    public class PlaytestSessionReport
    {
        public string gameVersion;
        public string sceneName;
        public string sessionStartUtc;
        public float totalPlaySeconds;
        public string outcome;
        public int totalDamageHits;
        public int totalDeaths;
        public int totalChases;
        public int stuckAlertsTriggered;
        public int manualTesterMarkers;
        public float averageFps;
        public float worstOnePercentLowFps;
        public float percentTime60PlusFps;
        public bool recoveredSaveFromBackup;
        public List<PlaytestEventEntry> events = new List<PlaytestEventEntry>();
    }

    /// <summary>
    /// Unassisted External Playtesting Telemetry Logger.
    /// Silently records objective pacing, confusion/stuck hot-spots, deaths, chases, 60+ FPS metrics,
    /// and manual tester bookmarks ([F8]) into persistentDataPath/PlaytestReports/ (.md + .json).
    /// </summary>
    public class PlaytestTelemetryLogger : MonoBehaviour
    {
        public static PlaytestTelemetryLogger Instance { get; private set; }

        [Header("Blind Playtest Confusion Detection")]
        [SerializeField] private float objectiveStuckThresholdSeconds = 95f;
        [SerializeField] private float areaLoopThresholdSeconds = 65f;
        [SerializeField] private float areaLoopRadius = 6.0f;

        private PlayerContext _player;
        private AIDirector _director;

        private readonly PlaytestSessionReport _report = new PlaytestSessionReport();
        private string _lastObjective = string.Empty;
        private float _objectiveTimer;
        private bool _stuckAlertLoggedForCurrentObjective;

        private Vector3 _areaAnchorPos;
        private float _areaStayTimer;
        private bool _areaLoopLogged;
        private bool _reportExported;

        public static string ReportsDirectory => Path.Combine(Application.persistentDataPath, "PlaytestReports");

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;

            _report.gameVersion = GameVersion.SemanticVersion;
            _report.sceneName = SceneManager.GetActiveScene().name;
            _report.sessionStartUtc = DateTime.UtcNow.ToString("o");
            _report.outcome = "InProgress";
        }

        private void Start()
        {
            _player = FindFirstObjectByType<PlayerContext>();
            _director = FindFirstObjectByType<AIDirector>();

            if (_player != null)
            {
                _areaAnchorPos = _player.transform.position;
                if (_player.Vitals != null)
                {
                    _player.Vitals.OnDamaged += HandlePlayerDamaged;
                    _player.Vitals.OnPlayerDied += HandlePlayerDied;
                }
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnObjectiveChanged += HandleObjectiveChanged;
                GameManager.Instance.OnStateChanged += HandleGameStateChanged;
                _lastObjective = GameManager.Instance.CurrentObjectiveText;
            }

            LogEvent("SESSION_START", $"Started chapter {_report.sceneName} ({GameVersion.DisplayVersion})");
        }

        private void OnDestroy()
        {
            if (_player != null && _player.Vitals != null)
            {
                _player.Vitals.OnDamaged -= HandlePlayerDamaged;
                _player.Vitals.OnPlayerDied -= HandlePlayerDied;
            }
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnObjectiveChanged -= HandleObjectiveChanged;
                GameManager.Instance.OnStateChanged -= HandleGameStateChanged;
            }

            if (!_reportExported && _report.totalPlaySeconds >= 8f)
            {
                ExportReport("SceneExit");
            }

            if (Instance == this) Instance = null;
        }

        private void OnApplicationQuit()
        {
            if (!_reportExported && _report.totalPlaySeconds >= 5f)
            {
                ExportReport("ApplicationQuit");
            }
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;

            float dt = Time.deltaTime;
            _report.totalPlaySeconds += dt;

            // Check manual playtester feedback bookmark key [F8]
            if (WasTesterMarkerKeyPressed())
            {
                _report.manualTesterMarkers++;
                LogEvent("TESTER_MARKER_F8", "Tester menandai momen ini (cek posisi/objektif/FPS di laporan).");
                GameManager.Instance?.ShowToast($"[Playtest F8] Penanda #{_report.manualTesterMarkers} tersimpan ke laporan.");
            }

            // 1. Objective confusion timer (without spoilers)
            _objectiveTimer += dt;
            if (!_stuckAlertLoggedForCurrentObjective && _objectiveTimer >= objectiveStuckThresholdSeconds)
            {
                _stuckAlertLoggedForCurrentObjective = true;
                _report.stuckAlertsTriggered++;
                LogEvent("STUCK_OBJECTIVE", $"Pemain berada di objektif yang sama > {objectiveStuckThresholdSeconds:F0} detik.");
                // Subtle non-spoiler objective reminder so blind testers aren't left wondering what the current goal is
                if (GameManager.Instance != null && !string.IsNullOrEmpty(GameManager.Instance.CurrentObjectiveText))
                {
                    GameManager.Instance.ShowToast($"Ingat Tujuan: {GameManager.Instance.CurrentObjectiveText}");
                }
            }

            // 2. Spatial loop / disorientation detector
            if (_player != null && (_player.Hiding == null || !_player.Hiding.IsHiding))
            {
                float moved = Vector3.Distance(_player.transform.position, _areaAnchorPos);
                if (moved > areaLoopRadius)
                {
                    _areaAnchorPos = _player.transform.position;
                    _areaStayTimer = 0f;
                    _areaLoopLogged = false;
                }
                else
                {
                    _areaStayTimer += dt;
                    if (!_areaLoopLogged && _areaStayTimer >= areaLoopThresholdSeconds)
                    {
                        _areaLoopLogged = true;
                        _report.stuckAlertsTriggered++;
                        LogEvent("STUCK_AREA_LOOP", $"Pemain berputar di radius {areaLoopRadius:F0}m selama > {areaLoopThresholdSeconds:F0} detik.");
                    }
                }
            }
        }

        private static bool WasTesterMarkerKeyPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.f8Key.wasPressedThisFrame;
#else
            return UnityEngine.Input.GetKeyDown(KeyCode.F8);
#endif
        }

        private void HandleObjectiveChanged(string newObj)
        {
            if (string.Equals(newObj, _lastObjective, StringComparison.Ordinal)) return;
            LogEvent("OBJECTIVE_PROGRESS", $"Selesai dalam {_objectiveTimer:F1}s -> Baru: {newObj}");
            _lastObjective = newObj;
            _objectiveTimer = 0f;
            _stuckAlertLoggedForCurrentObjective = false;
        }

        private void HandlePlayerDamaged(int remainingHp)
        {
            _report.totalDamageHits++;
            float stalkerDist = _director != null ? _director.DistanceToPlayer : -1f;
            LogEvent("PLAYER_HIT", $"Sisa HP: {remainingHp} | Jarak Stalker: {stalkerDist:F1}m");
        }

        private void HandlePlayerDied(Vector3 _)
        {
            _report.totalDeaths++;
            LogEvent("PLAYER_DEATH", $"Kematian #{_report.totalDeaths} pada objektif: {_lastObjective}");
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state == GameState.Victory)
            {
                LogEvent("CHAPTER_VICTORY", "Chapter diselesaikan hingga akhir.");
                ExportReport("Victory");
            }
            else if (state == GameState.GameOver)
            {
                ExportReport("GameOver");
            }
        }

        public void LogEvent(string category, string details)
        {
            Vector3 pos = _player != null ? _player.transform.position : Vector3.zero;
            float fps = PerformanceProfilerHUD.Instance != null ? PerformanceProfilerHUD.Instance.AverageFps : 0f;
            _report.events.Add(new PlaytestEventEntry
            {
                elapsedSeconds = _report.totalPlaySeconds,
                category = category,
                details = details,
                playerPosition = pos,
                objective = _lastObjective,
                currentFps = fps
            });
        }

        public void ExportReport(string outcomeLabel)
        {
            try
            {
                _report.outcome = outcomeLabel;
                _report.totalChases = _director != null ? _director.TotalChaseCount : 0;
                _report.recoveredSaveFromBackup = SaveSystem.LastLoadRecoveredFromBackup;

                if (PerformanceProfilerHUD.Instance != null)
                {
                    _report.averageFps = PerformanceProfilerHUD.Instance.SessionAverageFps;
                    _report.worstOnePercentLowFps = PerformanceProfilerHUD.Instance.SessionWorst1PercentLow;
                    _report.percentTime60PlusFps = PerformanceProfilerHUD.Instance.PercentTimeAt60Plus;
                }

                if (!Directory.Exists(ReportsDirectory))
                {
                    Directory.CreateDirectory(ReportsDirectory);
                }

                string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string baseFile = Path.Combine(ReportsDirectory, $"playtest_{_report.sceneName}_{stamp}");

                // 1. Machine-readable JSON
                File.WriteAllText(baseFile + ".json", JsonUtility.ToJson(_report, true), Encoding.UTF8);

                // 2. Human-readable Markdown report ready to send back by external testers
                var sb = new StringBuilder();
                sb.AppendLine($"# Laporan Blind Playtest — {_report.sceneName}");
                sb.AppendLine($"- **Versi Game:** `v{_report.gameVersion}`");
                sb.AppendLine($"- **Waktu Mulai (UTC):** `{_report.sessionStartUtc}`");
                sb.AppendLine($"- **Status Akhir:** `{_report.outcome}`");
                sb.AppendLine($"- **Durasi Bermain:** `{_report.totalPlaySeconds:F1}` detik ({_report.totalPlaySeconds / 60f:F1} menit)");
                sb.AppendLine();
                sb.AppendLine("## Ringkasan Keseimbangan & Kesulitan");
                sb.AppendLine($"- **Total Kejaran Stalker:** {_report.totalChases}");
                sb.AppendLine($"- **Total Terkena Serangan:** {_report.totalDamageHits}");
                sb.AppendLine($"- **Total Kematian:** {_report.totalDeaths}");
                sb.AppendLine($"- **Peringatan Bingung / Stuck (>95s objektif / >65s area):** {_report.stuckAlertsTriggered}");
                sb.AppendLine($"- **Penanda Manual Penguji (`[F8]`):** {_report.manualTesterMarkers}");
                sb.AppendLine($"- **Pemulihan Save `.bak` Terjadi:** {(_report.recoveredSaveFromBackup ? "YA" : "Tidak")}");
                sb.AppendLine();
                sb.AppendLine("## Performa (Target Stabil 60+ FPS)");
                sb.AppendLine($"- **Rata-rata FPS:** `{_report.averageFps:F1} FPS`");
                sb.AppendLine($"- **Worst 1% Low FPS:** `{_report.worstOnePercentLowFps:F1} FPS`");
                sb.AppendLine($"- **Persentase Waktu >= 60 FPS:** `{_report.percentTime60PlusFps:F1}%`");
                sb.AppendLine();
                sb.AppendLine("## Timeline Kejadian");
                sb.AppendLine("| Detik | Kategori | Posisi (X,Y,Z) | FPS | Catatan |");
                sb.AppendLine("|---:|---|---|---:|---|");
                for (int i = 0; i < _report.events.Count; i++)
                {
                    var e = _report.events[i];
                    string cleanDetails = (e.details ?? string.Empty).Replace("|", "/").Replace("\n", " ");
                    sb.AppendLine($"| {e.elapsedSeconds:F1}s | `{e.category}` | ({e.playerPosition.x:F1}, {e.playerPosition.y:F1}, {e.playerPosition.z:F1}) | {e.currentFps:F0} | {cleanDetails} |");
                }

                File.WriteAllText(baseFile + ".md", sb.ToString(), Encoding.UTF8);
                _reportExported = true;
                Debug.Log($"[PlaytestTelemetry] Exported blind playtest report to: {baseFile}.md");
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[PlaytestTelemetry] Failed to export report: {ex.Message}");
            }
        }
    }
}
