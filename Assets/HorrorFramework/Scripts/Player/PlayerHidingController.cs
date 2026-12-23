using System;
using UnityEngine;
using HorrorFramework.AI;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;

namespace HorrorFramework.Player
{
    /// <summary>
    /// Controls entering/exiting hiding spots (lockers, under-bed) with smooth camera peek
    /// and notifies Stalker AI if the player was witnessed entering.
    /// </summary>
    public class PlayerHidingController : MonoBehaviour
    {
        [SerializeField] private float transitionSpeed = 7.5f;

        public bool IsHiding { get; private set; }
        public HidingSpot CurrentSpot { get; private set; }
        public bool WasSeenEnteringCurrentSpot { get; private set; }

        public event Action<bool> OnHidingStateChanged;

        private PlayerContext _context;
        private Vector3 _savedCameraLocalPos;
        private float _peekYaw;
        private float _peekPitch;
        private bool _flashlightWasOnBeforeHide;

        private void Awake()
        {
            _context = GetComponent<PlayerContext>();
            if (_context != null && _context.PlayerCamera != null)
            {
                _savedCameraLocalPos = _context.PlayerCamera.transform.localPosition;
            }
        }

        public void EnterHidingSpot(HidingSpot spot)
        {
            if (IsHiding || spot == null || spot.IsOccupied) return;

            CurrentSpot = spot;
            CurrentSpot.SetOccupied(true);
            IsHiding = true;
            _peekYaw = 0f;
            _peekPitch = 0f;

            // Check whether the Stalker witnessed the player entering this hiding spot
            StalkerAI stalker = FindFirstObjectByType<StalkerAI>();
            WasSeenEnteringCurrentSpot = stalker != null && stalker.HasDirectSightOfPlayer();
            if (WasSeenEnteringCurrentSpot)
            {
                stalker.NotifyPlayerEnteredHidingSpot(spot);
            }

            if (_context.PlayerCamera != null)
            {
                _savedCameraLocalPos = _context.PlayerCamera.transform.localPosition;
            }

            if (_context.Flashlight != null)
            {
                _flashlightWasOnBeforeHide = _context.Flashlight.IsOn;
                _context.Flashlight.SetEnabledSilent(false);
            }

            if (_context.Controller != null)
            {
                _context.Controller.SetMovementLocked(true);
            }

            HorrorAudioManager.Instance?.PlayLockerCreak(spot.transform.position);
            NoiseSystem.EmitNoise(spot.transform.position, 6.5f, 0.55f, NoiseType.Locker);
            OnHidingStateChanged?.Invoke(true);
        }

        public void ExitHidingSpot()
        {
            if (!IsHiding || CurrentSpot == null) return;

            HidingSpot exitingSpot = CurrentSpot;
            exitingSpot.SetOccupied(false);
            CurrentSpot = null;
            IsHiding = false;
            WasSeenEnteringCurrentSpot = false;

            if (_context.Controller != null)
            {
                Vector3 exitPos = exitingSpot.ExitPoint != null
                    ? exitingSpot.ExitPoint.position
                    : exitingSpot.transform.position + exitingSpot.transform.forward * 1.15f;
                float exitYaw = exitingSpot.ExitPoint != null
                    ? exitingSpot.ExitPoint.eulerAngles.y
                    : exitingSpot.transform.eulerAngles.y;

                _context.Controller.TeleportTo(exitPos, exitYaw);
                _context.Controller.SetMovementLocked(false);
            }

            if (_context.PlayerCamera != null)
            {
                _context.PlayerCamera.transform.localPosition = _savedCameraLocalPos;
                _context.PlayerCamera.transform.localRotation = Quaternion.identity;
            }

            if (_context.Flashlight != null && _flashlightWasOnBeforeHide)
            {
                _context.Flashlight.SetEnabledSilent(true);
            }

            HorrorAudioManager.Instance?.PlayLockerCreak(exitingSpot.transform.position);
            NoiseSystem.EmitNoise(exitingSpot.transform.position, 6.0f, 0.5f, NoiseType.Locker);
            OnHidingStateChanged?.Invoke(false);
        }

        public void ForcePullOutByStalker(Vector3 stalkerPos)
        {
            if (!IsHiding) return;
            ExitHidingSpot();
            GameManager.Instance?.ShowToast("It saw you hide!");
        }

        public void ForceExitImmediate()
        {
            if (!IsHiding) return;
            if (CurrentSpot != null) CurrentSpot.SetOccupied(false);
            CurrentSpot = null;
            IsHiding = false;
            WasSeenEnteringCurrentSpot = false;
            if (_context.Controller != null) _context.Controller.SetMovementLocked(false);
            OnHidingStateChanged?.Invoke(false);
        }

        private void LateUpdate()
        {
            if (!IsHiding || CurrentSpot == null) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;

            // Smoothly hold player transform inside hide point
            Transform hideAnchor = CurrentSpot.HidePoint != null ? CurrentSpot.HidePoint : CurrentSpot.transform;
            transform.position = Vector3.Lerp(transform.position, hideAnchor.position, Time.deltaTime * transitionSpeed);

            if (_context.Input != null && _context.PlayerCamera != null)
            {
                Vector2 look = _context.Input.LookInput;
                float sens = _context.Input.IsLookFromGamepad
                    ? SettingsManager.GamepadSensitivity * 110f * Time.deltaTime
                    : SettingsManager.MouseSensitivity * 0.14f;
                float ySign = SettingsManager.InvertY ? 1f : -1f;

                _peekYaw = Mathf.Clamp(_peekYaw + look.x * sens, -CurrentSpot.MaxPeekYaw, CurrentSpot.MaxPeekYaw);
                _peekPitch = Mathf.Clamp(_peekPitch + look.y * sens * ySign, -CurrentSpot.MaxPeekPitch, CurrentSpot.MaxPeekPitch);

                Quaternion targetRot = hideAnchor.rotation * Quaternion.Euler(_peekPitch, _peekYaw, 0f);
                _context.PlayerCamera.transform.rotation = Quaternion.Slerp(
                    _context.PlayerCamera.transform.rotation,
                    targetRot,
                    Time.deltaTime * 14f);

                Vector3 targetCamPos = CurrentSpot.PeekCameraPoint != null
                    ? CurrentSpot.PeekCameraPoint.position
                    : hideAnchor.position + Vector3.up * 1.35f;
                _context.PlayerCamera.transform.position = Vector3.Lerp(
                    _context.PlayerCamera.transform.position,
                    targetCamPos,
                    Time.deltaTime * transitionSpeed);
            }
        }
    }
}
