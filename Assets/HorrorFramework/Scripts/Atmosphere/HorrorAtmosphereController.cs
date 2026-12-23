using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using HorrorFramework.AI;
using HorrorFramework.Core;
using HorrorFramework.Player;
using HorrorFramework.Story;
using HorrorFramework.Story.Jilid2;
using HorrorFramework.Story.Jilid3;

namespace HorrorFramework.Atmosphere
{
    /// <summary>
    /// Drives URP Post-Processing (Vignette, Chromatic Aberration, Film Grain) and Camera Shake
    /// based on Stalker proximity, player injury state, and impact events.
    /// </summary>
    public class HorrorAtmosphereController : MonoBehaviour
    {
        public static HorrorAtmosphereController Instance { get; private set; }

        [SerializeField] private Volume postProcessVolume;
        [SerializeField] private AIDirector aiDirector;
        [SerializeField] private PlayerContext player;

        [Header("URP Post-Processing Tuning")]
        [SerializeField] private float baseVignetteIntensity = 0.34f;
        [SerializeField] private float maxTensionVignette = 0.62f;
        [SerializeField] private Color normalVignetteColor = new Color(0.03f, 0.03f, 0.05f);
        [SerializeField] private Color damageVignetteColor = new Color(0.55f, 0.03f, 0.03f);
        [SerializeField] private float baseFilmGrain = 0.28f;
        [SerializeField] private float maxChromaticAberration = 0.55f;

        public Vector3 CurrentCameraShakeEuler { get; private set; }

        private Vignette _vignette;
        private ChromaticAberration _chromatic;
        private FilmGrain _filmGrain;
        private ColorAdjustments _colorAdjustments;

        private float _damageFlash;
        private float _whiteFlash;
        private float _shakeTimer;
        private float _shakeMagnitude;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            if (aiDirector == null) aiDirector = FindFirstObjectByType<AIDirector>();
            if (player == null) player = FindFirstObjectByType<PlayerContext>();
            if (postProcessVolume == null) postProcessVolume = FindFirstObjectByType<Volume>();

            CacheOverrides();
        }

        public void Configure(Volume volume, AIDirector director, PlayerContext playerRef)
        {
            postProcessVolume = volume;
            aiDirector = director;
            player = playerRef;
            CacheOverrides();
        }

        private void CacheOverrides()
        {
            if (postProcessVolume == null || postProcessVolume.profile == null) return;
            postProcessVolume.profile.TryGet(out _vignette);
            postProcessVolume.profile.TryGet(out _chromatic);
            postProcessVolume.profile.TryGet(out _filmGrain);
            postProcessVolume.profile.TryGet(out _colorAdjustments);
        }

        public void TriggerDamageFlash()
        {
            _damageFlash = 1f;
        }

        public void TriggerWhiteFlash()
        {
            _whiteFlash = 1f;
        }

        public void TriggerCameraShake(float duration, float magnitude)
        {
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
            _shakeMagnitude = Mathf.Max(_shakeMagnitude, magnitude);
        }

        private void Update()
        {
            UpdateCameraShake();
            UpdatePostProcessing();
        }

