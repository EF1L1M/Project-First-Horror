using System;
using UnityEngine;

namespace HorrorFramework.Core
{
    public enum ActiveInputScheme
    {
        KeyboardMouse,
        Gamepad
    }

    /// <summary>
    /// Formats action prompts dynamically for Keyboard+Mouse vs Gamepad.
    /// </summary>
    public static class InputDevicePrompt
    {
        public static ActiveInputScheme CurrentScheme { get; private set; } = ActiveInputScheme.KeyboardMouse;
        public static event Action<ActiveInputScheme> OnSchemeChanged;

        public static void SetScheme(ActiveInputScheme scheme)
        {
            if (CurrentScheme == scheme) return;
            CurrentScheme = scheme;
            OnSchemeChanged?.Invoke(scheme);
        }

        private static string _customInteract;
        private static string _customFlashlight;
        private static string _customCrouch;
        private static string _customSprint;
        private static string _customHoldBreath;
        private static string _customTearVision;

        public static void SetCustomKeyboardOverrides(string interact, string flashlight, string crouch, string sprint, string holdBreath, string tearVision)
        {
            _customInteract = string.IsNullOrEmpty(interact) ? null : $"[{interact}]";
            _customFlashlight = string.IsNullOrEmpty(flashlight) ? null : $"[{flashlight}]";
            _customCrouch = string.IsNullOrEmpty(crouch) ? null : $"[{crouch}]";
            _customSprint = string.IsNullOrEmpty(sprint) ? null : $"[{sprint}]";
            _customHoldBreath = string.IsNullOrEmpty(holdBreath) ? null : $"[{holdBreath}]";
            _customTearVision = string.IsNullOrEmpty(tearVision) ? null : $"[{tearVision}]";
            OnSchemeChanged?.Invoke(CurrentScheme);
        }

        public static string InteractKey => CurrentScheme == ActiveInputScheme.Gamepad ? "[X / Square]" : (_customInteract ?? "[E]");
        public static string FlashlightKey => CurrentScheme == ActiveInputScheme.Gamepad ? "[Y / Triangle]" : (_customFlashlight ?? "[F]");
        public static string UseItemKey => CurrentScheme == ActiveInputScheme.Gamepad ? "[RB]" : "[Right Click / Q]";
        public static string SprintKey => CurrentScheme == ActiveInputScheme.Gamepad ? "[L3]" : (_customSprint ?? "[Shift]");
        public static string CrouchKey => CurrentScheme == ActiveInputScheme.Gamepad ? "[B / Circle]" : (_customCrouch ?? "[Ctrl / C]");
        public static string HoldBreathKey => CurrentScheme == ActiveInputScheme.Gamepad ? "[LT]" : (_customHoldBreath ?? "[Space]");
        public static string TearVisionKey => CurrentScheme == ActiveInputScheme.Gamepad ? "[R3]" : (_customTearVision ?? "[V]");
        public static string PauseKey => CurrentScheme == ActiveInputScheme.Gamepad ? "[Start]" : "[Esc]";
        public static string HotbarCycleKey => CurrentScheme == ActiveInputScheme.Gamepad ? "[D-Pad]" : "[1-6 / Scroll]";

        public static string FormatInteract(string actionLabel)
        {
            return $"{InteractKey} {actionLabel}";
        }
    }
}
