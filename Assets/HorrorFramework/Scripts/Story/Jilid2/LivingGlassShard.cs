using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Player;

namespace HorrorFramework.Story.Jilid2
{
    /// <summary>
    /// Volatile shards of discarded teenage loneliness/anger in Babak 2's Salt Tear Pool.
    /// Damages Nara if she strays from Ampas; harmlessly blocked when Nara stays inside Ampas's protective radius.
    /// </summary>
    public class LivingGlassShard : MonoBehaviour
    {
        [SerializeField] private float orbitRadius = 2.2f;
        [SerializeField] private float orbitSpeed = 1.6f;
        [SerializeField] private float strikeRadius = 2.1f;

        private Vector3 _origin;
        private float _phase;
        private float _attackCooldown;
        private PlayerContext _player;
        private AmpasCompanionAI _ampas;

        private void Start()
        {
            _origin = transform.position;
            _phase = Random.Range(0f, Mathf.PI * 2f);
            _player = FindFirstObjectByType<PlayerContext>();
            _ampas = FindFirstObjectByType<AmpasCompanionAI>();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;

            _phase += Time.deltaTime * orbitSpeed;
            transform.position = _origin + new Vector3(Mathf.Cos(_phase) * orbitRadius, Mathf.Sin(_phase * 2f) * 0.25f, Mathf.Sin(_phase) * orbitRadius);
            transform.Rotate(Vector3.up, 110f * Time.deltaTime);

            if (_attackCooldown > 0f)
            {
                _attackCooldown -= Time.deltaTime;
                return;
            }

            if (_player == null || _player.Vitals == null || _player.Vitals.IsDead) return;

            float dist = Vector3.Distance(transform.position, _player.transform.position);
            if (dist <= strikeRadius)
            {
                _attackCooldown = 2.2f;
                HorrorAudioManager.Instance?.PlayGlassShard(transform.position);

                if (_ampas != null && _ampas.IsShieldingPosition(_player.transform.position))
                {
                    _ampas.AbsorbShardHit();
                }
                else
                {
                    _player.Vitals.TakeDamage(1, transform.position, transform.position);
                    Jilid2StateManager.Instance?.ShowSubtitle("Nara", "(Pecahan kaca emosi melukaiku! Aku harus berjalan dekat di samping Ampas!)", 3.2f);
                }
            }
        }
    }
}
