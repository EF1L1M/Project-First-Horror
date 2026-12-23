using UnityEngine;
using UnityEngine.AI;

namespace HorrorFramework.AI
{
    public enum CharacterMotionStyle
    {
        AmpasShamble,
        OverseerJerky,
        AksaPoised,
        DollWeep
    }

    /// <summary>
    /// Drives organic procedural 3D body/arm animations on our custom .obj character models
    /// (breathing, hunched shambling gait, trembling open reaching arms, jerky mannequin twitches).
    /// Automatically yields if the user attaches a custom humanoid Animator.
    /// </summary>
    public class ProceduralCharacterAnimator : MonoBehaviour
    {
        [SerializeField] private CharacterMotionStyle style = CharacterMotionStyle.AmpasShamble;
        [SerializeField] private Transform bodyRoot;
        [SerializeField] private Transform leftArmPivot;
        [SerializeField] private Transform rightArmPivot;

        private NavMeshAgent _agent;
        private Animator _externalAnimator;
        private Vector3 _bodyBasePos;
        private Quaternion _leftArmBaseRot;
        private Quaternion _rightArmBaseRot;
        private float _gaitPhase;
        private float _twitchTimer;
        private float _twitchAngle;

        public void Configure(CharacterMotionStyle motionStyle, Transform body, Transform leftArm = null, Transform rightArm = null)
        {
            style = motionStyle;
            bodyRoot = body;
            leftArmPivot = leftArm;
            rightArmPivot = rightArm;
        }

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _externalAnimator = GetComponentInChildren<Animator>();
            if (bodyRoot != null) _bodyBasePos = bodyRoot.localPosition;
            if (leftArmPivot != null) _leftArmBaseRot = leftArmPivot.localRotation;
            if (rightArmPivot != null) _rightArmBaseRot = rightArmPivot.localRotation;
        }

        private void Update()
        {
            if (_externalAnimator != null && _externalAnimator.isActiveAndEnabled) return;
            if (bodyRoot == null) return;

            float speed = _agent != null && _agent.isOnNavMesh ? _agent.velocity.magnitude : 0f;
            float t = Time.time;

            switch (style)
            {
                case CharacterMotionStyle.AmpasShamble:
                    _gaitPhase += Time.deltaTime * (1.8f + speed * 2.1f);
                    float bob = Mathf.Abs(Mathf.Sin(_gaitPhase)) * (0.04f + Mathf.Clamp01(speed * 0.25f) * 0.08f);
                    float swayRoll = Mathf.Sin(_gaitPhase) * (2.5f + speed * 2.2f);
                    bodyRoot.localPosition = _bodyBasePos + new Vector3(0f, bob, 0f);
                    bodyRoot.localRotation = Quaternion.Euler(4f + speed * 2f, 0f, swayRoll);

                    // Outstretched open arms tremble gently as Ampas reaches out
                    if (leftArmPivot != null)
                        leftArmPivot.localRotation = _leftArmBaseRot * Quaternion.Euler(Mathf.Sin(t * 7.5f) * 5f, Mathf.Cos(t * 5.2f) * 4f, 0f);
                    if (rightArmPivot != null)
                        rightArmPivot.localRotation = _rightArmBaseRot * Quaternion.Euler(Mathf.Cos(t * 8.1f) * 5f, Mathf.Sin(t * 4.8f) * 4f, 0f);
                    break;

                case CharacterMotionStyle.OverseerJerky:
                    _twitchTimer -= Time.deltaTime;
                    if (_twitchTimer <= 0f)
                    {
                        _twitchTimer = Random.Range(0.28f, 0.85f);
                        _twitchAngle = Random.value < 0.45f ? Random.Range(-14f, 14f) : 0f;
                    }
                    bodyRoot.localRotation = Quaternion.Euler(0f, 0f, _twitchAngle);
                    break;

                case CharacterMotionStyle.AksaPoised:
                    float breath = Mathf.Sin(t * 1.4f) * 0.015f;
                    bodyRoot.localPosition = _bodyBasePos + new Vector3(0f, breath, 0f);
                    break;

                case CharacterMotionStyle.DollWeep:
                    float sob = Mathf.Sin(t * 11f) * 1.8f;
                    bodyRoot.localRotation = Quaternion.Euler(Mathf.Abs(sob), 0f, sob * 0.6f);
                    break;
            }
        }
    }
}
