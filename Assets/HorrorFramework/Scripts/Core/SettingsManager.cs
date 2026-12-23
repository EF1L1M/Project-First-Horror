using System;
using UnityEngine;

namespace HorrorFramework.Core
{
    public enum SubtitleSizeMode
    {
        Small = 0,
        Medium = 1,
        Large = 2
    }

    /// <summary>
    /// Central persistent configuration for Audio, Controls, Graphics (Resolution, Fullscreen, VSync,
    /// Quality, FPS Cap, FOV, Gamma Calibration), Accessibility (Subtitle Size, Reduce Motion),
    /// and Input System Binding Overrides.
    /// </summary>
    public static class SettingsManager
    {
        private const string KeyMasterVolume = "Horror_MasterVolume";
        private const string KeySfxVolume = "Horror_SfxVolume";
        private const string KeyMusicVolume = "Horror_MusicVolume";
        private const string KeyMouseSens = "Horror_MouseSens";
        private const string KeyGamepadSens = "Horror_GamepadSens";
        private const string KeyInvertY = "Horror_InvertY";

        // Graphics
        private const string KeyFullscreen = "Horror_Fullscreen";
        private const string KeyVSync = "Horror_VSync";
        private const string KeyQuality = "Horror_Quality";
        private const string KeyFpsCap = "Horror_FpsCap";
        private const string KeyFov = "Horror_FOV";
        private const string KeyGamma = "Horror_Gamma";

        // Accessibility & Rebinding
        private const string KeySubtitleSize = "Horror_SubtitleSize";
        private const string KeyReduceMotion = "Horror_ReduceMotion";
        private const string KeyBindingOverrides = "Horror_InputBindingOverrides";

        // Audio & Controls
        public static float MasterVolume { get; private set; } = 0.85f;
        public static float SfxVolume { get; private set; } = 0.9f;
        public static float MusicVolume { get; private set; } = 0.75f;
        public static float MouseSensitivity { get; private set; } = 1.0f;
        public static float GamepadSensitivity { get; private set; } = 1.0f;
        public static bool InvertY { get; private set; } = false;

        // Graphics
        public static bool IsFullscreen { get; private set; } = true;
        public static bool VSyncEnabled { get; private set; } = true;
        public static int QualityLevelIndex { get; private set; } = 2;
        public static int TargetFps { get; private set; } = 0; // 0 = Unlimited
        public static float FieldOfView { get; private set; } = 70f;
        public static float GammaOffset { get; private set; } = 0.0f; // -0.8 to +1.4 EV

        // Accessibility
        public static SubtitleSizeMode SubtitleSize { get; private set; } = SubtitleSizeMode.Medium;
        public static bool ReduceMotion { get; private set; } = false;
        public static string InputBindingOverridesJson { get; private set; } = string.Empty;

        public static float MotionScale => ReduceMotion ? 0.15f : 1.0f;
        public static int SubtitleFontSize => SubtitleSize switch
        {
            SubtitleSizeMode.Small => 17,
            SubtitleSizeMode.Large => 26,
            _ => 21
        };

        public static event Action OnSettingsChanged;

        public static void Load()
        {
            MasterVolume = PlayerPrefs.GetFloat(KeyMasterVolume, 0.85f);
            SfxVolume = PlayerPrefs.GetFloat(KeySfxVolume, 0.9f);
            MusicVolume = PlayerPrefs.GetFloat(KeyMusicVolume, 0.75f);
            MouseSensitivity = PlayerPrefs.GetFloat(KeyMouseSens, 1.0f);
            GamepadSensitivity = PlayerPrefs.GetFloat(KeyGamepadSens, 1.0f);
            InvertY = PlayerPrefs.GetInt(KeyInvertY, 0) == 1;

            IsFullscreen = PlayerPrefs.GetInt(KeyFullscreen, Screen.fullScreen ? 1 : 0) == 1;
            VSyncEnabled = PlayerPrefs.GetInt(KeyVSync, 1) == 1;
            QualityLevelIndex = Mathf.Clamp(PlayerPrefs.GetInt(KeyQuality, QualitySettings.GetQualityLevel()), 0, Mathf.Max(0, QualitySettings.names.Length - 1));
            TargetFps = PlayerPrefs.GetInt(KeyFpsCap, 0);
            FieldOfView = Mathf.Clamp(PlayerPrefs.GetFloat(KeyFov, 70f), 60f, 100f);
            GammaOffset = Mathf.Clamp(PlayerPrefs.GetFloat(KeyGamma, 0.0f), -0.8f, 1.4f);

            SubtitleSize = (SubtitleSizeMode)Mathf.Clamp(PlayerPrefs.GetInt(KeySubtitleSize, 1), 0, 2);
            ReduceMotion = PlayerPrefs.GetInt(KeyReduceMotion, 0) == 1;
            InputBindingOverridesJson = PlayerPrefs.GetString(KeyBindingOverrides, string.Empty);

            ApplySystemSettings();
            OnSettingsChanged?.Invoke();
        }

