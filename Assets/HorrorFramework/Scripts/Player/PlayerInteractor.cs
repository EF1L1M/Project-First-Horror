using System;
using UnityEngine;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.UI;

namespace HorrorFramework.Player
{
    /// <summary>
    /// Performs center-screen interaction raycasts and routes high-level player action inputs.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private float interactDistance = 2.8f;
        [SerializeField] private LayerMask interactLayerMask = ~0;

        public IInteractable CurrentTarget { get; private set; }
        public string CurrentPrompt { get; private set; } = string.Empty;

        public event Action<string, bool> OnPromptUpdated;

        private PlayerContext _context;
        private SubtitleUI _subtitleUI;
        private IHoldInteractable _activeHoldTarget;
        private float _holdElapsed;

        private void Awake()
        {
            _context = GetComponent<PlayerContext>();
        }

        private void Start()
        {
            _subtitleUI = FindFirstObjectByType<SubtitleUI>();
        }

        private void OnEnable()
        {
            if (_context == null) _context = GetComponent<PlayerContext>();
            if (_context != null && _context.Input != null)
            {
                _context.Input.OnInteractPressed += HandleInteract;
                _context.Input.OnFlashlightPressed += HandleFlashlight;
                _context.Input.OnUseItemPressed += HandleUseItem;
                _context.Input.OnPausePressed += HandlePause;
                _context.Input.OnCancelPressed += HandleCancel;
                _context.Input.OnHotbarSlotSelected += HandleSlotSelected;
                _context.Input.OnHotbarStep += HandleHotbarStep;
            }

            InputDevicePrompt.OnSchemeChanged += HandleInputSchemeChanged;
        }

        private void OnDisable()
        {
            if (_context != null && _context.Input != null)
            {
                _context.Input.OnInteractPressed -= HandleInteract;
                _context.Input.OnFlashlightPressed -= HandleFlashlight;
                _context.Input.OnUseItemPressed -= HandleUseItem;
                _context.Input.OnPausePressed -= HandlePause;
                _context.Input.OnCancelPressed -= HandleCancel;
                _context.Input.OnHotbarSlotSelected -= HandleSlotSelected;
                _context.Input.OnHotbarStep -= HandleHotbarStep;
            }

            InputDevicePrompt.OnSchemeChanged -= HandleInputSchemeChanged;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                SetPrompt(string.Empty, false);
                CurrentTarget = null;
                return;
            }

            if (_context != null && _context.Hiding != null && _context.Hiding.IsHiding)
            {
                CurrentTarget = null;
                SetPrompt(InputDevicePrompt.FormatInteract("Exit Hiding Spot"), true);
                return;
            }

            ScanInteractable();
            UpdateHoldInteraction();
        }

        private void UpdateHoldInteraction()
        {
            if (_context == null || _context.Input == null) return;

            IHoldInteractable holdTarget = CurrentTarget as IHoldInteractable;
            if (holdTarget != null && holdTarget.CanInteract(_context) && _context.Input.InteractHeld)
            {
                if (_activeHoldTarget != holdTarget)
                {
                    _activeHoldTarget?.OnHoldCancelled();
                    _activeHoldTarget = holdTarget;
                    _holdElapsed = 0f;
                }

                _holdElapsed += Time.deltaTime;
                float norm = Mathf.Clamp01(_holdElapsed / Mathf.Max(0.2f, holdTarget.HoldDuration));
                holdTarget.OnHoldTick(_context, norm);
                _subtitleUI?.UpdateHoldProgress(true, norm, holdTarget.HoldActionLabel);

                if (norm >= 1f)
                {
                    _activeHoldTarget = null;
                    _holdElapsed = 0f;
                    _subtitleUI?.UpdateHoldProgress(false, 0f);
                    holdTarget.Interact(_context);
                    CurrentPrompt = null;
                }
            }
            else if (_activeHoldTarget != null)
            {
                _activeHoldTarget.OnHoldCancelled();
                _activeHoldTarget = null;
                _holdElapsed = 0f;
                _subtitleUI?.UpdateHoldProgress(false, 0f);
            }
        }

        private void ScanInteractable()
        {
            if (_context == null || _context.PlayerCamera == null) return;

            Ray ray = new Ray(_context.PlayerCamera.transform.position, _context.PlayerCamera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayerMask, QueryTriggerInteraction.Collide))
            {
                IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
                if (interactable != null && interactable.CanInteract(_context))
                {
                    CurrentTarget = interactable;
                    SetPrompt(interactable.GetInteractPrompt(_context), true);
                    return;
                }
            }

            CurrentTarget = null;
            SetPrompt(string.Empty, false);
        }

        private void SetPrompt(string prompt, bool hasTarget)
        {
            if (CurrentPrompt == prompt) return;
            CurrentPrompt = prompt;
            OnPromptUpdated?.Invoke(prompt, hasTarget);
        }

        private void HandleInputSchemeChanged(ActiveInputScheme _)
        {
            // Force refresh prompt text next frame
            CurrentPrompt = null;
        }

        private void HandleInteract()
        {
            if (GameManager.Instance == null) return;

            if (GameManager.Instance.CurrentState == GameState.ReadingNote)
            {
                GameManager.Instance.CloseNote();
                return;
            }

            if (GameManager.Instance.CurrentState != GameState.Playing) return;

            if (_context.Hiding != null && _context.Hiding.IsHiding)
            {
                _context.Hiding.ExitHidingSpot();
                return;
            }

            if (CurrentTarget != null && CurrentTarget.CanInteract(_context))
            {
                if (CurrentTarget is IHoldInteractable) return; // Handled via hold progress
                CurrentTarget.Interact(_context);
                CurrentPrompt = null; // Force prompt refresh
            }
        }

        private void HandleFlashlight()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;
            if (_context.Hiding != null && _context.Hiding.IsHiding) return;
            _context.Flashlight?.Toggle();
        }

        private void HandleUseItem()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;
            _context.Inventory?.UseSelectedItem(_context);
        }

        private void HandlePause()
        {
            GameManager.Instance?.TogglePause();
        }

        private void HandleCancel()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.ReadingNote)
            {
                GameManager.Instance.CloseNote();
            }
        }

        private void HandleSlotSelected(int slotIndex)
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;
            _context.Inventory?.SelectSlot(slotIndex);
        }

        private void HandleHotbarStep(int delta)
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;
            _context.Inventory?.StepSelection(delta);
        }
    }
}
