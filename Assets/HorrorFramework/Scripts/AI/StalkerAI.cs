using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;

namespace HorrorFramework.AI
{
    public enum StalkerState
    {
        Patrol,
        Investigate,
        SearchArea,
        Chase,
        PullFromHiding,
        AttackRecovery,
        DirectorRetreat
    }

    /// <summary>
    /// Sight & Sound NavMesh Stalker AI with flashlight sensitivity, hiding spot detection,
    /// door opening, and 3-hit chase/recovery rhythm.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class StalkerAI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerContext player;
        [SerializeField] private Transform eyePoint;
        [SerializeField] private List<Transform> patrolPoints = new List<Transform>();

        [Header("Locomotion Speeds (Beta.2 Balanced)")]
        [SerializeField] private float patrolSpeed = 2.25f;
        [SerializeField] private float investigateSpeed = 3.25f;
        [SerializeField] private float chaseSpeed = 5.10f;
        [SerializeField] private float chaseRampStartMultiplier = 0.78f;
        [SerializeField] private float chaseRampDuration = 1.6f;
        [SerializeField] private float retreatSpeed = 3.35f;

        [Header("Sight Detection")]
        [SerializeField] private float baseSightRange = 12.5f;
        [SerializeField] private float visionHalfAngle = 56f;
        [SerializeField] private float closeSenseRadius = 2.0f;
        [SerializeField] private float suspicionFillRate = 1.35f;
        [SerializeField] private float suspicionDecayRate = 0.52f;
        [SerializeField] private LayerMask obstructionMask = ~0;

        [Header("Hearing, Combat & Anti-Softlock")]
        [SerializeField] private float hearingMultiplier = 1.0f;
        [SerializeField] private float attackRange = 1.72f;
        [SerializeField] private float attackRecoveryDuration = 2.75f;
        [SerializeField] private float searchDuration = 5.0f;
        [SerializeField] private float loseSightMemoryTime = 2.35f;
        [SerializeField] private float maxLockerCampDuration = 11.0f;

        public StalkerState CurrentState { get; private set; } = StalkerState.Patrol;
        public float SuspicionNormalized => Mathf.Clamp01(_suspicion);
        public bool IsChasing => CurrentState == StalkerState.Chase || CurrentState == StalkerState.PullFromHiding;
        public float CurrentEffectiveSpeed => _agent != null ? _agent.speed : 0f;
        public IReadOnlyList<Transform> PatrolPoints => patrolPoints;
        public Vector3 HeadLookPoint => eyePoint != null ? eyePoint.position : transform.position + Vector3.up * 1.85f;

