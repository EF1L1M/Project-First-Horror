using UnityEngine;
using UnityEngine.UI;
using HorrorFramework.AI;
using HorrorFramework.Core;
using HorrorFramework.Inventory;
using HorrorFramework.Player;
using HorrorFramework.Story.Jilid2;
using HorrorFramework.Story.Jilid3;

namespace HorrorFramework.UI
{
    /// <summary>
    /// Minimalist horror HUD: crosshair, dynamic interact prompt, objective tracker,
    /// 6-slot hotbar, flashlight battery, fading stamina bar, health/injury indicators, toast, and [F3] AI debug.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Root")]
        [SerializeField] private GameObject hudRoot;

        [Header("Crosshair & Prompts")]
        [SerializeField] private Image crosshairDot;
        [SerializeField] private Text interactPromptText;
        [SerializeField] private Text objectiveText;
        [SerializeField] private Text controlsHintText;

        [Header("Vitals & Flashlight")]
        [SerializeField] private Image staminaFill;
        [SerializeField] private CanvasGroup staminaGroup;
        [SerializeField] private Image batteryFill;
        [SerializeField] private Text batteryPercentText;
        [SerializeField] private Image[] healthPips;
        [SerializeField] private Image injuryOverlay;

        [Header("6-Slot Hotbar")]
        [SerializeField] private Image[] slotBackgrounds;
        [SerializeField] private Text[] slotLabels;
        [SerializeField] private Text selectedItemNameText;

        [Header("Toast & Debug")]
        [SerializeField] private Text toastText;
        [SerializeField] private CanvasGroup toastGroup;
        [SerializeField] private Text debugTelemetryText;

        private PlayerContext _player;
        private StalkerAI _stalker;
        private AIDirector _director;
        private float _toastTimer;
        private bool _showDebug;

        private static readonly Color SlotNormalColor = new Color(0.08f, 0.09f, 0.11f, 0.78f);
        private static readonly Color SlotSelectedColor = new Color(0.32f, 0.36f, 0.42f, 0.94f);

        public void Configure(
            GameObject root,
            Image crosshair,
            Text promptTxt,
            Text objTxt,
            Text hintsTxt,
            Image stamFill,
            CanvasGroup stamGroup,
            Image batFill,
            Text batTxt,
            Image[] hpPips,
            Image hurtOverlay,
            Image[] slotBgs,
            Text[] slotTxts,
            Text selectedItemTxt,
            Text toastTxt,
            CanvasGroup toastGrp,
            Text debugTxt)
        {
            hudRoot = root;
            crosshairDot = crosshair;
            interactPromptText = promptTxt;
            objectiveText = objTxt;
            controlsHintText = hintsTxt;
            staminaFill = stamFill;
            staminaGroup = stamGroup;
            batteryFill = batFill;
            batteryPercentText = batTxt;
            healthPips = hpPips;
            injuryOverlay = hurtOverlay;
            slotBackgrounds = slotBgs;
            slotLabels = slotTxts;
            selectedItemNameText = selectedItemTxt;
            toastText = toastTxt;
            toastGroup = toastGrp;
            debugTelemetryText = debugTxt;
        }

        private void Start()
        {
            _player = FindFirstObjectByType<PlayerContext>();
            _stalker = FindFirstObjectByType<StalkerAI>();
            _director = FindFirstObjectByType<AIDirector>();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged += HandleGameStateChanged;
                GameManager.Instance.OnObjectiveChanged += HandleObjectiveChanged;
                GameManager.Instance.OnToastMessage += HandleToast;
                HandleObjectiveChanged(GameManager.Instance.CurrentObjectiveText);
                HandleGameStateChanged(GameManager.Instance.CurrentState);
            }

            if (_player != null)
            {
                if (_player.Interactor != null)
                    _player.Interactor.OnPromptUpdated += HandlePromptUpdated;
                if (_player.Vitals != null)
                {
                    _player.Vitals.OnHealthChanged += HandleHealthChanged;
                    _player.Vitals.OnStaminaChanged += HandleStaminaChanged;
                    HandleHealthChanged(_player.Vitals.CurrentHealth, _player.Vitals.MaxHealth);
                    HandleStaminaChanged(_player.Vitals.StaminaNormalized);
                }
                if (_player.Flashlight != null)
                {
                    _player.Flashlight.OnFlashlightChanged += HandleFlashlightChanged;
                    HandleFlashlightChanged(_player.Flashlight.BatteryPercent, _player.Flashlight.IsOn);
                }
                if (_player.Inventory != null)
                {
                    _player.Inventory.OnInventoryChanged += RefreshHotbar;
                    _player.Inventory.OnSelectionChanged += HandleSelectionChanged;
                    RefreshHotbar();
                }
                if (_player.Input != null)
                {
                    _player.Input.OnDebugTogglePressed += ToggleDebug;
                }
            }

            InputDevicePrompt.OnSchemeChanged += HandleSchemeChanged;
            RefreshControlsHint();

