using UnityEngine;
using HorrorFramework.Atmosphere;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Input;
using HorrorFramework.Story;
using HorrorFramework.Story.Jilid2;
using HorrorFramework.Story.Jilid3;

namespace HorrorFramework.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraPivot;

        [Header("Movement Speeds")]
        [SerializeField] private float walkSpeed = 3.6f;
        [SerializeField] private float sprintSpeed = 6.2f;
        [SerializeField] private float crouchSpeed = 1.9f;
        [SerializeField] private float criticalInjurySpeedMultiplier = 0.82f;
        [SerializeField] private float gravity = -19.6f;

        [Header("Crouch Dimensions")]
        [SerializeField] private float standingHeight = 1.8f;
        [SerializeField] private float crouchHeight = 1.05f;
        [SerializeField] private float standingCameraY = 1.55f;
        [SerializeField] private float crouchCameraY = 0.85f;
        [SerializeField] private float crouchTransitionSpeed = 10f;

        [Header("Camera & Headbob")]
        [SerializeField] private float maxPitchAngle = 82f;
        [SerializeField] private float baseMouseSensitivity = 0.14f;
        [SerializeField] private float baseGamepadSensitivity = 145f;
        [SerializeField] private float headbobWalkFreq = 8.5f;
        [SerializeField] private float headbobSprintFreq = 13.5f;
        [SerializeField] private float headbobCrouchFreq = 5.5f;
        [SerializeField] private float headbobAmplitude = 0.045f;

        [Header("Stealth Footstep Noise")]
        [SerializeField] private float walkNoiseRadius = 5.5f;
        [SerializeField] private float sprintNoiseRadius = 15.5f;
        [SerializeField] private float crouchNoiseRadius = 1.8f;

        public bool IsCrouching { get; private set; }
        public bool IsSprinting { get; private set; }
        public bool IsMoving { get; private set; }
        public float CurrentVisibilityMultiplier => IsCrouching ? 0.62f : 1.0f;

        private CharacterController _cc;
        private PlayerContext _context;
        private float _pitch;
        private float _verticalVelocity;
        private float _headbobTimer;
        private float _stepTimer;
        private Vector3 _knockbackVelocity;
        private bool _movementLocked;
        private bool _snappingLook;
        private Vector3 _snapLookTarget;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _context = GetComponent<PlayerContext>();
            if (cameraPivot == null && _context != null && _context.PlayerCamera != null)
            {
                cameraPivot = _context.PlayerCamera.transform;
            }
        }

        public void Configure(Transform camPivot)
        {
            cameraPivot = camPivot;
        }

        private void Update()
        {
            if (_snappingLook)
            {
                UpdateJumpscareLook();
                return;
            }

            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;

            if (_movementLocked)
                return;

            HandleLook();
            HandleCrouch();
            HandleMovement();
            HandleHeadbobAndFootsteps();
        }

        private void HandleLook()
        {
            if (_context == null || _context.Input == null || cameraPivot == null) return;

            Vector2 look = _context.Input.LookInput;
            float sens = _context.Input.IsLookFromGamepad
                ? baseGamepadSensitivity * SettingsManager.GamepadSensitivity * Time.deltaTime
                : baseMouseSensitivity * SettingsManager.MouseSensitivity;

            float ySign = SettingsManager.InvertY ? 1f : -1f;

            transform.Rotate(Vector3.up, look.x * sens);
            _pitch = Mathf.Clamp(_pitch + look.y * sens * ySign, -maxPitchAngle, maxPitchAngle);

            Vector3 shakeEuler = HorrorAtmosphereController.Instance != null
                ? HorrorAtmosphereController.Instance.CurrentCameraShakeEuler
                : Vector3.zero;

            // Jilid II Anti-Upgrade: Trembling Hand adds subtle micro-tremor (amplified near False Walls!)
            if (Jilid2StateManager.Instance != null && Jilid2StateManager.Instance.HandTremorIntensity > 0.01f)
            {
                float t = Time.time * 18f;
                float amp = Jilid2StateManager.Instance.HandTremorIntensity * 1.15f;
                shakeEuler += new Vector3(Mathf.Sin(t) * amp, Mathf.Cos(t * 1.3f) * amp, Mathf.Sin(t * 0.7f) * amp * 0.6f);
            }

            cameraPivot.localRotation = Quaternion.Euler(_pitch + shakeEuler.x, shakeEuler.y, shakeEuler.z);
        }

        private void HandleCrouch()
        {
            if (_context == null || _context.Input == null) return;

            bool wantsCrouch = _context.Input.CrouchToggled;
            if (!wantsCrouch && IsCrouching && !CanStandUp())
            {
                wantsCrouch = true;
            }

            IsCrouching = wantsCrouch;
            float targetHeight = IsCrouching ? crouchHeight : standingHeight;
            _cc.height = Mathf.Lerp(_cc.height, targetHeight, Time.deltaTime * crouchTransitionSpeed);
            _cc.center = new Vector3(0f, _cc.height * 0.5f, 0f);
        }

        private bool CanStandUp()
        {
            float checkDist = standingHeight - crouchHeight + 0.1f;
            Vector3 origin = transform.position + Vector3.up * crouchHeight;
            return !Physics.SphereCast(origin, _cc.radius * 0.85f, Vector3.up, out _, checkDist, ~0, QueryTriggerInteraction.Ignore);
        }

        private void HandleMovement()
        {
            Vector2 moveInput = _context != null && _context.Input != null ? _context.Input.MoveInput : Vector2.zero;
            Vector3 inputDir = (transform.right * moveInput.x + transform.forward * moveInput.y);
            if (inputDir.sqrMagnitude > 1f) inputDir.Normalize();

            IsMoving = inputDir.sqrMagnitude > 0.01f;

            bool wantsSprint = _context != null && _context.Input != null
                               && _context.Input.SprintHeld
                               && moveInput.y > 0.1f
                               && !IsCrouching
                               && (_context.Vitals == null || _context.Vitals.CanSprint());

            IsSprinting = wantsSprint && IsMoving;
            if (IsSprinting && _context.Vitals != null)
            {
                _context.Vitals.ConsumeSprintStamina(Time.deltaTime);
            }

            float speed = IsCrouching ? crouchSpeed : (IsSprinting ? sprintSpeed : walkSpeed);
            if (_context != null && _context.Vitals != null && _context.Vitals.IsCriticallyInjured)
            {
                speed *= criticalInjurySpeedMultiplier;
            }
            if (PorcelainStateManager.Instance != null)
            {
                speed *= PorcelainStateManager.Instance.MovementSpeedMultiplier;
                if (PorcelainStateManager.Instance.IsPorcelainParalyzed)
                {
                    IsSprinting = false;
                }
            }
            if (Jilid2StateManager.Instance != null)
            {
                speed *= Jilid2StateManager.Instance.AntiUpgradeSpeedMultiplier;
            }
            if (Jilid3StateManager.Instance != null)
            {
                speed *= Jilid3StateManager.Instance.MudSpeedMultiplier;
            }

            if (_cc.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            _verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = inputDir * speed + _knockbackVelocity + Vector3.up * _verticalVelocity;
            _cc.Move(velocity * Time.deltaTime);

            _knockbackVelocity = Vector3.Lerp(_knockbackVelocity, Vector3.zero, Time.deltaTime * 8f);
        }

        private void HandleHeadbobAndFootsteps()
        {
            if (cameraPivot == null) return;

            float baseCamY = IsCrouching ? crouchCameraY : standingCameraY;
            Vector3 targetLocalPos = new Vector3(0f, baseCamY, 0f);

            if (IsMoving && _cc.isGrounded)
            {
                float motionMul = SettingsManager.MotionScale;
                float freq = IsSprinting ? headbobSprintFreq : (IsCrouching ? headbobCrouchFreq : headbobWalkFreq);
                float amp = (IsSprinting ? headbobAmplitude * 1.45f : (IsCrouching ? headbobAmplitude * 0.55f : headbobAmplitude)) * motionMul;
                _headbobTimer += Time.deltaTime * freq;
                targetLocalPos.y += Mathf.Sin(_headbobTimer) * amp;
                targetLocalPos.x += Mathf.Cos(_headbobTimer * 0.5f) * amp * 0.5f;

                float stepInterval = IsSprinting ? 0.34f : (IsCrouching ? 0.72f : 0.52f);
                _stepTimer -= Time.deltaTime;
                if (_stepTimer <= 0f)
                {
                    _stepTimer = stepInterval;
                    EmitFootstep();
                }
            }
            else
            {
                _headbobTimer = 0f;
                _stepTimer = 0.1f;
            }

            cameraPivot.localPosition = Vector3.Lerp(cameraPivot.localPosition, targetLocalPos, Time.deltaTime * 12f);
        }

        private void EmitFootstep()
        {
            FootstepSurface surface = DetectGroundSurface();
            float vol = IsSprinting ? 0.85f : (IsCrouching ? 0.2f : 0.48f);
            HorrorAudioManager.Instance?.PlayFootstep(IsSprinting, vol, surface);

            float radius = IsSprinting ? sprintNoiseRadius : (IsCrouching ? crouchNoiseRadius : walkNoiseRadius);
            if (surface == FootstepSurface.Water || surface == FootstepSurface.Metal) radius *= 1.25f;
            float loudness = IsSprinting ? 1.0f : (IsCrouching ? 0.15f : 0.45f);
            NoiseType noiseType = IsSprinting ? NoiseType.Sprint : NoiseType.Footstep;
            NoiseSystem.EmitNoise(transform.position, radius, loudness, noiseType);
        }

        private FootstepSurface DetectGroundSurface()
        {
            if (Physics.Raycast(transform.position + Vector3.up * 0.2f, Vector3.down, out RaycastHit hit, 1.35f, ~0, QueryTriggerInteraction.Collide))
            {
                var tag = hit.collider.GetComponentInParent<SurfaceMaterialTag>();
                if (tag != null) return tag.SurfaceType;

                string n = hit.collider.name.ToLowerInvariant();
                if (n.Contains("water") || n.Contains("pool")) return FootstepSurface.Water;
                if (n.Contains("mud") || n.Contains("pit")) return FootstepSurface.Mud;
                if (n.Contains("wood") || n.Contains("dorm") || n.Contains("f1_floor") || n.Contains("ramp")) return FootstepSurface.Wood;
                if (n.Contains("marble") || n.Contains("cat_") || n.Contains("f3_") || n.Contains("arena_floor_white")) return FootstepSurface.Marble;
                if (n.Contains("metal") || n.Contains("chute")) return FootstepSurface.Metal;
            }
            return FootstepSurface.Concrete;
        }

        public void ApplyKnockback(Vector3 impulse)
        {
            _knockbackVelocity = impulse;
        }

        public void SetMovementLocked(bool locked)
        {
            _movementLocked = locked;
            if (_cc != null) _cc.enabled = !locked;
            if (locked)
            {
                IsSprinting = false;
                IsMoving = false;
            }
        }

        public void TeleportTo(Vector3 worldPosition, float yawDegrees)
        {
            bool wasEnabled = _cc != null && _cc.enabled;
            if (_cc != null) _cc.enabled = false;

            transform.position = worldPosition;
            transform.rotation = Quaternion.Euler(0f, yawDegrees, 0f);
            _verticalVelocity = 0f;
            _knockbackVelocity = Vector3.zero;
            _pitch = 0f;

            if (_cc != null) _cc.enabled = wasEnabled;
        }

        public void SnapLookAt(Vector3 targetWorldPoint)
        {
            _snappingLook = true;
            _snapLookTarget = targetWorldPoint;
            SetMovementLocked(true);
        }

        private void UpdateJumpscareLook()
        {
            if (cameraPivot == null) return;
            Vector3 dir = (_snapLookTarget - cameraPivot.position).normalized;
            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion desired = Quaternion.LookRotation(dir);
                Vector3 shake = new Vector3(
                    Random.Range(-6f, 6f),
                    Random.Range(-6f, 6f),
                    Random.Range(-4f, 4f));
                cameraPivot.rotation = Quaternion.Slerp(
                    cameraPivot.rotation,
                    desired * Quaternion.Euler(shake),
                    Time.unscaledDeltaTime * 18f);
            }
        }
    }
}
