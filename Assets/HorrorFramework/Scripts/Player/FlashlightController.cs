using System;
using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;

namespace HorrorFramework.Player
{
    /// <summary>
    /// Battery-powered flashlight with low-battery flicker and stealth visibility trade-off.
    /// </summary>
    public class FlashlightController : MonoBehaviour
    {
        [Header("Light Reference")]
        [SerializeField] private Light spotLight;

        [Header("Battery Settings")]
        [SerializeField] private float maxBattery = 100f;
        [SerializeField] private float drainPerSecond = 1.65f;
        [SerializeField] private float lowBatteryThreshold = 20f;
        [SerializeField] private float baseIntensity = 4.2f;
        [SerializeField] private float baseRange = 22f;

        [Header("Stealth Impact")]
        [SerializeField] private float sightRangeMultiplierWhenOn = 1.75f;
        [SerializeField] private float sightSpeedMultiplierWhenOn = 1.85f;

        public bool IsOn { get; private set; } = true;
        public float BatteryPercent => maxBattery > 0f ? (CurrentBattery / maxBattery) * 100f : 0f;
        public float CurrentBattery { get; private set; }
        public float SightRangeMultiplier => IsOn && CurrentBattery > 0f ? sightRangeMultiplierWhenOn : 1f;
        public float SightSpeedMultiplier => IsOn && CurrentBattery > 0f ? sightSpeedMultiplierWhenOn : 1f;

        public event Action<float, bool> OnFlashlightChanged;

        private float _flickerTimer;

        private void Awake()
        {
            if (spotLight == null) spotLight = GetComponent<Light>();
            CurrentBattery = maxBattery;
            ApplyLightState();
        }

        private void Start()
        {
            if (spotLight != null)
            {
                spotLight.range = baseRange;
            }
            OnFlashlightChanged?.Invoke(BatteryPercent, IsOn);
        }

        public void Configure(Light lightComp)
        {
            spotLight = lightComp;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;

            if (!IsOn) return;

            if (CurrentBattery > 0f)
            {
                CurrentBattery = Mathf.Max(0f, CurrentBattery - drainPerSecond * Time.deltaTime);
                if (CurrentBattery <= 0f)
                {
                    IsOn = false;
                    ApplyLightState();
                    HorrorAudioManager.Instance?.PlayFlashlightClick();
                    GameManager.Instance?.ShowToast("Flashlight battery depleted! Use a Battery from inventory.");
                }
                else if (BatteryPercent <= lowBatteryThreshold && spotLight != null)
                {
                    UpdateLowBatteryFlicker();
                }
                else if (spotLight != null)
                {
                    spotLight.intensity = baseIntensity;
                }

                OnFlashlightChanged?.Invoke(BatteryPercent, IsOn);
            }
        }

        private void UpdateLowBatteryFlicker()
        {
            _flickerTimer -= Time.deltaTime;
            if (_flickerTimer <= 0f)
            {
                _flickerTimer = UnityEngine.Random.Range(0.05f, 0.22f);
                float lowFactor = Mathf.Clamp01(BatteryPercent / lowBatteryThreshold);
                bool dip = UnityEngine.Random.value > (0.35f + lowFactor * 0.45f);
                spotLight.intensity = dip
                    ? baseIntensity * UnityEngine.Random.Range(0.08f, 0.35f)
                    : baseIntensity * Mathf.Lerp(0.55f, 0.95f, lowFactor);
            }
        }

        public void Toggle()
        {
            if (!IsOn && CurrentBattery <= 0.1f)
            {
                HorrorAudioManager.Instance?.PlayFlashlightClick();
                GameManager.Instance?.ShowToast("No battery! Pick up and use a Battery.");
                return;
            }

            IsOn = !IsOn;
            ApplyLightState();
            HorrorAudioManager.Instance?.PlayFlashlightClick();
            OnFlashlightChanged?.Invoke(BatteryPercent, IsOn);
        }

        public void SetEnabledSilent(bool enabled)
        {
            IsOn = enabled && CurrentBattery > 0.1f;
            ApplyLightState();
            OnFlashlightChanged?.Invoke(BatteryPercent, IsOn);
        }

        public bool Recharge(float percentAmount)
        {
            if (BatteryPercent >= 99.5f) return false;
            CurrentBattery = Mathf.Min(maxBattery, CurrentBattery + (percentAmount / 100f) * maxBattery);
            ApplyLightState();
            HorrorAudioManager.Instance?.PlayPickup();
            GameManager.Instance?.ShowToast("Flashlight battery recharged.");
            OnFlashlightChanged?.Invoke(BatteryPercent, IsOn);
            return true;
        }

        public void RestoreState(float batteryPercent, bool isOn)
        {
            CurrentBattery = Mathf.Clamp((batteryPercent / 100f) * maxBattery, 0f, maxBattery);
            IsOn = isOn && CurrentBattery > 0.1f;
            ApplyLightState();
            OnFlashlightChanged?.Invoke(BatteryPercent, IsOn);
        }

        private void ApplyLightState()
        {
            if (spotLight == null) return;
            spotLight.enabled = IsOn && CurrentBattery > 0.1f;
            if (spotLight.enabled)
            {
                spotLight.intensity = baseIntensity;
            }
        }
    }
}
