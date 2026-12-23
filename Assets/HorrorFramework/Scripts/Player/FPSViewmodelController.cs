using UnityEngine;
using HorrorFramework.Core;
using HorrorFramework.Story;
using HorrorFramework.Story.Jilid2;
using HorrorFramework.Story.Jilid3;

namespace HorrorFramework.Player
{
    /// <summary>
    /// First-person viewmodel controller displaying Nara's hands, Flashlight, Surgical Scissors (Jilid I),
    /// and Large Sewing Needle (Jilid II/III) with mouse sway, walk bob, porcelain bleaching, and Jilid II hand tremor.
    /// Drop a rigged free FPS Arms .fbx into customRigRoot to replace placeholder arms without changing code.
    /// </summary>
    public class FPSViewmodelController : MonoBehaviour
    {
        [Header("Viewmodel Anchors")]
        [SerializeField] private Transform leftHandPivot;
        [SerializeField] private Transform rightHandPivot;
        [SerializeField] private GameObject flashlightMesh;
        [SerializeField] private GameObject scissorsMesh;
        [SerializeField] private GameObject sewingNeedleMesh;
        [SerializeField] private Renderer[] handSkinRenderers;
        [SerializeField] private GameObject customRigRoot;

        [Header("Motion Tuning")]
        [SerializeField] private float swayAmount = 0.018f;
        [SerializeField] private float swaySmooth = 9f;
        [SerializeField] private float bobAmount = 0.022f;

        private PlayerContext _player;
        private Vector3 _leftBasePos;
        private Vector3 _rightBasePos;
        private float _bobTimer;

        private static readonly Color WarmSkin = new Color(0.84f, 0.68f, 0.58f);
        private static readonly Color PorcelainWhite = new Color(0.92f, 0.94f, 0.96f);

        public void Configure(
            Transform leftPivot,
            Transform rightPivot,
            GameObject flMesh,
            GameObject scissMesh,
            GameObject needleMesh,
            Renderer[] skinRends)
        {
            leftHandPivot = leftPivot;
            rightHandPivot = rightPivot;
            flashlightMesh = flMesh;
            scissorsMesh = scissMesh;
            sewingNeedleMesh = needleMesh;
            handSkinRenderers = skinRends;
        }

        private void Awake()
        {
            _player = GetComponentInParent<PlayerContext>();
            if (leftHandPivot != null) _leftBasePos = leftHandPivot.localPosition;
            if (rightHandPivot != null) _rightBasePos = rightHandPivot.localPosition;
        }

        private void LateUpdate()
        {
            if (_player == null) return;
            bool playing = GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.Playing;
            bool hiding = _player.Hiding != null && _player.Hiding.IsHiding;

            // Hide arms cleanly while tucked inside a locker
            if (leftHandPivot != null) leftHandPivot.gameObject.SetActive(!hiding);
            if (rightHandPivot != null) rightHandPivot.gameObject.SetActive(!hiding);
            if (!playing || hiding) return;

            UpdateToolVisibility();
            UpdateHandSkinProgression();
            UpdateMotionAndTremor();
        }

        private void UpdateToolVisibility()
        {
            bool showFlashlight = _player.Flashlight != null && _player.Flashlight.IsOn;
            if (flashlightMesh != null) flashlightMesh.SetActive(showFlashlight);

            bool hasScissors = PorcelainStateManager.Instance != null && PorcelainStateManager.Instance.HasSurgicalScissors;
            bool hasNeedle = (Jilid2StateManager.Instance != null && Jilid2StateManager.Instance.HasSewingNeedle)
                             || (Jilid3StateManager.Instance != null && Jilid3StateManager.Instance.CurrentAct < Jilid3Act.Ending_Resolved);

            if (scissorsMesh != null) scissorsMesh.SetActive(hasScissors);
            if (sewingNeedleMesh != null) sewingNeedleMesh.SetActive(!hasScissors && hasNeedle);
        }

        private void UpdateHandSkinProgression()
        {
            if (handSkinRenderers == null || handSkinRenderers.Length == 0) return;

            Color targetColor = WarmSkin;
            if (PorcelainStateManager.Instance != null)
            {
                // Jilid I: Nara's hands bleach into cold cracked porcelain!
                targetColor = Color.Lerp(WarmSkin, PorcelainWhite, PorcelainStateManager.Instance.SterilityProgress);
            }
            else if (Jilid2StateManager.Instance != null)
            {
                // Jilid II: Warm human skin color returns as Nara stitches herself back!
                targetColor = Color.Lerp(PorcelainWhite, WarmSkin, Jilid2StateManager.Instance.RestoredHumanity);
            }

            foreach (var r in handSkinRenderers)
            {
                if (r != null && r.material != null)
                {
                    r.material.color = Color.Lerp(r.material.color, targetColor, Time.deltaTime * 3f);
                    if (r.material.HasProperty("_BaseColor"))
                        r.material.SetColor("_BaseColor", r.material.color);
                }
            }
        }

        private void UpdateMotionAndTremor()
        {
            Vector2 look = _player.Input != null ? _player.Input.LookInput : Vector2.zero;
            Vector3 sway = new Vector3(
                Mathf.Clamp(-look.x * 0.0015f, -swayAmount, swayAmount),
                Mathf.Clamp(-look.y * 0.0015f, -swayAmount, swayAmount),
                0f);

            Vector3 bob = Vector3.zero;
            if (_player.Controller != null && _player.Controller.IsMoving)
            {
                float freq = _player.Controller.IsSprinting ? 13f : (_player.Controller.IsCrouching ? 5.5f : 8.5f);
                _bobTimer += Time.deltaTime * freq;
                bob = new Vector3(Mathf.Cos(_bobTimer * 0.5f) * bobAmount * 0.7f, Mathf.Sin(_bobTimer) * bobAmount, 0f);
            }

            // Visible trembling right hand in Jilid I Prologue & Jilid II Trembling Hand Anti-Upgrade!
            Vector3 tremor = Vector3.zero;
            if (Jilid2StateManager.Instance != null && Jilid2StateManager.Instance.HandTremorIntensity > 0.01f)
            {
                float amp = Jilid2StateManager.Instance.HandTremorIntensity * 0.016f;
                tremor = new Vector3(Mathf.Sin(Time.time * 34f) * amp, Mathf.Cos(Time.time * 41f) * amp, 0f);
            }
            else if (PorcelainStateManager.Instance != null && PorcelainStateManager.Instance.CurrentAct == StoryAct.Prologue_Bathroom)
            {
                tremor = new Vector3(Mathf.Sin(Time.time * 28f) * 0.009f, Mathf.Cos(Time.time * 33f) * 0.009f, 0f);
            }

            if (leftHandPivot != null)
            {
                leftHandPivot.localPosition = Vector3.Lerp(leftHandPivot.localPosition, _leftBasePos + sway + bob, Time.deltaTime * swaySmooth);
            }
            if (rightHandPivot != null)
            {
                rightHandPivot.localPosition = Vector3.Lerp(rightHandPivot.localPosition, _rightBasePos + sway + bob + tremor, Time.deltaTime * swaySmooth);
            }
        }
    }
}
