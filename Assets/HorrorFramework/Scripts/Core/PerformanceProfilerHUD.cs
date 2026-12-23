using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace HorrorFramework.Core
{
    /// <summary>
    /// Lightweight zero-allocation runtime performance profiler & URP budget guardian.
    /// Tracks rolling FPS, 1% Low FPS, Frame Time (ms), Managed Memory (MB), and Active Shadow Lights
    /// for 60+ FPS verification in [F3] Debug HUD and blind Playtest Telemetry reports.
    /// </summary>
    public class PerformanceProfilerHUD : MonoBehaviour
    {
        public static PerformanceProfilerHUD Instance { get; private set; }

        private const int SampleCapacity = 120;
        private readonly float[] _frameTimes = new float[SampleCapacity];
        private readonly float[] _sortScratch = new float[SampleCapacity];
        private int _sampleIndex;
        private int _sampleCount;
        private float _recalcTimer;

        // Session-wide aggregates for Playtest Telemetry
        private double _sessionFpsSum;
        private int _sessionFpsSamples;
        private float _sessionMin1PercentLow = 999f;
        private float _below60Seconds;
        private float _totalTrackedSeconds;

        public float CurrentFps { get; private set; } = 60f;
        public float AverageFps { get; private set; } = 60f;
        public float OnePercentLowFps { get; private set; } = 60f;
        public float FrameTimeMs { get; private set; } = 16.6f;
        public float ManagedMemoryMb { get; private set; }
        public int ActiveLightCount { get; private set; }
        public int ActiveShadowLightCount { get; private set; }
        public bool IsHolding60Fps => AverageFps >= 58.5f;

        public float SessionAverageFps => _sessionFpsSamples > 0 ? (float)(_sessionFpsSum / _sessionFpsSamples) : AverageFps;
        public float SessionWorst1PercentLow => _sessionMin1PercentLow < 900f ? _sessionMin1PercentLow : OnePercentLowFps;
        public float PercentTimeAt60Plus => _totalTrackedSeconds > 0.1f ? Mathf.Clamp01(1f - (_below60Seconds / _totalTrackedSeconds)) * 100f : 100f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            ApplyRuntimeCameraAndUrpBudgets();
        }

        private void OnEnable()
        {
            SettingsManager.OnSettingsChanged += ApplyRuntimeCameraAndUrpBudgets;
        }

        private void OnDisable()
        {
            SettingsManager.OnSettingsChanged -= ApplyRuntimeCameraAndUrpBudgets;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (dt <= 0.0001f || dt > 0.5f) return;

            _frameTimes[_sampleIndex] = dt;
            _sampleIndex = (_sampleIndex + 1) % SampleCapacity;
            if (_sampleCount < SampleCapacity) _sampleCount++;

            if (GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.Playing)
            {
                _totalTrackedSeconds += dt;
                if (dt > (1f / 57f)) _below60Seconds += dt;
            }

            _recalcTimer += dt;
            if (_recalcTimer >= 0.35f)
            {
                _recalcTimer = 0f;
                RecalculateMetrics();
            }
        }

        private void RecalculateMetrics()
        {
            if (_sampleCount <= 0) return;

            float sum = 0f;
            for (int i = 0; i < _sampleCount; i++)
            {
                float ft = _frameTimes[i];
                sum += ft;
                _sortScratch[i] = ft;
            }

            float avgDt = sum / _sampleCount;
            AverageFps = avgDt > 0.0001f ? 1f / avgDt : 0f;
            FrameTimeMs = avgDt * 1000f;

            float latestDt = _frameTimes[(_sampleIndex - 1 + SampleCapacity) % SampleCapacity];
            CurrentFps = latestDt > 0.0001f ? 1f / latestDt : 0f;

            // Sort scratch slice ascending to find 99th-percentile frametime (= 1% Low FPS)
            Array.Sort(_sortScratch, 0, _sampleCount);
            int p99Index = Mathf.Clamp((int)(_sampleCount * 0.99f), 0, _sampleCount - 1);
            float p99Dt = _sortScratch[p99Index];
            OnePercentLowFps = p99Dt > 0.0001f ? 1f / p99Dt : 0f;

            ManagedMemoryMb = GC.GetTotalMemory(false) / (1024f * 1024f);

            // Track session performance when actively playing
            if ((GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.Playing) && _sampleCount >= 30)
            {
                _sessionFpsSum += AverageFps;
                _sessionFpsSamples++;
                if (OnePercentLowFps < _sessionMin1PercentLow && OnePercentLowFps > 1f)
                {
                    _sessionMin1PercentLow = OnePercentLowFps;
                }
            }

            RefreshLightCounts();
        }

        private void RefreshLightCounts()
        {
            Light[] lights = FindObjectsByType<Light>(FindObjectsSortMode.None);
            int total = 0;
            int shadowCasters = 0;
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] != null && lights[i].enabled && lights[i].gameObject.activeInHierarchy)
                {
                    total++;
                    if (lights[i].shadows != LightShadows.None) shadowCasters++;
                }
            }
            ActiveLightCount = total;
            ActiveShadowLightCount = shadowCasters;
        }

        public static void ApplyRuntimeCameraAndUrpBudgets()
        {
            if (Camera.main != null)
            {
                Camera.main.useOcclusionCulling = true;
                Camera.main.fieldOfView = SettingsManager.FieldOfView;
            }

            int q = SettingsManager.QualityLevelIndex;
            // Balanced per-preset budgets targeting stable 60+ FPS on mid-range GPUs
            float shadowDist = q <= 0 ? 18f : (q == 1 ? 28f : (q == 2 ? 42f : 58f));
            float lodBias = q <= 0 ? 0.72f : (q == 1 ? 0.95f : (q == 2 ? 1.2f : 1.5f));
            int pixelLights = q <= 0 ? 2 : (q == 1 ? 3 : (q == 2 ? 4 : 6));

            QualitySettings.shadowDistance = shadowDist;
            QualitySettings.lodBias = lodBias;
            QualitySettings.pixelLightCount = pixelLights;

            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
            {
                urp.shadowDistance = shadowDist;
            }
        }

        public string BuildCompactHudSummary()
        {
            string badge = IsHolding60Fps ? "STABIL 60+ FPS" : "DI BAWAH 60 FPS";
            return
                $"[PERF] {AverageFps:F0} FPS ({FrameTimeMs:F1} ms) | 1% Low: {OnePercentLowFps:F0} | {badge}\n" +
                $"Mem: {ManagedMemoryMb:F0} MB | Lights: {ActiveLightCount} (Shadows: {ActiveShadowLightCount}) | Occlusion: {(Camera.main != null && Camera.main.useOcclusionCulling ? "ON" : "OFF")}";
        }
    }
}
