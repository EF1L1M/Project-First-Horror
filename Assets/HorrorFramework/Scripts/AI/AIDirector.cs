using System.Collections.Generic;
using UnityEngine;
using HorrorFramework.Core;
using HorrorFramework.Player;

namespace HorrorFramework.AI
{
    public enum DirectorPhase
    {
        BuildTension,
        PeakPressure,
        ReliefCooldown
    }

    /// <summary>
    /// Alien: Isolation-inspired AI Director regulating dread and pacing.
    /// Nudges the Stalker into the player's wing when too calm, then grants relief windows after peak menace.
    /// </summary>
    public class AIDirector : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerContext player;
        [SerializeField] private StalkerAI stalker;

        [Header("Menace & Pacing Parameters (Beta.2 Tuned)")]
        [SerializeField] private float menaceCloseDistance = 10.5f;
        [SerializeField] private float safeDistanceThreshold = 18.0f;
        [SerializeField] private float chaseMenaceRate = 15.5f;
        [SerializeField] private float proximityMenaceRate = 5.8f;
        [SerializeField] private float reliefDecayRate = 6.2f;
        [SerializeField] private float peakMenaceThreshold = 82f;
        [SerializeField] private float reliefExitThreshold = 18f;

        [Header("Soft Nudge & Blind-Playtest Grace Settings")]
        [SerializeField] private float initialGraceDuration = 16f;
        [SerializeField] private float safeTimeBeforeNudge = 18f;
        [SerializeField] private float nudgeCooldownDuration = 16f;
        [SerializeField] private float minNudgeDistance = 10.5f;
        [SerializeField] private float maxNudgeDistance = 20.5f;
        [SerializeField] private float hidingReliefTriggerSeconds = 8.5f;

        public DirectorPhase CurrentPhase { get; private set; } = DirectorPhase.BuildTension;
        public float MenaceGauge { get; private set; } = 16f;
        public float DistanceToPlayer { get; private set; } = 99f;
        public float TensionNormalized { get; private set; }
        public bool IsChasing => stalker != null && stalker.IsChasing;
        public bool IsInGracePeriod => _graceTimer > 0f;
        public int TotalChaseCount { get; private set; }

        private float _safeTimer;
        private float _nudgeCooldown;
        private float _graceTimer;
        private float _hidingReliefTimer;
        private bool _wasChasingLastFrame;

        private void Awake()
        {
            if (player == null) player = FindFirstObjectByType<PlayerContext>();
            if (stalker == null) stalker = FindFirstObjectByType<StalkerAI>();
            _graceTimer = initialGraceDuration;
        }

        public void Configure(PlayerContext playerRef, StalkerAI stalkerRef)
        {
            player = playerRef;
            stalker = stalkerRef;
        }

        public void RestoreMenace(float menace)
        {
            MenaceGauge = Mathf.Clamp(menace, 0f, 100f);
            CurrentPhase = DirectorPhase.BuildTension;
            _safeTimer = 0f;
            _nudgeCooldown = 8f;
            _graceTimer = Mathf.Max(8f, initialGraceDuration * 0.6f);
            _hidingReliefTimer = 0f;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;
            if (player == null || stalker == null) return;

            DistanceToPlayer = Vector3.Distance(player.transform.position, stalker.transform.position);
            if (_nudgeCooldown > 0f) _nudgeCooldown -= Time.deltaTime;
            if (_graceTimer > 0f) _graceTimer -= Time.deltaTime;

            bool chasingNow = stalker.IsChasing;
            if (chasingNow && !_wasChasingLastFrame)
            {
                TotalChaseCount++;
            }
            _wasChasingLastFrame = chasingNow;

            UpdateMenaceAndPhase();
            UpdateTensionMetric();
        }

