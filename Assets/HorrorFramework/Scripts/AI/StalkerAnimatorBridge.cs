using UnityEngine;
using UnityEngine.AI;
using HorrorFramework.Story.Jilid2;

namespace HorrorFramework.AI
{
    /// <summary>
    /// Connects StalkerAI / AmpasCompanionAI / OverseerMannequinAI runtime states
    /// to any rigged 3D character Animator (e.g. free Mixamo FBX models).
    /// Standard Parameters: Speed (float), IsChasing (bool), Attack (trigger), PullFromLocker (trigger), Jumpscare (trigger).
    /// </summary>
    public class StalkerAnimatorBridge : MonoBehaviour
    {
        [SerializeField] private Animator targetAnimator;
        [SerializeField] private GameObject placeholderPrimitivesRoot;

        private NavMeshAgent _agent;
        private StalkerAI _stalkerAI;
        private OverseerMannequinAI _overseerAI;
        private StalkerState _lastState = StalkerState.Patrol;

        private static readonly int ParamSpeed = Animator.StringToHash("Speed");
        private static readonly int ParamIsChasing = Animator.StringToHash("IsChasing");
        private static readonly int ParamAttack = Animator.StringToHash("Attack");
        private static readonly int ParamPullFromLocker = Animator.StringToHash("PullFromLocker");
        private static readonly int ParamJumpscare = Animator.StringToHash("Jumpscare");

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _stalkerAI = GetComponent<StalkerAI>();
            _overseerAI = GetComponent<OverseerMannequinAI>();
            ResolveAnimator();
        }

        public void ResolveAnimator()
        {
            if (targetAnimator == null)
            {
                targetAnimator = GetComponentInChildren<Animator>();
            }
            // If user dropped in a real rigged 3D model with an Animator, automatically hide primitive placeholders!
            if (targetAnimator != null && placeholderPrimitivesRoot != null)
            {
                placeholderPrimitivesRoot.SetActive(false);
            }
        }

        public void SetPlaceholderRoot(GameObject placeholderRoot)
        {
            placeholderPrimitivesRoot = placeholderRoot;
        }

        private void Update()
        {
            if (targetAnimator == null || !targetAnimator.isActiveAndEnabled) return;

            float speed = _agent != null ? _agent.velocity.magnitude : 0f;
            targetAnimator.SetFloat(ParamSpeed, speed, 0.1f, Time.deltaTime);

            bool chasing = (_stalkerAI != null && _stalkerAI.IsChasing)
                           || (_overseerAI != null && _overseerAI.IsAlerted);
            targetAnimator.SetBool(ParamIsChasing, chasing);

            if (_stalkerAI != null && _stalkerAI.CurrentState != _lastState)
            {
                if (_stalkerAI.CurrentState == StalkerState.AttackRecovery)
                    targetAnimator.SetTrigger(ParamAttack);
                else if (_stalkerAI.CurrentState == StalkerState.PullFromHiding)
                    targetAnimator.SetTrigger(ParamPullFromLocker);

                _lastState = _stalkerAI.CurrentState;
            }
        }

        public void TriggerJumpscareAnimation()
        {
            if (targetAnimator != null) targetAnimator.SetTrigger(ParamJumpscare);
        }
    }
}
