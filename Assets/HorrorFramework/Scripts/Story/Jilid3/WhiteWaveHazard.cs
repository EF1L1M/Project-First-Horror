using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Player;

namespace HorrorFramework.Story.Jilid3
{
    /// <summary>
    /// Periodic "Gelombang Putih" sweeping across Babak 1's Faceless Campus.
    /// Temporarily drives Meta-UI White Erasure, stripping colors, audio, and HUD text when passing over Nara!
    /// </summary>
    public class WhiteWaveHazard : MonoBehaviour
    {
        [SerializeField] private float startZ = 34f;
        [SerializeField] private float endZ = 4f;
        [SerializeField] private float sweepSpeed = 4.2f;
        [SerializeField] private float cooldownBetweenWaves = 7.5f;

        private PlayerContext _player;
        private float _cooldownTimer;
        private bool _sweeping;

        public void Configure(float zStart, float zEnd, float speed)
        {
            startZ = zStart;
            endZ = zEnd;
            sweepSpeed = speed;
        }

        private void Start()
        {
            _player = FindFirstObjectByType<PlayerContext>();
            _cooldownTimer = 3.5f;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;
            if (Jilid3StateManager.Instance == null || Jilid3StateManager.Instance.CurrentAct != Jilid3Act.Act1_FacelessCampus)
                return;

            if (!_sweeping)
            {
                _cooldownTimer -= Time.deltaTime;
                if (_cooldownTimer <= 0f)
                {
                    _sweeping = true;
                    Vector3 p = transform.position;
                    p.z = startZ;
                    transform.position = p;
                    HorrorAudioManager.Instance?.PlayWhiteFireRoar();
                }
                return;
            }

            Vector3 pos = transform.position;
            pos.z = Mathf.MoveTowards(pos.z, endZ, sweepSpeed * Time.deltaTime);
            transform.position = pos;

            if (_player != null)
            {
                float zDist = Mathf.Abs(_player.transform.position.z - pos.z);
                if (zDist < 3.5f)
                {
                    float intensity = 1f - (zDist / 3.5f);
                    Jilid3StateManager.Instance.PushWhiteErasure(Mathf.Lerp(0.45f, 0.85f, intensity));
                }
            }

            if (Mathf.Abs(pos.z - endZ) < 0.1f)
            {
                _sweeping = false;
                _cooldownTimer = cooldownBetweenWaves;
            }
        }
    }
}