        private void UpdateCameraShake()
        {
            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.unscaledDeltaTime;
                float strength = _shakeMagnitude * 12f * SettingsManager.MotionScale * Mathf.Clamp01(_shakeTimer * 3f);
                CurrentCameraShakeEuler = new Vector3(
                    Random.Range(-strength, strength),
                    Random.Range(-strength, strength),
                    Random.Range(-strength * 0.6f, strength * 0.6f));
            }
            else
            {
                _shakeMagnitude = 0f;
                CurrentCameraShakeEuler = Vector3.Lerp(CurrentCameraShakeEuler, Vector3.zero, Time.unscaledDeltaTime * 12f);
            }
        }

        private void UpdatePostProcessing()
        {
            if (_damageFlash > 0f)
            {
                _damageFlash = Mathf.Max(0f, _damageFlash - Time.unscaledDeltaTime * 1.4f);
            }
            if (_whiteFlash > 0f)
            {
                _whiteFlash = Mathf.Max(0f, _whiteFlash - Time.unscaledDeltaTime * 0.9f);
            }

            float sterility = PorcelainStateManager.Instance != null ? PorcelainStateManager.Instance.SterilityProgress : 0f;
            bool isPrologue = PorcelainStateManager.Instance != null && PorcelainStateManager.Instance.CurrentAct == StoryAct.Prologue_Bathroom;

            float tension = aiDirector != null ? aiDirector.TensionNormalized : 0f;
            if (isPrologue) tension = Mathf.Max(tension, 0.55f); // Anxious tight vignette in Prologue Bathroom

            float injuryFactor = 0f;
            if (player != null && player.Vitals != null)
            {
                if (player.Vitals.CurrentHealth == 2) injuryFactor = 0.35f;
                else if (player.Vitals.CurrentHealth <= 1) injuryFactor = 0.78f + 0.15f * Mathf.Sin(Time.unscaledTime * 5.5f);
            }

            float redWeight = Mathf.Clamp01(Mathf.Max(_damageFlash, injuryFactor));

            if (_vignette != null)
            {
                float targetIntensity = Mathf.Lerp(baseVignetteIntensity, maxTensionVignette, Mathf.Max(tension, redWeight));
                _vignette.intensity.value = Mathf.Lerp(_vignette.intensity.value, targetIntensity, Time.unscaledDeltaTime * 6f);
                _vignette.color.value = Color.Lerp(normalVignetteColor, damageVignetteColor, redWeight);
            }

            if (_chromatic != null)
            {
                float targetChromatic = Mathf.Max(tension * tension * maxChromaticAberration, _damageFlash * 0.75f);
                _chromatic.intensity.value = Mathf.Lerp(_chromatic.intensity.value, targetChromatic, Time.unscaledDeltaTime * 8f);
            }

            if (_filmGrain != null)
            {
                _filmGrain.intensity.value = Mathf.Lerp(baseFilmGrain, 0.65f, tension);
            }

            // Reverse-horror color drain (Jilid I) vs Survival-empathy warm color restoration & Tear Vision shimmer (Jilid II)
            if (_colorAdjustments != null)
            {
                float targetSat = Mathf.Lerp(-10f, -86f, sterility);
                float targetExp = Mathf.Lerp(-0.18f, 0.25f, sterility) + _whiteFlash * 3.8f;

                if (Jilid2StateManager.Instance != null)
                {
                    float humanity = Jilid2StateManager.Instance.RestoredHumanity;
                    targetSat = Mathf.Lerp(-72f, 8f, humanity); // Warmth returns as Nara stitches herself back!
                    targetExp = Mathf.Lerp(-0.22f, 0.05f, humanity) + _whiteFlash * 3.8f;

                    if (Jilid2StateManager.Instance.TearVisionActive && _chromatic != null)
                    {
                        _chromatic.intensity.value = Mathf.Lerp(_chromatic.intensity.value, 0.42f + 0.12f * Mathf.Sin(Time.unscaledTime * 3.5f), Time.unscaledDeltaTime * 6f);
                    }
                    if (Jilid2StateManager.Instance.IsHoldingBreath && _vignette != null)
                    {
                        _vignette.intensity.value = Mathf.Lerp(_vignette.intensity.value, 0.56f, Time.unscaledDeltaTime * 6f);
                    }
                }

                if (Jilid3StateManager.Instance != null)
                {
                    if (Jilid3StateManager.Instance.IsKintsugiActive)
                    {
                        targetSat = 18f;
                        targetExp = 0.28f;
                    }
                    else
                    {
                        float erase = Jilid3StateManager.Instance.WhiteErasureLevel;
                        targetSat = Mathf.Lerp(-12f, -100f, erase);
                        targetExp = Mathf.Lerp(-0.12f, 2.4f, erase) + _whiteFlash * 3.8f;
                    }
                }

                _colorAdjustments.saturation.value = Mathf.Lerp(_colorAdjustments.saturation.value, targetSat, Time.unscaledDeltaTime * 2.5f);
                _colorAdjustments.postExposure.value = Mathf.Lerp(_colorAdjustments.postExposure.value, targetExp + SettingsManager.GammaOffset, Time.unscaledDeltaTime * 4.5f);
            }
        }
    }
}
