using UnityEngine;
using HorrorFramework.Core;
using HorrorFramework.Player;

namespace HorrorFramework.Interaction
{
    /// <summary>
    /// Locker or under-bed hiding spot. Provides safe peek view unless the Stalker saw the player enter.
    /// </summary>
    public class HidingSpot : MonoBehaviour, IInteractable
    {
        [Header("Display")]
        [SerializeField] private string spotLabel = "Locker";

        [Header("Anchors")]
        [SerializeField] private Transform hidePoint;
        [SerializeField] private Transform peekCameraPoint;
        [SerializeField] private Transform exitPoint;
        [SerializeField] private Transform enemySearchPoint;

        [Header("Peek Limits")]
        [SerializeField] private float maxPeekYaw = 34f;
        [SerializeField] private float maxPeekPitch = 18f;

        [Header("Optional Door Swing")]
        [SerializeField] private Transform doorVisual;
        [SerializeField] private float doorOpenAngle = 78f;

        public bool IsOccupied { get; private set; }
        public Transform HidePoint => hidePoint != null ? hidePoint : transform;
        public Transform PeekCameraPoint => peekCameraPoint != null ? peekCameraPoint : HidePoint;
        public Transform ExitPoint => exitPoint;
        public Transform EnemySearchPoint => enemySearchPoint != null ? enemySearchPoint : exitPoint;
        public float MaxPeekYaw => maxPeekYaw;
        public float MaxPeekPitch => maxPeekPitch;

        private Quaternion _doorClosedRot;
        private Quaternion _doorOpenRot;
        private float _doorSwingTimer;

        private void Awake()
        {
            if (doorVisual != null)
            {
                _doorClosedRot = doorVisual.localRotation;
                _doorOpenRot = _doorClosedRot * Quaternion.Euler(0f, doorOpenAngle, 0f);
            }
        }

        private void Update()
        {
            if (doorVisual == null) return;
            if (_doorSwingTimer > 0f)
            {
                _doorSwingTimer -= Time.deltaTime;
                doorVisual.localRotation = Quaternion.Slerp(doorVisual.localRotation, _doorOpenRot, Time.deltaTime * 9f);
            }
            else
            {
                doorVisual.localRotation = Quaternion.Slerp(doorVisual.localRotation, _doorClosedRot, Time.deltaTime * 7f);
            }
        }

        public void Configure(string label, Transform hide, Transform peek, Transform exit, Transform enemySearch, Transform door = null)
        {
            spotLabel = label;
            hidePoint = hide;
            peekCameraPoint = peek;
            exitPoint = exit;
            enemySearchPoint = enemySearch;
            doorVisual = door;
        }

        public void SetOccupied(bool occupied)
        {
            IsOccupied = occupied;
            _doorSwingTimer = 0.55f;
        }

        public void ForceDoorOpenVisual()
        {
            _doorSwingTimer = 1.6f;
        }

        public bool CanInteract(PlayerContext context)
        {
            return context != null && context.Hiding != null && !context.Hiding.IsHiding && !IsOccupied;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            return InputDevicePrompt.FormatInteract($"Hide in {spotLabel}");
        }

        public void Interact(PlayerContext context)
        {
            if (context == null || context.Hiding == null) return;
            context.Hiding.EnterHidingSpot(this);
        }
    }
}
