using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Player;

namespace HorrorFramework.Interaction
{
    /// <summary>
    /// Hinged door supporting open/close, optional key requirement, and acoustic noise emission.
    /// </summary>
    public class InteractableDoor : MonoBehaviour, IInteractable
    {
        [Header("Identity & Locking")]
        [SerializeField] private string saveId = "door_default";
        [SerializeField] private string requiredKeyId = "";
        [SerializeField] private bool startsLocked = false;

        [Header("Hinge Motion")]
        [SerializeField] private Transform doorPivot;
        [SerializeField] private float openAngle = 92f;
        [SerializeField] private float openSpeed = 4.5f;
        [SerializeField] private float noiseRadius = 9.5f;

        public string SaveId => saveId;
        public bool IsOpen { get; private set; }
        public bool IsLocked => _isLocked;

        private bool _isLocked;
        private Quaternion _closedRot;
        private Quaternion _openRot;

        private void Awake()
        {
            if (doorPivot == null) doorPivot = transform;
            _isLocked = startsLocked;
            _closedRot = doorPivot.localRotation;
            _openRot = _closedRot * Quaternion.Euler(0f, openAngle, 0f);
        }

        public void Configure(string id, Transform pivot, float angle = 92f, bool locked = false, string keyId = "")
        {
            saveId = id;
            doorPivot = pivot;
            openAngle = angle;
            startsLocked = locked;
            requiredKeyId = keyId;
        }

        private void Update()
        {
            if (doorPivot == null) return;
            Quaternion target = IsOpen ? _openRot : _closedRot;
            doorPivot.localRotation = Quaternion.Slerp(doorPivot.localRotation, target, Time.deltaTime * openSpeed);
        }

        public bool CanInteract(PlayerContext context) => true;

        public string GetInteractPrompt(PlayerContext context)
        {
            if (_isLocked)
            {
                if (!string.IsNullOrEmpty(requiredKeyId) && context != null && context.Inventory != null && context.Inventory.HasItemId(requiredKeyId))
                    return InputDevicePrompt.FormatInteract("Unlock Door");
                return InputDevicePrompt.FormatInteract("Locked Door");
            }

            return IsOpen
                ? InputDevicePrompt.FormatInteract("Close Door")
                : InputDevicePrompt.FormatInteract("Open Door");
        }

        public void Interact(PlayerContext context)
        {
            if (_isLocked)
            {
                if (!string.IsNullOrEmpty(requiredKeyId) && context != null && context.Inventory != null && context.Inventory.ConsumeItemId(requiredKeyId))
                {
                    _isLocked = false;
                    HorrorAudioManager.Instance?.PlayPickup();
                    GameManager.Instance?.ShowToast("Door unlocked.");
                    ToggleOpen(emitNoise: true);
                }
                else
                {
                    HorrorAudioManager.Instance?.PlayDoorLocked(transform.position);
                    GameManager.Instance?.ShowToast("This door is locked.");
                }
                return;
            }

            ToggleOpen(emitNoise: true);
        }

        public void ToggleOpen(bool emitNoise)
        {
            IsOpen = !IsOpen;
            if (emitNoise)
            {
                HorrorAudioManager.Instance?.PlayDoorCreak(transform.position);
                NoiseSystem.EmitNoise(transform.position, noiseRadius, 0.7f, NoiseType.Door);
            }
        }

        public void OpenByStalker()
        {
            if (_isLocked || IsOpen) return;
            IsOpen = true;
            HorrorAudioManager.Instance?.PlayDoorCreak(transform.position);
        }

        public void SetOpenImmediate(bool open)
        {
            IsOpen = open;
            if (open) _isLocked = false;
            if (doorPivot != null)
            {
                doorPivot.localRotation = IsOpen ? _openRot : _closedRot;
            }
        }
    }
}
