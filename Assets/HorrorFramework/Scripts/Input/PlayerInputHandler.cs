using System;
using UnityEngine;
using HorrorFramework.Core;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace HorrorFramework.Input
{
    /// <summary>
    /// Unified input handler supporting both Keyboard+Mouse and Gamepad (Xbox/PlayStation)
    /// via Unity's New Input System, with automatic active-device detection for dynamic prompts.
    /// </summary>
    public class PlayerInputHandler : MonoBehaviour
    {
        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }
        public bool IsLookFromGamepad { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool CrouchToggled { get; private set; }
        public bool InteractHeld { get; private set; }
        public bool HoldBreathHeld { get; private set; }

        public event Action OnInteractPressed;
        public event Action OnFlashlightPressed;
        public event Action OnTearVisionPressed;
        public event Action OnUseItemPressed;
        public event Action OnPausePressed;
        public event Action OnCancelPressed;
        public event Action<int> OnHotbarSlotSelected;
        public event Action<int> OnHotbarStep;
        public event Action OnDebugTogglePressed;

        private bool _sprintToggleGamepad;

#if ENABLE_INPUT_SYSTEM
        private InputActionMap _gameplayMap;
        private InputAction _moveAction;
        private InputAction _lookMouseAction;
        private InputAction _lookStickAction;
        private InputAction _sprintHoldAction;
        private InputAction _sprintToggleAction;
        private InputAction _crouchAction;
        private InputAction _interactAction;
        private InputAction _flashlightAction;
        private InputAction _holdBreathAction;
        private InputAction _tearVisionAction;
        private InputAction _useItemAction;
        private InputAction _pauseAction;
        private InputAction _cancelAction;
        private InputAction _hotbarPrevAction;
        private InputAction _hotbarNextAction;
        private InputAction _scrollAction;
        private InputAction _debugAction;
        private InputAction[] _slotActions;

        private void Awake()
        {
            BuildInputActions();
        }

        private void OnEnable()
        {
            _gameplayMap?.Enable();
        }

        private void OnDisable()
        {
            _gameplayMap?.Disable();
        }

        private void OnDestroy()
        {
            _gameplayMap?.Dispose();
        }

        private void BuildInputActions()
        {
            _gameplayMap = new InputActionMap("HorrorGameplay");

            // Move: WASD + Arrows + Gamepad Left Stick
            _moveAction = _gameplayMap.AddAction("Move", InputActionType.Value);
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            _moveAction.AddBinding("<Gamepad>/leftStick");

            // Look: Mouse Delta vs Gamepad Right Stick
            _lookMouseAction = _gameplayMap.AddAction("LookMouse", InputActionType.Value, "<Mouse>/delta");
            _lookStickAction = _gameplayMap.AddAction("LookStick", InputActionType.Value, "<Gamepad>/rightStick");

            // Sprint: Shift (Hold) + Gamepad Left Stick Press (Toggle)
            _sprintHoldAction = _gameplayMap.AddAction("SprintHold", InputActionType.Button, "<Keyboard>/leftShift");
            _sprintToggleAction = _gameplayMap.AddAction("SprintToggle", InputActionType.Button, "<Gamepad>/leftStickPress");
            _sprintToggleAction.performed += ctx =>
            {
                NotifyScheme(ctx);
                _sprintToggleGamepad = !_sprintToggleGamepad;
            };

            // Crouch: Left Ctrl / C / Gamepad East (B / Circle)
            _crouchAction = _gameplayMap.AddAction("Crouch", InputActionType.Button);
            _crouchAction.AddBinding("<Keyboard>/leftCtrl");
            _crouchAction.AddBinding("<Keyboard>/c");
            _crouchAction.AddBinding("<Gamepad>/buttonEast");
            _crouchAction.performed += ctx =>
            {
                NotifyScheme(ctx);
                CrouchToggled = !CrouchToggled;
                if (CrouchToggled) _sprintToggleGamepad = false;
            };

            // Interact: E / Gamepad West (X / Square)
            _interactAction = _gameplayMap.AddAction("Interact", InputActionType.Button);
            _interactAction.AddBinding("<Keyboard>/e");
            _interactAction.AddBinding("<Gamepad>/buttonWest");
            _interactAction.performed += ctx =>
            {
                NotifyScheme(ctx);
                OnInteractPressed?.Invoke();
            };

            // Flashlight: F / Gamepad North (Y / Triangle)
            _flashlightAction = _gameplayMap.AddAction("Flashlight", InputActionType.Button);
            _flashlightAction.AddBinding("<Keyboard>/f");
            _flashlightAction.AddBinding("<Gamepad>/buttonNorth");
            _flashlightAction.performed += ctx =>
            {
                NotifyScheme(ctx);
                OnFlashlightPressed?.Invoke();
            };

            // Hold Breath (Jilid II — suppress emotion symptoms near Overseers): Space / Gamepad LT
            _holdBreathAction = _gameplayMap.AddAction("HoldBreath", InputActionType.Button);
            _holdBreathAction.AddBinding("<Keyboard>/space");
            _holdBreathAction.AddBinding("<Gamepad>/leftTrigger");

            // Tear Refraction Vision (Jilid II — reveal Aksa's optical illusions): V / Gamepad Right Stick Press
            _tearVisionAction = _gameplayMap.AddAction("TearVision", InputActionType.Button);
            _tearVisionAction.AddBinding("<Keyboard>/v");
            _tearVisionAction.AddBinding("<Gamepad>/rightStickPress");
            _tearVisionAction.performed += ctx =>
            {
                NotifyScheme(ctx);
                OnTearVisionPressed?.Invoke();
            };

            // Use selected inventory item: Right Mouse / Q / Gamepad Right Shoulder (RB)
            _useItemAction = _gameplayMap.AddAction("UseItem", InputActionType.Button);
            _useItemAction.AddBinding("<Mouse>/rightButton");
            _useItemAction.AddBinding("<Keyboard>/q");
            _useItemAction.AddBinding("<Gamepad>/rightShoulder");
            _useItemAction.performed += ctx =>
            {
                NotifyScheme(ctx);
                OnUseItemPressed?.Invoke();
            };

            // Pause: Escape / Gamepad Start
            _pauseAction = _gameplayMap.AddAction("Pause", InputActionType.Button);
            _pauseAction.AddBinding("<Keyboard>/escape");
            _pauseAction.AddBinding("<Gamepad>/start");
            _pauseAction.performed += ctx =>
            {
                NotifyScheme(ctx);
                OnPausePressed?.Invoke();
            };

            // Cancel (Close Note / Back): Tab / B / Circle
            _cancelAction = _gameplayMap.AddAction("Cancel", InputActionType.Button);
            _cancelAction.AddBinding("<Keyboard>/tab");
            _cancelAction.AddBinding("<Gamepad>/buttonEast");
            _cancelAction.performed += ctx =>
            {
                NotifyScheme(ctx);
                OnCancelPressed?.Invoke();
            };

            // Hotbar step: Gamepad D-Pad Left/Right & LB/RB
            _hotbarPrevAction = _gameplayMap.AddAction("HotbarPrev", InputActionType.Button);
            _hotbarPrevAction.AddBinding("<Gamepad>/dpad/left");
            _hotbarPrevAction.AddBinding("<Gamepad>/leftShoulder");
            _hotbarPrevAction.performed += ctx =>
            {
                NotifyScheme(ctx);
                OnHotbarStep?.Invoke(-1);
            };

            _hotbarNextAction = _gameplayMap.AddAction("HotbarNext", InputActionType.Button);
            _hotbarNextAction.AddBinding("<Gamepad>/dpad/right");
            _hotbarNextAction.performed += ctx =>
            {
                NotifyScheme(ctx);
                OnHotbarStep?.Invoke(1);
            };

            _scrollAction = _gameplayMap.AddAction("HotbarScroll", InputActionType.Value, "<Mouse>/scroll");

            // Number keys 1-6 for hotbar
            _slotActions = new InputAction[6];
            for (int i = 0; i < 6; i++)
            {
                int slotIndex = i;
                _slotActions[i] = _gameplayMap.AddAction($"Slot{i + 1}", InputActionType.Button, $"<Keyboard>/{i + 1}");
                _slotActions[i].performed += ctx =>
                {
                    NotifyScheme(ctx);
                    OnHotbarSlotSelected?.Invoke(slotIndex);
                };
            }

            // F3 debug overlay for AI Director testing
            _debugAction = _gameplayMap.AddAction("DebugToggle", InputActionType.Button, "<Keyboard>/f3");
            _debugAction.performed += _ => OnDebugTogglePressed?.Invoke();

            LoadSavedBindingOverrides();
        }

        /// <summary>
        /// Loads user-remapped keyboard/gamepad controls saved via SettingsManager.
        /// </summary>
        public void LoadSavedBindingOverrides()
        {
            if (_gameplayMap == null) return;
            if (!string.IsNullOrEmpty(SettingsManager.InputBindingOverridesJson))
            {
                _gameplayMap.LoadBindingOverridesFromJson(SettingsManager.InputBindingOverridesJson);
            }
            SyncDynamicPromptNames();
        }

        /// <summary>
        /// Starts interactive rebinding for an action ("Interact", "Flashlight", "Crouch", "SprintHold", "HoldBreath", "TearVision").
        /// </summary>
        public void StartInteractiveRebind(string actionName, Action<string> onComplete)
        {
            if (_gameplayMap == null) { onComplete?.Invoke("N/A"); return; }
            InputAction action = _gameplayMap.FindAction(actionName);
            if (action == null) { onComplete?.Invoke("N/A"); return; }

            _gameplayMap.Disable();
            action.PerformInteractiveRebinding(0)
                .WithCancelingThrough("<Keyboard>/escape")
                .OnCancel(op =>
                {
                    op.Dispose();
                    _gameplayMap.Enable();
                    onComplete?.Invoke(GetActionDisplayKey(actionName));
                })
                .OnComplete(op =>
                {
                    op.Dispose();
                    _gameplayMap.Enable();
                    SettingsManager.SaveBindingOverrides(_gameplayMap.SaveBindingOverridesAsJson());
                    SyncDynamicPromptNames();
                    onComplete?.Invoke(GetActionDisplayKey(actionName));
                })
                .Start();
        }

        public void ResetAllBindings()
        {
            if (_gameplayMap == null) return;
            _gameplayMap.RemoveAllBindingOverrides();
            SettingsManager.ClearBindingOverrides();
            SyncDynamicPromptNames();
        }

        public string GetActionDisplayKey(string actionName)
        {
            if (_gameplayMap == null) return "-";
            InputAction action = _gameplayMap.FindAction(actionName);
            if (action == null || action.bindings.Count == 0) return "-";
            return action.GetBindingDisplayString(0);
        }

        private void SyncDynamicPromptNames()
        {
            InputDevicePrompt.SetCustomKeyboardOverrides(
                GetActionDisplayKey("Interact"),
                GetActionDisplayKey("Flashlight"),
                GetActionDisplayKey("Crouch"),
                GetActionDisplayKey("SprintHold"),
                GetActionDisplayKey("HoldBreath"),
                GetActionDisplayKey("TearVision"));
        }

        private void NotifyScheme(InputAction.CallbackContext ctx)
        {
            if (ctx.control?.device is Gamepad)
                InputDevicePrompt.SetScheme(ActiveInputScheme.Gamepad);
            else if (ctx.control?.device is Keyboard || ctx.control?.device is Mouse)
                InputDevicePrompt.SetScheme(ActiveInputScheme.KeyboardMouse);
        }

        private void Update()
        {
            MoveInput = _moveAction.ReadValue<Vector2>();
            if (MoveInput.sqrMagnitude > 0.04f && _moveAction.activeControl != null)
            {
                if (_moveAction.activeControl.device is Gamepad)
                    InputDevicePrompt.SetScheme(ActiveInputScheme.Gamepad);
                else
                    InputDevicePrompt.SetScheme(ActiveInputScheme.KeyboardMouse);
            }

            Vector2 mouseDelta = _lookMouseAction.ReadValue<Vector2>();
            Vector2 stickDelta = _lookStickAction.ReadValue<Vector2>();

            if (stickDelta.sqrMagnitude > 0.01f)
            {
                LookInput = stickDelta;
                IsLookFromGamepad = true;
                InputDevicePrompt.SetScheme(ActiveInputScheme.Gamepad);
            }
            else
            {
                LookInput = mouseDelta;
                IsLookFromGamepad = false;
                if (mouseDelta.sqrMagnitude > 0.25f)
                    InputDevicePrompt.SetScheme(ActiveInputScheme.KeyboardMouse);
            }

            if (MoveInput.sqrMagnitude < 0.02f)
            {
                _sprintToggleGamepad = false;
            }

            SprintHeld = _sprintHoldAction.IsPressed() || _sprintToggleGamepad;
            InteractHeld = _interactAction != null && _interactAction.IsPressed();
            HoldBreathHeld = _holdBreathAction != null && _holdBreathAction.IsPressed();
            if (SprintHeld && CrouchToggled)
            {
                CrouchToggled = false;
            }

            Vector2 scroll = _scrollAction.ReadValue<Vector2>();
            if (Mathf.Abs(scroll.y) > 0.1f)
            {
                InputDevicePrompt.SetScheme(ActiveInputScheme.KeyboardMouse);
                OnHotbarStep?.Invoke(scroll.y > 0f ? -1 : 1);
            }
        }
#else
        private void Update()
        {
            MoveInput = new Vector2(UnityEngine.Input.GetAxisRaw("Horizontal"), UnityEngine.Input.GetAxisRaw("Vertical"));
            LookInput = new Vector2(UnityEngine.Input.GetAxis("Mouse X") * 12f, UnityEngine.Input.GetAxis("Mouse Y") * 12f);
            IsLookFromGamepad = false;

            if (UnityEngine.Input.GetKeyDown(KeyCode.LeftControl) || UnityEngine.Input.GetKeyDown(KeyCode.C))
                CrouchToggled = !CrouchToggled;

            SprintHeld = UnityEngine.Input.GetKey(KeyCode.LeftShift);
            InteractHeld = UnityEngine.Input.GetKey(KeyCode.E);
            HoldBreathHeld = UnityEngine.Input.GetKey(KeyCode.Space);
            if (SprintHeld) CrouchToggled = false;

            if (UnityEngine.Input.GetKeyDown(KeyCode.E)) OnInteractPressed?.Invoke();
            if (UnityEngine.Input.GetKeyDown(KeyCode.F)) OnFlashlightPressed?.Invoke();
            if (UnityEngine.Input.GetKeyDown(KeyCode.V)) OnTearVisionPressed?.Invoke();
            if (UnityEngine.Input.GetMouseButtonDown(1) || UnityEngine.Input.GetKeyDown(KeyCode.Q)) OnUseItemPressed?.Invoke();
            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape)) OnPausePressed?.Invoke();
            if (UnityEngine.Input.GetKeyDown(KeyCode.Tab)) OnCancelPressed?.Invoke();
            if (UnityEngine.Input.GetKeyDown(KeyCode.F3)) OnDebugTogglePressed?.Invoke();

            for (int i = 0; i < 6; i++)
            {
                if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha1 + i))
                    OnHotbarSlotSelected?.Invoke(i);
            }

            float scroll = UnityEngine.Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.1f)
                OnHotbarStep?.Invoke(scroll > 0f ? -1 : 1);
        }

        public void StartInteractiveRebind(string actionName, Action<string> onComplete) => onComplete?.Invoke("Legacy");
        public void ResetAllBindings() { SettingsManager.ClearBindingOverrides(); }
        public string GetActionDisplayKey(string actionName) => actionName;
#endif

        public void SetCrouch(bool crouch)
        {
            CrouchToggled = crouch;
        }
    }
}
