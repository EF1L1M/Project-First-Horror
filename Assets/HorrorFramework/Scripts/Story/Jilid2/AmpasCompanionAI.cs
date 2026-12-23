using UnityEngine;
using UnityEngine.AI;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Player;

namespace HorrorFramework.Story.Jilid2
{
    /// <summary>
    /// Total role reversal from Jilid I: Ampas is now Nara's silent, devoted protector in the Underfloor Labyrinth.
    /// Follows Nara closely, shields her from Living Glass Shards, and sacrifices himself holding open
    /// the blinding hydraulic light-gate to the White Cathedral.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class AmpasCompanionAI : MonoBehaviour
    {
        [SerializeField] private PlayerContext player;
        [SerializeField] private float followDistance = 3.2f;
        [SerializeField] private float shieldRadius = 4.2f;
        [SerializeField] private float followSpeed = 3.6f;

        public bool IsHoldingSacrificeGate { get; private set; }

        private NavMeshAgent _agent;
        private Transform _sacrificeAnchor;
        private float _sobCooldown;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            if (player == null) player = FindFirstObjectByType<PlayerContext>();
        }

        public void Configure(PlayerContext playerRef)
        {
            player = playerRef;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                if (_agent.isOnNavMesh) _agent.isStopped = true;
                return;
            }
            if (!_agent.isOnNavMesh) return;
            _agent.isStopped = false;

            if (_sobCooldown > 0f) _sobCooldown -= Time.deltaTime;

            if (IsHoldingSacrificeGate && _sacrificeAnchor != null)
            {
                _agent.speed = followSpeed * 1.15f;
                _agent.SetDestination(_sacrificeAnchor.position);
                return;
            }

            if (player == null) return;
            // Stop following once player ascends into White Cathedral
            if (Jilid2StateManager.Instance != null && Jilid2StateManager.Instance.CurrentAct >= Jilid2Act.Act3_WhiteCathedral)
                return;

            float dist = Vector3.Distance(transform.position, player.transform.position);
            if (dist > followDistance)
            {
                _agent.speed = dist > 7f ? followSpeed * 1.35f : followSpeed;
                if (NavMesh.SamplePosition(player.transform.position, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                {
                    _agent.SetDestination(hit.position);
                }
            }
            else
            {
                _agent.ResetPath();
            }
        }

        public bool IsShieldingPosition(Vector3 worldPos)
        {
            return !IsHoldingSacrificeGate && Vector3.Distance(transform.position, worldPos) <= shieldRadius;
        }

        public void AbsorbShardHit()
        {
            if (_sobCooldown > 0f) return;
            _sobCooldown = 2.0f;
            HorrorAudioManager.Instance?.PlayChildSob(transform.position, 0.56f);
            Jilid2StateManager.Instance?.ShowSubtitle("Ampas", "(Ampas menahan pecahan kaca tajam itu dengan tubuhnya sendiri agar tidak melukaimu.)", 3.2f);
        }

        public void BeginSacrificeHold(Transform leverSpot)
        {
            IsHoldingSacrificeGate = true;
            _sacrificeAnchor = leverSpot;
            HorrorAudioManager.Instance?.PlayChildSob(transform.position, 0.52f);
        }
    }
}
