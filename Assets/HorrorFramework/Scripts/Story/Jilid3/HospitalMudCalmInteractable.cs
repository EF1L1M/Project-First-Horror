using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;

namespace HorrorFramework.Story.Jilid3
{
    /// <summary>
    /// Babak 2 Hospital Ward: Panicking Ampas floods the room with black mud out of fear of being forgotten.
    /// Instead of burning Ampas with light, Nara wades through heavy mud and embraces Ampas to calm it.
    /// </summary>
    public class HospitalMudCalmInteractable : MonoBehaviour, IHoldInteractable
    {
        [SerializeField] private Transform risingMudPlane;
        [SerializeField] private float mudZoneRadius = 9.5f;
        [SerializeField] private float holdDuration = 3.0f;

        public float HoldDuration => holdDuration;
        public string HoldActionLabel => "MEMELUK & MENENANGKAN AMPAS...";

        private bool _calmed;
        private PlayerContext _player;
        private float _sobCooldown;

        public void Configure(Transform mudPlane, float radius = 9.5f)
        {
            risingMudPlane = mudPlane;
            mudZoneRadius = radius;
        }

        private void Start()
        {
            _player = FindFirstObjectByType<PlayerContext>();
        }

        private void Update()
        {
            if (Jilid3StateManager.Instance == null || _player == null) return;

            bool inHospitalAct = Jilid3StateManager.Instance.CurrentAct == Jilid3Act.Act2_HospitalWard;
            if (!inHospitalAct || _calmed)
            {
                if (Jilid3StateManager.Instance.IsInRisingMud && _calmed)
                    Jilid3StateManager.Instance.IsInRisingMud = false;

                if (_calmed && risingMudPlane != null)
                {
                    Vector3 p = risingMudPlane.localPosition;
                    p.y = Mathf.Lerp(p.y, -0.35f, Time.deltaTime * 2f);
                    risingMudPlane.localPosition = p;
                }
                return;
            }

            float dist = Vector3.Distance(transform.position, _player.transform.position);
            Jilid3StateManager.Instance.IsInRisingMud = dist <= mudZoneRadius;

            if (risingMudPlane != null)
            {
                Vector3 p = risingMudPlane.localPosition;
                p.y = Mathf.Lerp(p.y, 0.35f, Time.deltaTime * 0.6f);
                risingMudPlane.localPosition = p;
            }
        }

        public bool CanInteract(PlayerContext context)
        {
            return !_calmed && Jilid3StateManager.Instance != null
                   && Jilid3StateManager.Instance.CurrentAct == Jilid3Act.Act2_HospitalWard;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            return $"Tahan {InputDevicePrompt.InteractKey} — Peluk Ampas & Yakinkan Bahwa Kau Tidak Akan Membuangnya Lagi";
        }

        public void OnHoldTick(PlayerContext context, float normalizedProgress)
        {
            _sobCooldown -= Time.deltaTime;
            if (_sobCooldown <= 0f)
            {
                _sobCooldown = 0.9f;
                HorrorAudioManager.Instance?.PlayChildSob(transform.position, Mathf.Lerp(0.55f, 0.82f, normalizedProgress));
            }
        }

        public void OnHoldCancelled() { }

        public void Interact(PlayerContext context)
        {
            if (_calmed) return;
            _calmed = true;
            Jilid3StateManager.Instance?.CompleteHospitalAmpasCalm();
        }
    }
}