        private static void ApplySystemSettings()
        {
            AudioListener.volume = MasterVolume;
            QualitySettings.vSyncCount = VSyncEnabled ? 1 : 0;
            Application.targetFrameRate = TargetFps > 0 ? TargetFps : -1;
            if (QualitySettings.names.Length > 0 && QualityLevelIndex >= 0 && QualityLevelIndex < QualitySettings.names.Length)
            {
                QualitySettings.SetQualityLevel(QualityLevelIndex, true);
            }
            if (Camera.main != null)
            {
                Camera.main.fieldOfView = FieldOfView;
                Camera.main.useOcclusionCulling = true;
            }
            PerformanceProfilerHUD.ApplyRuntimeCameraAndUrpBudgets();
        }

        // --- Audio & Sensitivity ---
        public static void SetMasterVolume(float v) { MasterVolume = Mathf.Clamp01(v); PlayerPrefs.SetFloat(KeyMasterVolume, MasterVolume); AudioListener.volume = MasterVolume; OnSettingsChanged?.Invoke(); }
        public static void SetSfxVolume(float v) { SfxVolume = Mathf.Clamp01(v); PlayerPrefs.SetFloat(KeySfxVolume, SfxVolume); OnSettingsChanged?.Invoke(); }
        public static void SetMusicVolume(float v) { MusicVolume = Mathf.Clamp01(v); PlayerPrefs.SetFloat(KeyMusicVolume, MusicVolume); OnSettingsChanged?.Invoke(); }
        public static void SetMouseSensitivity(float v) { MouseSensitivity = Mathf.Clamp(v, 0.2f, 3.0f); PlayerPrefs.SetFloat(KeyMouseSens, MouseSensitivity); OnSettingsChanged?.Invoke(); }
        public static void SetGamepadSensitivity(float v) { GamepadSensitivity = Mathf.Clamp(v, 0.2f, 3.0f); PlayerPrefs.SetFloat(KeyGamepadSens, GamepadSensitivity); OnSettingsChanged?.Invoke(); }
        public static void SetInvertY(bool inv) { InvertY = inv; PlayerPrefs.SetInt(KeyInvertY, inv ? 1 : 0); OnSettingsChanged?.Invoke(); }

        // --- Graphics & Gamma Calibration ---
        public static void SetResolution(int width, int height, bool fullscreen)
        {
            IsFullscreen = fullscreen;
            PlayerPrefs.SetInt(KeyFullscreen, fullscreen ? 1 : 0);
            Screen.SetResolution(width, height, fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
            OnSettingsChanged?.Invoke();
        }

        public static void SetFullscreen(bool fullscreen)
        {
            IsFullscreen = fullscreen;
            PlayerPrefs.SetInt(KeyFullscreen, fullscreen ? 1 : 0);
            Screen.fullScreenMode = fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            OnSettingsChanged?.Invoke();
        }

        public static void SetVSync(bool enabled)
        {
            VSyncEnabled = enabled;
            PlayerPrefs.SetInt(KeyVSync, enabled ? 1 : 0);
            QualitySettings.vSyncCount = enabled ? 1 : 0;
            OnSettingsChanged?.Invoke();
        }

        public static void SetQualityLevel(int index)
        {
            if (QualitySettings.names.Length == 0) return;
            QualityLevelIndex = Mathf.Clamp(index, 0, QualitySettings.names.Length - 1);
            PlayerPrefs.SetInt(KeyQuality, QualityLevelIndex);
            QualitySettings.SetQualityLevel(QualityLevelIndex, true);
            PerformanceProfilerHUD.ApplyRuntimeCameraAndUrpBudgets();
            OnSettingsChanged?.Invoke();
        }

        public static void SetTargetFps(int fps)
        {
            TargetFps = fps;
            PlayerPrefs.SetInt(KeyFpsCap, fps);
            Application.targetFrameRate = fps > 0 ? fps : -1;
            OnSettingsChanged?.Invoke();
        }

        public static void SetFieldOfView(float fov)
        {
            FieldOfView = Mathf.Clamp(fov, 60f, 100f);
            PlayerPrefs.SetFloat(KeyFov, FieldOfView);
            if (Camera.main != null) Camera.main.fieldOfView = FieldOfView;
            OnSettingsChanged?.Invoke();
        }

        public static void SetGammaOffset(float offset)
        {
            GammaOffset = Mathf.Clamp(offset, -0.8f, 1.4f);
            PlayerPrefs.SetFloat(KeyGamma, GammaOffset);
            OnSettingsChanged?.Invoke();
        }

        // --- Accessibility & Key Remapping ---
        public static void SetSubtitleSize(SubtitleSizeMode mode)
        {
            SubtitleSize = mode;
            PlayerPrefs.SetInt(KeySubtitleSize, (int)mode);
            OnSettingsChanged?.Invoke();
        }

        public static void SetReduceMotion(bool reduce)
        {
            ReduceMotion = reduce;
            PlayerPrefs.SetInt(KeyReduceMotion, reduce ? 1 : 0);
            OnSettingsChanged?.Invoke();
        }

        public static void SaveBindingOverrides(string json)
        {
            InputBindingOverridesJson = json ?? string.Empty;
            PlayerPrefs.SetString(KeyBindingOverrides, InputBindingOverridesJson);
            PlayerPrefs.Save();
            OnSettingsChanged?.Invoke();
        }

        public static void ClearBindingOverrides()
        {
            InputBindingOverridesJson = string.Empty;
            PlayerPrefs.DeleteKey(KeyBindingOverrides);
            PlayerPrefs.Save();
            OnSettingsChanged?.Invoke();
        }

        public static void SavePrefs()
        {
            PlayerPrefs.Save();
        }
    }
}
