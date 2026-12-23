using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace HorrorFramework.Core
{
    /// <summary>
    /// Press [F12] anytime during gameplay (Editor or Standalone .exe) to capture crisp PNG screenshots
    /// for Steam/itch.io Store Page & Press Kits.
    /// </summary>
    public class ScreenshotCaptureHotkey : MonoBehaviour
    {
        public static ScreenshotCaptureHotkey Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureExists()
        {
            if (Instance != null) return;
            var go = new GameObject("ScreenshotCaptureHotkey");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<ScreenshotCaptureHotkey>();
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
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (!WasF12Pressed()) return;
            CaptureNow();
        }

        public static string CaptureNow(int superSize = 1)
        {
            try
            {
                string dir;
#if UNITY_EDITOR
                string projectRoot = Directory.GetParent(Application.dataPath)?.FullName ?? ".";
                dir = Path.Combine(projectRoot, "StorePage", "Media", "InGame");
#else
                dir = Path.Combine(Application.persistentDataPath, "Screenshots");
#endif
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                string sceneName = SceneManager.GetActiveScene().name;
                string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string path = Path.Combine(dir, $"Shot_{sceneName}_{stamp}.png");

                ScreenCapture.CaptureScreenshot(path, Mathf.Clamp(superSize, 1, 2));
                Debug.Log($"[ScreenshotCapture] Saved screenshot: {path}");
                GameManager.Instance?.ShowToast($"[F12] Screenshot tersimpan: Shot_{sceneName}_{stamp}.png");
                return path;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[ScreenshotCapture] Failed: {ex.Message}");
                return string.Empty;
            }
        }

        private static bool WasF12Pressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.f12Key.wasPressedThisFrame;
#else
            return UnityEngine.Input.GetKeyDown(KeyCode.F12);
#endif
        }
    }
}