            if (debugTelemetryText != null) debugTelemetryText.gameObject.SetActive(false);
            if (toastGroup != null) toastGroup.alpha = 0f;
        }

        private void OnDestroy()
        {
            InputDevicePrompt.OnSchemeChanged -= HandleSchemeChanged;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged -= HandleGameStateChanged;
                GameManager.Instance.OnObjectiveChanged -= HandleObjectiveChanged;
                GameManager.Instance.OnToastMessage -= HandleToast;
            }
            if (_player != null)
            {
                if (_player.Interactor != null) _player.Interactor.OnPromptUpdated -= HandlePromptUpdated;
                if (_player.Vitals != null)
                {
                    _player.Vitals.OnHealthChanged -= HandleHealthChanged;
                    _player.Vitals.OnStaminaChanged -= HandleStaminaChanged;
                }
                if (_player.Flashlight != null) _player.Flashlight.OnFlashlightChanged -= HandleFlashlightChanged;
                if (_player.Inventory != null)
                {
                    _player.Inventory.OnInventoryChanged -= RefreshHotbar;
                    _player.Inventory.OnSelectionChanged -= HandleSelectionChanged;
                }
                if (_player.Input != null) _player.Input.OnDebugTogglePressed -= ToggleDebug;
            }
        }

        private void HandleSelectionChanged(int _) => RefreshHotbar();
        private void HandleSchemeChanged(ActiveInputScheme _) => RefreshControlsHint();

        private void Update()
        {
            if (_toastTimer > 0f && toastGroup != null)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                toastGroup.alpha = Mathf.Clamp01(_toastTimer * 1.4f);
            }

            // Jilid II Survival-Empathy HUD status on top-right battery/status line when Jilid2StateManager is active
            if (Jilid2StateManager.Instance != null && batteryPercentText != null)
            {
                var j2 = Jilid2StateManager.Instance;
                string breathTag = j2.IsHoldingBreath ? "TAHAN NAPAS" : $"NAPAS {j2.BreathNormalized * 100f:F0}%";
                string tearTag = j2.HasWeepingEyes
                    ? (j2.TearVisionActive ? "AIR MATA: AKTIF" : $"AIR MATA: OFF ({InputDevicePrompt.TearVisionKey})")
                    : "PORSELEN RETAK";
                batteryPercentText.text = $"{breathTag}  |  {tearTag}";
                if (batteryFill != null)
                {
                    batteryFill.fillAmount = j2.BreathNormalized;
                    batteryFill.color = j2.IsBreathExhausted
                        ? new Color(0.95f, 0.22f, 0.22f)
                        : (j2.IsHoldingBreath ? new Color(0.45f, 0.85f, 1f) : new Color(0.85f, 0.9f, 0.96f));
                }
            }

            // Jilid III Meta-UI White Erasure ("Prosedur Putih" literally erases HUD elements!)
            if (Jilid3StateManager.Instance != null)
            {
                float erase = Jilid3StateManager.Instance.WhiteErasureLevel;
                if (controlsHintText != null)
                {
                    Color c = controlsHintText.color;
                    c.a = Mathf.Clamp01(1f - erase * 1.8f);
                    controlsHintText.color = c;
                }
                if (crosshairDot != null)
                {
                    Color c = crosshairDot.color;
                    c.a = Mathf.Clamp01(0.75f - erase * 1.3f);
                    crosshairDot.color = c;
                }
                if (objectiveText != null && erase > 0.68f)
                {
                    objectiveText.text = "[ ██████████  ██████  █████ ]";
                }
                else if (objectiveText != null && GameManager.Instance != null)
                {
                    objectiveText.text = $"OBJECTIVE: {GameManager.Instance.CurrentObjectiveText}";
                }
            }

            if (staminaGroup != null && _player != null && _player.Vitals != null)
            {
                float targetAlpha = _player.Vitals.StaminaNormalized < 0.98f ? 0.92f : 0f;
                staminaGroup.alpha = Mathf.Lerp(staminaGroup.alpha, targetAlpha, Time.deltaTime * 6f);
            }

            if (injuryOverlay != null && _player != null && _player.Vitals != null)
            {
                float targetRed = 0f;
                if (_player.Vitals.CurrentHealth == 2) targetRed = 0.14f;
                else if (_player.Vitals.CurrentHealth <= 1) targetRed = 0.32f + 0.1f * Mathf.Sin(Time.unscaledTime * 5f);

                Color c = injuryOverlay.color;
                c.a = Mathf.Lerp(c.a, targetRed, Time.unscaledDeltaTime * 5f);
                injuryOverlay.color = c;
            }

            if (_showDebug && debugTelemetryText != null)
            {
                string stateStr = _stalker != null ? _stalker.CurrentState.ToString() : "N/A";
                float susp = _stalker != null ? _stalker.SuspicionNormalized * 100f : 0f;
                float spd = _stalker != null ? _stalker.CurrentEffectiveSpeed : 0f;
                string phaseStr = _director != null ? _director.CurrentPhase.ToString() : "N/A";
                float menace = _director != null ? _director.MenaceGauge : 0f;
                float dist = _director != null ? _director.DistanceToPlayer : 0f;
                string graceStr = (_director != null && _director.IsInGracePeriod) ? " [GRACE]" : string.Empty;
                string perfStr = PerformanceProfilerHUD.Instance != null
                    ? "\n" + PerformanceProfilerHUD.Instance.BuildCompactHudSummary()
                    : string.Empty;

                debugTelemetryText.text =
                    $"[F3 AI & 60+ FPS PROFILER]{graceStr}\n" +
                    $"Stalker: {stateStr} ({spd:F1} m/s) | Suspicion: {susp:F0}%\n" +
                    $"Director: {phaseStr} | Menace: {menace:F0}/100 | Dist: {dist:F1}m{perfStr}";
            }
        }

        private void ToggleDebug()
        {
            _showDebug = !_showDebug;
            if (debugTelemetryText != null)
                debugTelemetryText.gameObject.SetActive(_showDebug);
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (hudRoot != null)
            {
                hudRoot.SetActive(state == GameState.Playing);
            }
        }

        private void HandleObjectiveChanged(string text)
        {
            if (objectiveText != null) objectiveText.text = $"OBJECTIVE: {text}";
        }

        private void HandlePromptUpdated(string prompt, bool hasTarget)
        {
            if (interactPromptText != null)
            {
                interactPromptText.text = prompt;
                interactPromptText.gameObject.SetActive(!string.IsNullOrEmpty(prompt));
            }
            if (crosshairDot != null)
            {
                crosshairDot.rectTransform.localScale = hasTarget ? Vector3.one * 1.65f : Vector3.one;
                crosshairDot.color = hasTarget ? new Color(1f, 0.92f, 0.55f, 0.95f) : new Color(1f, 1f, 1f, 0.55f);
            }
        }

        private void HandleHealthChanged(int current, int max)
        {
            if (healthPips == null) return;
            for (int i = 0; i < healthPips.Length; i++)
            {
                if (healthPips[i] == null) continue;
                bool filled = i < current;
                healthPips[i].color = filled
                    ? (current == 1 ? new Color(0.95f, 0.15f, 0.15f, 0.95f) : new Color(0.85f, 0.88f, 0.9f, 0.9f))
                    : new Color(0.25f, 0.25f, 0.28f, 0.35f);
            }
        }

        private void HandleStaminaChanged(float normalized)
        {
            if (staminaFill != null)
            {
                staminaFill.fillAmount = normalized;
                bool exhausted = _player != null && _player.Vitals != null && _player.Vitals.IsExhausted;
                staminaFill.color = exhausted ? new Color(0.9f, 0.35f, 0.2f, 0.9f) : new Color(0.82f, 0.88f, 0.95f, 0.85f);
            }
        }

        private void HandleFlashlightChanged(float percent, bool isOn)
        {
            if (batteryFill != null)
            {
                batteryFill.fillAmount = Mathf.Clamp01(percent / 100f);
                batteryFill.color = percent <= 20f
                    ? new Color(0.95f, 0.25f, 0.2f, 0.95f)
                    : (isOn ? new Color(1f, 0.9f, 0.45f, 0.95f) : new Color(0.55f, 0.58f, 0.62f, 0.8f));
            }
            if (batteryPercentText != null)
            {
                batteryPercentText.text = $"LIGHT {(isOn ? "ON" : "OFF")}  {percent:F0}%";
            }
        }

        private void RefreshHotbar()
        {
            if (_player == null || _player.Inventory == null) return;
            InventorySystem inv = _player.Inventory;

            for (int i = 0; i < InventorySystem.MaxSlots; i++)
            {
                ItemData item = inv.GetSlot(i);
                bool selected = i == inv.SelectedSlotIndex;

                if (slotBackgrounds != null && i < slotBackgrounds.Length && slotBackgrounds[i] != null)
                {
                    slotBackgrounds[i].color = selected ? SlotSelectedColor : SlotNormalColor;
                }

                if (slotLabels != null && i < slotLabels.Length && slotLabels[i] != null)
                {
                    slotLabels[i].text = item != null ? $"{i + 1}\n{item.shortCode}" : $"{i + 1}\n-";
                    slotLabels[i].color = item != null ? item.badgeColor : new Color(0.55f, 0.55f, 0.58f, 0.65f);
                }
            }

            if (selectedItemNameText != null)
            {
                ItemData sel = inv.SelectedItem;
                selectedItemNameText.text = sel != null
                    ? $"{sel.displayName}  ({InputDevicePrompt.UseItemKey} Use)"
                    : "Empty Slot";
            }
        }

        private void RefreshControlsHint()
        {
            if (controlsHintText == null) return;
            controlsHintText.text =
                $"{InputDevicePrompt.FlashlightKey} Flashlight  |  " +
                $"{InputDevicePrompt.SprintKey} Sprint  |  " +
                $"{InputDevicePrompt.CrouchKey} Crouch  |  " +
                $"{InputDevicePrompt.HotbarCycleKey} Items  |  " +
                $"{InputDevicePrompt.PauseKey} Pause";
            RefreshHotbar();
        }

        private void HandleToast(string msg)
        {
            if (toastText != null) toastText.text = msg;
            if (toastGroup != null) toastGroup.alpha = 1f;
            _toastTimer = 3.6f;
        }
    }
}
