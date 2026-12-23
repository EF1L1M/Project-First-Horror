using System;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HorrorFramework.Core
{
    /// <summary>
    /// Standalone .exe Crash & Unhandled Exception Safety Guard.
    /// Captures runtime exceptions into Application.persistentDataPath/CrashLogs/
    /// and ensures emergency telemetry export without locking OS mouse cursor.
    /// </summary>
    public class CrashSafetyGuard : MonoBehaviour
    {
        public static CrashSafetyGuard Instance { get; private set; }

        private int _exceptionCount;
        private string _sessionLogPath;

        public static string CrashLogsDirectory => Path.Combine(Application.persistentDataPath, "CrashLogs");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null) return;
            var go = new GameObject("CrashSafetyGuard");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<CrashSafetyGuard>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Application.logMessageReceived += HandleUnityLog;
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= HandleUnityLog;
            if (Instance == this) Instance = null;
        }

        private void HandleUnityLog(string condition, string stackTrace, LogType type)
        {
            if (type != LogType.Exception && type != LogType.Assert) return;

            _exceptionCount++;
            try
            {
                if (!Directory.Exists(CrashLogsDirectory))
                {
                    Directory.CreateDirectory(CrashLogsDirectory);
                }

                if (string.IsNullOrEmpty(_sessionLogPath))
                {
                    string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    _sessionLogPath = Path.Combine(CrashLogsDirectory, $"crash_{GameVersion.SemanticVersion}_{stamp}.log");
                }

                var sb = new StringBuilder();
                sb.AppendLine($"=== [{DateTime.UtcNow:o}] {type} #{_exceptionCount} ===");
                sb.AppendLine($"Version: {GameVersion.DisplayVersion} | Scene: {SceneManager.GetActiveScene().name} | OS: {SystemInfo.operatingSystem}");
                sb.AppendLine($"GPU: {SystemInfo.graphicsDeviceName} | RAM: {SystemInfo.systemMemorySize} MB");
                sb.AppendLine($"Message: {condition}");
                sb.AppendLine(stackTrace);
                sb.AppendLine();

                File.AppendAllText(_sessionLogPath, sb.ToString(), Encoding.UTF8);

                // On repeated exceptions, flush playtest telemetry safely so QA has exact coordinates
                if (_exceptionCount == 1 && PlaytestTelemetryLogger.Instance != null)
                {
                    PlaytestTelemetryLogger.Instance.LogEvent("RUNTIME_EXCEPTION", condition);
                }
            }
            catch
            {
                // Never throw inside the global log handler
            }
        }
    }
}
