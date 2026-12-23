using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Player;

namespace HorrorFramework.Story.Jilid2
{
    /// <summary>
    /// Babak 3 White Cathedral enemy — Para Pengawas (Faceless Suited Mannequins).
    /// Moves with unsettling jerky stutter-steps and detects Nara's EMOTION SIGNATURE
    /// (Trembling Hand, Weeping Eyes, Tear Vision) unless Nara suppresses symptoms by Holding Breath!
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class OverseerMannequinAI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerContext player;
        [SerializeField] private List<Transform> patrolPoints = new List<Transform>();

        [Header("Emotion Detection & Jerky Locomotion (Beta.2 Tuned)")]
        [SerializeField] private float maxEmotionDetectRadius = 10.5f;
        [SerializeField] private float minHoldBreathDetectRadius = 2.0f;
        [SerializeField] private float patrolSpeed = 2.4f;
        [SerializeField] private float pursueSpeed = 4.65f;
        [SerializeField] private float attackRange = 1.65f;

        public bool IsAlerted { get; private set; }

        private NavMeshAgent _agent;
        private int _patrolIndex;
        private float _stutterCycle;
        private float _alertMemoryTimer;
        private float _alarmCooldown;
        private float _attackCooldown;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            if (player == null) player = FindFirstObjectByType<PlayerContext>();
        }

        public void Configure(PlayerContext playerRef, List<Transform> waypoints)
        {
            player = playerRef;
            patrolPoints = waypoints ?? new List<Transform>();
        }

        private void Start()
        {
            PickNextPatrol();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                if (_agent.isOnNavMesh) _agent.isStopped = true;
                return;
            }
            if (!_agent.isOnNavMesh) return;
            if (Jilid2StateManager.Instance != null && Jilid2StateManager.Instance.CurrentAct < Jilid2Act.Act3_WhiteCathedral)
            {
                _agent.isStopped = true;
                return;
            }

            if (_alarmCooldown > 0f) _alarmCooldown -= Time.deltaTime;
            if (_attackCooldown > 0f) _attackCooldown -= Time.deltaTime;

            // Unsettling jerky mannequin stutter-step movement!
            _stutterCycle = (_stutterCycle + Time.deltaTime) % 0.65f;
            bool freezeTick = _stutterCycle > 0.48f;
            _agent.isStopped = freezeTick;

            EvaluateEmotionSignature();
            UpdateBehavior();
        }

        private void EvaluateEmotionSignature()
        {
            if (player == null || player.Vitals == null || player.Vitals.IsDead) return;
            if (player.Hiding != null && player.Hiding.IsHiding) return;

            float emotionSig = Jilid2StateManager.Instance != null ? Jilid2StateManager.Instance.EmotionSignature : 0.5f;
            float effectiveRadius = Mathf.Lerp(minHoldBreathDetectRadius, maxEmotionDetectRadius, emotionSig);
            float dist = Vector3.Distance(transform.position, player.transform.position);

            if (dist <= effectiveRadius)
            {
                Vector3 origin = transform.position + Vector3.up * 1.6f;
                if (!Physics.Linecast(origin, player.EyePosition, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore)
                    || hit.collider.CompareTag("Player")
                    || hit.collider.transform.IsChildOf(player.transform))
                {
                    if (!IsAlerted && _alarmCooldown <= 0f)
                    {
                        _alarmCooldown = 4.0f;
                        HorrorAudioManager.Instance?.PlayOverseerAlarm(transform.position);
                        Jilid2StateManager.Instance?.ShowSubtitle("Pengawas", "[GEJALA EMOSI TERDETEKSI — PROTOKOL STERILISASI]", 3.0f);
                    }
                    IsAlerted = true;
                    _alertMemoryTimer = 2.8f;
                }
            }
        }

        private void UpdateBehavior()
        {
            if (IsAlerted && player != null)
            {
                _agent.speed = pursueSpeed;
                _agent.SetDestination(player.transform.position);
                _alertMemoryTimer -= Time.deltaTime;

                float dist = Vector3.Distance(transform.position, player.transform.position);
                if (dist <= attackRange && _attackCooldown <= 0f)
                {
                    _attackCooldown = 2.2f;
                    player.Vitals?.TakeDamage(1, transform.position, transform.position + Vector3.up * 1.7f);
                }

                if (_alertMemoryTimer <= 0f)
                {
                    IsAlerted = false;
                    PickNextPatrol();
                }
                return;
            }

            _agent.speed = patrolSpeed;
            if (!_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance + 0.5f)
            {
                PickNextPatrol();
            }
        }

        private void PickNextPatrol()
        {
            if (patrolPoints == null || patrolPoints.Count == 0 || !_agent.isOnNavMesh) return;
            _patrolIndex = (_patrolIndex + 1) % patrolPoints.Count;
            if (patrolPoints[_patrolIndex] != null)
            {
                _agent.SetDestination(patrolPoints[_patrolIndex].position);
            }
        }
    }
}