        private void UpdateMenaceAndPhase()
        {
            bool chasing = stalker.IsChasing;
            bool close = DistanceToPlayer <= menaceCloseDistance;
            bool hidingSafely = player.Hiding != null && player.Hiding.IsHiding && !chasing;

            // Reward stealth patience: if hidden safely for a sustained window while Stalker lingers nearby, grant Relief
            if (hidingSafely && close)
            {
                _hidingReliefTimer += Time.deltaTime;
                if (_hidingReliefTimer >= hidingReliefTriggerSeconds)
                {
                    _hidingReliefTimer = 0f;
                    CurrentPhase = DirectorPhase.ReliefCooldown;
                    SendStalkerToFarthestNode();
                    return;
                }
            }
            else
            {
                _hidingReliefTimer = Mathf.Max(0f, _hidingReliefTimer - Time.deltaTime);
            }

            switch (CurrentPhase)
            {
                case DirectorPhase.BuildTension:
                    if (chasing)
                    {
                        MenaceGauge = Mathf.Min(100f, MenaceGauge + chaseMenaceRate * Time.deltaTime);
                        _safeTimer = 0f;
                        CurrentPhase = DirectorPhase.PeakPressure;
                    }
                    else if (close)
                    {
                        float proximityFactor = 1f - Mathf.Clamp01(DistanceToPlayer / menaceCloseDistance);
                        MenaceGauge = Mathf.Min(100f, MenaceGauge + proximityMenaceRate * (0.4f + proximityFactor) * Time.deltaTime);
                        _safeTimer = 0f;
                        if (MenaceGauge >= 58f)
                        {
                            CurrentPhase = DirectorPhase.PeakPressure;
                        }
                    }
                    else
                    {
                        MenaceGauge = Mathf.Max(10f, MenaceGauge - 1.6f * Time.deltaTime);
                        if (DistanceToPlayer >= safeDistanceThreshold && _graceTimer <= 0f && !hidingSafely)
                        {
                            _safeTimer += Time.deltaTime;
                            if (_safeTimer >= safeTimeBeforeNudge && _nudgeCooldown <= 0f)
                            {
                                NudgeStalkerNearPlayerWing();
                                _safeTimer = 0f;
                                _nudgeCooldown = nudgeCooldownDuration;
                            }
                        }
                    }
                    break;

                case DirectorPhase.PeakPressure:
                    if (chasing)
                    {
                        MenaceGauge = Mathf.Min(100f, MenaceGauge + chaseMenaceRate * Time.deltaTime);
                    }
                    else if (close)
                    {
                        MenaceGauge = Mathf.Min(100f, MenaceGauge + proximityMenaceRate * Time.deltaTime);
                    }
                    else
                    {
                        MenaceGauge = Mathf.Max(0f, MenaceGauge - 2.5f * Time.deltaTime);
                    }

                    // Once tension peaks and player breaks chase, grant a relief cooldown
                    if (MenaceGauge >= peakMenaceThreshold && !chasing)
                    {
                        CurrentPhase = DirectorPhase.ReliefCooldown;
                        SendStalkerToFarthestNode();
                    }
                    break;

                case DirectorPhase.ReliefCooldown:
                    MenaceGauge = Mathf.Max(0f, MenaceGauge - reliefDecayRate * Time.deltaTime);
                    if (chasing)
                    {
                        // Player ran directly into the Stalker or made loud noise during relief
                        CurrentPhase = DirectorPhase.PeakPressure;
                    }
                    else if (MenaceGauge <= reliefExitThreshold)
                    {
                        CurrentPhase = DirectorPhase.BuildTension;
                        _safeTimer = 0f;
                    }
                    break;
            }
        }

        private void UpdateTensionMetric()
        {
            float proxTension = 1f - Mathf.Clamp01((DistanceToPlayer - 3.5f) / 14.5f);
            float chaseBonus = stalker.IsChasing ? 0.45f : 0f;
            float targetTension = Mathf.Clamp01(proxTension * 0.85f + chaseBonus);
            TensionNormalized = Mathf.Lerp(TensionNormalized, targetTension, Time.deltaTime * 4f);
        }

        private void NudgeStalkerNearPlayerWing()
        {
            IReadOnlyList<Transform> nodes = stalker.PatrolPoints;
            if (nodes == null || nodes.Count == 0) return;

            Transform bestNode = null;
            float bestScore = float.MaxValue;
            float idealDist = (minNudgeDistance + maxNudgeDistance) * 0.5f;

            foreach (Transform node in nodes)
            {
                if (node == null) continue;
                float d = Vector3.Distance(player.transform.position, node.position);
                if (d < minNudgeDistance || d > maxNudgeDistance) continue;

                float score = Mathf.Abs(d - idealDist);
                if (score < bestScore)
                {
                    bestScore = score;
                    bestNode = node;
                }
            }

            if (bestNode != null)
            {
                stalker.DirectToInvestigatePoint(bestNode.position);
            }
        }

        private void SendStalkerToFarthestNode()
        {
            IReadOnlyList<Transform> nodes = stalker.PatrolPoints;
            if (nodes == null || nodes.Count == 0) return;

            Transform farthest = null;
            float maxDist = -1f;

            foreach (Transform node in nodes)
            {
                if (node == null) continue;
                float d = Vector3.Distance(player.transform.position, node.position);
                if (d > maxDist)
                {
                    maxDist = d;
                    farthest = node;
                }
            }

            if (farthest != null)
            {
                stalker.OrderDirectorRetreat(farthest.position);
            }
        }
    }
}