        private NavMeshAgent _agent;
        private int _currentPatrolIndex = -1;
        private float _suspicion;
        private float _stateTimer;
        private float _loseSightTimer;
        private float _chaseElapsed;
        private float _lockerCampTimer;
        private float _doorCheckTimer;
        private float _growlCooldown;
        private Vector3 _lastKnownPlayerPos;
        private Vector3 _investigateTarget;
        private HidingSpot _targetHidingSpot;
        private bool _hasDirectSightThisFrame;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            if (player == null) player = FindFirstObjectByType<PlayerContext>();
        }

        private void OnEnable()
        {
            NoiseSystem.OnNoiseEmitted += HandleNoiseHeard;
        }

        private void OnDisable()
        {
            NoiseSystem.OnNoiseEmitted -= HandleNoiseHeard;
        }

        private void Start()
        {
            if (player == null) player = FindFirstObjectByType<PlayerContext>();
            PickNextPatrolPoint();
        }

        public void Configure(PlayerContext playerRef, Transform eye, List<Transform> waypoints)
        {
            player = playerRef;
            eyePoint = eye;
            patrolPoints = waypoints ?? new List<Transform>();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                if (_agent.isOnNavMesh) _agent.isStopped = true;
                return;
            }

            if (_agent.isOnNavMesh && _agent.isStopped && CurrentState != StalkerState.AttackRecovery)
            {
                _agent.isStopped = false;
            }

            if (_growlCooldown > 0f) _growlCooldown -= Time.deltaTime;

            UpdateDoorOpening();
            UpdateVisionSensor();
            UpdateAntiCampingGuard();
            UpdateStateMachine();
        }

        public bool HasDirectSightOfPlayer()
        {
            return _hasDirectSightThisFrame;
        }

        public void NotifyPlayerEnteredHidingSpot(HidingSpot spot)
        {
            if (spot == null) return;
            _targetHidingSpot = spot;
            CurrentState = StalkerState.PullFromHiding;
            _agent.speed = chaseSpeed * 0.92f;
            _agent.isStopped = false;
            Vector3 searchPos = spot.EnemySearchPoint != null ? spot.EnemySearchPoint.position : spot.transform.position;
            SetDestinationSafe(searchPos);
            PlayGrowlIfReady();
        }

        public void DirectToInvestigatePoint(Vector3 point)
        {
            if (CurrentState == StalkerState.Chase
                || CurrentState == StalkerState.PullFromHiding
                || CurrentState == StalkerState.AttackRecovery)
                return;

            _investigateTarget = point;
            CurrentState = StalkerState.Investigate;
            _agent.speed = patrolSpeed * 1.15f;
            SetDestinationSafe(point);
        }

        public void OrderDirectorRetreat(Vector3 farPoint)
        {
            if (CurrentState == StalkerState.Chase || CurrentState == StalkerState.PullFromHiding)
                return;

            CurrentState = StalkerState.DirectorRetreat;
            _agent.speed = retreatSpeed;
            _suspicion = 0f;
            SetDestinationSafe(farPoint);
        }

        public void WarpToPosition(Vector3 worldPos)
        {
            if (_agent == null) _agent = GetComponent<NavMeshAgent>();
            if (NavMesh.SamplePosition(worldPos, out NavMeshHit hit, 4f, NavMesh.AllAreas))
            {
                _agent.Warp(hit.position);
            }
            CurrentState = StalkerState.Patrol;
            _suspicion = 0f;
            PickNextPatrolPoint();
        }

        public void WarpToFarthestPatrolPoint(Vector3 fromPos)
        {
            Vector3 best = transform.position;
            float maxDist = -1f;
            foreach (Transform t in patrolPoints)
            {
                if (t == null) continue;
                float d = Vector3.Distance(fromPos, t.position);
                if (d > maxDist)
                {
                    maxDist = d;
                    best = t.position;
                }
            }
            WarpToPosition(best);
        }

        private void UpdateVisionSensor()
        {
            _hasDirectSightThisFrame = false;
            if (player == null || player.Vitals == null || player.Vitals.IsDead) return;
            if (player.Hiding != null && player.Hiding.IsHiding) return;

            Vector3 origin = HeadLookPoint;
            Vector3 target = player.EyePosition;
            Vector3 toPlayer = target - origin;
            float dist = toPlayer.magnitude;

            float crouchMul = player.Controller != null ? player.Controller.CurrentVisibilityMultiplier : 1f;
            float lightRangeMul = player.Flashlight != null ? player.Flashlight.SightRangeMultiplier : 1f;
            float lightSpeedMul = player.Flashlight != null ? player.Flashlight.SightSpeedMultiplier : 1f;
            float effectiveRange = baseSightRange * crouchMul * lightRangeMul;

            bool inCloseSense = dist <= closeSenseRadius;
            bool inCone = dist <= effectiveRange && Vector3.Angle(transform.forward, toPlayer.normalized) <= visionHalfAngle;

            if (inCloseSense || inCone)
            {
                if (!Physics.Linecast(origin, target, out RaycastHit hit, obstructionMask, QueryTriggerInteraction.Ignore)
                    || hit.collider.CompareTag("Player")
                    || hit.collider.transform.IsChildOf(player.transform))
                {
                    _hasDirectSightThisFrame = true;
                }
            }

            if (_hasDirectSightThisFrame)
            {
                _lastKnownPlayerPos = player.transform.position;
                _loseSightTimer = loseSightMemoryTime;

                float distFactor = Mathf.Lerp(2.4f, 0.75f, Mathf.Clamp01(dist / Mathf.Max(1f, effectiveRange)));
                _suspicion = Mathf.Min(1f, _suspicion + suspicionFillRate * distFactor * lightSpeedMul * Time.deltaTime);

                if ((_suspicion >= 1f || dist <= 4.2f)
                    && CurrentState != StalkerState.Chase
                    && CurrentState != StalkerState.AttackRecovery
                    && CurrentState != StalkerState.PullFromHiding)
                {
                    EnterChase();
                }
            }
            else
            {
                _suspicion = Mathf.Max(0f, _suspicion - suspicionDecayRate * Time.deltaTime);
            }
        }

        private void HandleNoiseHeard(NoiseEvent noise)
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;
            if (CurrentState == StalkerState.Chase
                || CurrentState == StalkerState.PullFromHiding
                || CurrentState == StalkerState.AttackRecovery)
                return;

            float dist = Vector3.Distance(transform.position, noise.Position);
            float effectiveRadius = noise.Radius * hearingMultiplier;

            // Non-generator noises are attenuated slightly by walls
            if (noise.Type != NoiseType.Generator
                && Physics.Linecast(HeadLookPoint, noise.Position + Vector3.up * 0.6f, out RaycastHit hit, obstructionMask, QueryTriggerInteraction.Ignore))
            {
                if (player == null || !hit.collider.transform.IsChildOf(player.transform))
                {
                    effectiveRadius *= 0.68f;
                }
            }

            if (dist <= effectiveRadius)
            {
                _investigateTarget = noise.Position;
                CurrentState = StalkerState.Investigate;
                _agent.speed = noise.Type == NoiseType.Generator ? chaseSpeed * 0.85f : investigateSpeed;
                SetDestinationSafe(_investigateTarget);

                if (noise.Type == NoiseType.Generator || noise.Loudness >= 0.9f)
                {
                    PlayGrowlIfReady();
                }
            }
        }

        private void EnterChase()
        {
            CurrentState = StalkerState.Chase;
            _chaseElapsed = 0f;
            _agent.speed = chaseSpeed * chaseRampStartMultiplier;
            _agent.isStopped = false;
            _loseSightTimer = loseSightMemoryTime;
            PlayGrowlIfReady();
        }

        private void UpdateAntiCampingGuard()
        {
            if (player == null || player.Hiding == null || !player.Hiding.IsHiding)
            {
                _lockerCampTimer = 0f;
                return;
            }

            // If player is safely hidden (not caught entering), never softlock them by hovering near the locker forever
            if (CurrentState == StalkerState.PullFromHiding)
            {
                _lockerCampTimer = 0f;
                return;
            }

            float dist = Vector3.Distance(transform.position, player.transform.position);
            if (dist <= 5.2f)
            {
                _lockerCampTimer += Time.deltaTime;
                if (_lockerCampTimer >= maxLockerCampDuration)
                {
                    _lockerCampTimer = 0f;
                    CurrentState = StalkerState.DirectorRetreat;
                    _agent.speed = retreatSpeed;
                    _suspicion = 0f;
                    PickFarthestPatrolFromPlayer();
                }
            }
            else
            {
                _lockerCampTimer = Mathf.Max(0f, _lockerCampTimer - Time.deltaTime);
            }
        }

        private void PickFarthestPatrolFromPlayer()
        {
            if (patrolPoints == null || patrolPoints.Count == 0 || player == null) return;
            Transform farthest = null;
            float maxDist = -1f;
            foreach (Transform t in patrolPoints)
            {
                if (t == null) continue;
                float d = Vector3.Distance(player.transform.position, t.position);
                if (d > maxDist)
                {
                    maxDist = d;
                    farthest = t;
                }
            }
            if (farthest != null) SetDestinationSafe(farthest.position);
        }

        private void UpdateStateMachine()
        {
            switch (CurrentState)
            {
                case StalkerState.Patrol:
                    _agent.speed = patrolSpeed;
                    if (HasReachedDestination())
                    {
                        _stateTimer += Time.deltaTime;
                        if (_stateTimer >= 1.4f)
                        {
                            _stateTimer = 0f;
                            PickNextPatrolPoint();
                        }
                    }
                    break;

                case StalkerState.Investigate:
                    if (HasReachedDestination())
                    {
                        EnterSearchArea(_investigateTarget);
                    }
                    break;

                case StalkerState.SearchArea:
                    _agent.speed = patrolSpeed * 1.05f;
                    _stateTimer -= Time.deltaTime;
                    if (HasReachedDestination())
                    {
                        Vector3 randomOffset = Random.insideUnitSphere * 4.5f;
                        randomOffset.y = 0f;
                        SetDestinationSafe(_investigateTarget + randomOffset);
                    }
                    if (_stateTimer <= 0f)
                    {
                        CurrentState = StalkerState.Patrol;
                        PickNextPatrolPoint();
                    }
                    break;

                case StalkerState.Chase:
                    _chaseElapsed += Time.deltaTime;
                    float rampT = chaseRampDuration > 0.01f ? Mathf.Clamp01(_chaseElapsed / chaseRampDuration) : 1f;
                    _agent.speed = Mathf.Lerp(chaseSpeed * chaseRampStartMultiplier, chaseSpeed, rampT);
                    if (_hasDirectSightThisFrame)
                    {
                        SetDestinationSafe(player.transform.position);
                    }
                    else
                    {
                        _loseSightTimer -= Time.deltaTime;
                        SetDestinationSafe(_lastKnownPlayerPos);
                        if (_loseSightTimer <= 0f && HasReachedDestination())
                        {
                            EnterSearchArea(_lastKnownPlayerPos);
                            break;
                        }
                    }

                    // Attempt melee hit if close and player is exposed
                    if (player != null && player.Vitals != null && !player.Vitals.IsDead
                        && (player.Hiding == null || !player.Hiding.IsHiding))
                    {
                        float distToPlayer = Vector3.Distance(transform.position, player.transform.position);
                        if (distToPlayer <= attackRange)
                        {
                            PerformAttack();
                        }
                    }
                    break;

                case StalkerState.PullFromHiding:
                    if (_targetHidingSpot == null || !_targetHidingSpot.IsOccupied)
                    {
                        CurrentState = StalkerState.Patrol;
                        PickNextPatrolPoint();
                        break;
                    }

                    if (HasReachedDestination(1.55f))
                    {
                        _targetHidingSpot.ForceDoorOpenVisual();
                        if (player != null && player.Hiding != null)
                        {
                            player.Hiding.ForcePullOutByStalker(transform.position);
                        }
                        _targetHidingSpot = null;
                        PerformAttack();
                    }
                    break;

                case StalkerState.AttackRecovery:
                    _agent.isStopped = true;
                    _stateTimer -= Time.deltaTime;
                    if (player != null)
                    {
                        Vector3 lookDir = player.transform.position - transform.position;
                        lookDir.y = 0f;
                        if (lookDir.sqrMagnitude > 0.001f)
                        {
                            transform.rotation = Quaternion.Slerp(
                                transform.rotation,
                                Quaternion.LookRotation(lookDir),
                                Time.deltaTime * 6f);
                        }
                    }
                    if (_stateTimer <= 0f)
                    {
                        _agent.isStopped = false;
                        if (_hasDirectSightThisFrame)
                            EnterChase();
                        else
                            EnterSearchArea(_lastKnownPlayerPos);
                    }
                    break;

                case StalkerState.DirectorRetreat:
                    _agent.speed = retreatSpeed;
                    if (HasReachedDestination())
                    {
                        CurrentState = StalkerState.Patrol;
                        PickNextPatrolPoint();
                    }
                    break;
            }
        }

        private void PerformAttack()
        {
            if (player == null || player.Vitals == null) return;

            bool hitApplied = player.Vitals.TakeDamage(1, transform.position, HeadLookPoint);
            if (hitApplied)
            {
                PlayGrowlIfReady();
                CurrentState = StalkerState.AttackRecovery;
                _stateTimer = attackRecoveryDuration;
                _agent.isStopped = true;
            }
        }

        private void EnterSearchArea(Vector3 center)
        {
            _investigateTarget = center;
            CurrentState = StalkerState.SearchArea;
            _stateTimer = searchDuration;
        }

        private void PickNextPatrolPoint()
        {
            if (patrolPoints == null || patrolPoints.Count == 0) return;

            int nextIndex = Random.Range(0, patrolPoints.Count);
            if (patrolPoints.Count > 1 && nextIndex == _currentPatrolIndex)
            {
                nextIndex = (nextIndex + 1) % patrolPoints.Count;
            }

            _currentPatrolIndex = nextIndex;
            if (patrolPoints[_currentPatrolIndex] != null)
            {
                SetDestinationSafe(patrolPoints[_currentPatrolIndex].position);
            }
        }

        private void SetDestinationSafe(Vector3 targetPos)
        {
            if (!_agent.isOnNavMesh) return;
            if (NavMesh.SamplePosition(targetPos, out NavMeshHit hit, 3.5f, NavMesh.AllAreas))
            {
                _agent.SetDestination(hit.position);
            }
        }

        private bool HasReachedDestination(float extraTolerance = 0.45f)
        {
            if (!_agent.isOnNavMesh || _agent.pathPending) return false;
            return _agent.remainingDistance <= _agent.stoppingDistance + extraTolerance;
        }

        private void UpdateDoorOpening()
        {
            _doorCheckTimer -= Time.deltaTime;
            if (_doorCheckTimer > 0f) return;
            _doorCheckTimer = 0.35f;

            Ray ray = new Ray(transform.position + Vector3.up * 1.1f, transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, 1.45f, ~0, QueryTriggerInteraction.Collide))
            {
                InteractableDoor door = hit.collider.GetComponentInParent<InteractableDoor>();
                if (door != null && !door.IsOpen && !door.IsLocked)
                {
                    door.OpenByStalker();
                }
            }
        }

        private void PlayGrowlIfReady()
        {
            if (_growlCooldown > 0f) return;
            _growlCooldown = 3.5f;
            HorrorAudioManager.Instance?.PlayStalkerGrowl(transform.position);
        }
    }
}
