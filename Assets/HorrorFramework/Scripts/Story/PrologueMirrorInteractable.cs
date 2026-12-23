using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;
using HorrorFramework.UI;

namespace HorrorFramework.Story
{
    /// <summary>
    /// Prologue cracked bathroom mirror: opens interactive 3-step "Susun Wajah Baru" choice UI.
    /// With every choice, Aksa's reflection moves independently/desyncs before pulling Nara into Rumah Pikiran.
    /// </summary>
    public class PrologueMirrorInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform aksaReflectionTransform;
        [SerializeField] private Transform aksaReachingArm;

        private bool _completed;
        private MirrorChoiceUI _choiceUI;

        public void Configure(Transform reflection, Transform reachingArm)
        {
            aksaReflectionTransform = reflection;
            aksaReachingArm = reachingArm;
            if (aksaReachingArm != null) aksaReachingArm.gameObject.SetActive(false);
        }

        private void Start()
        {
            _choiceUI = FindFirstObjectByType<MirrorChoiceUI>();
        }

        public bool CanInteract(PlayerContext context)
        {
            return !_completed && PorcelainStateManager.Instance != null
                   && PorcelainStateManager.Instance.CurrentAct == StoryAct.Prologue_Bathroom;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            return InputDevicePrompt.FormatInteract("Tatap Cermin Retak & Susun Wajah Baru");
        }

        public void Interact(PlayerContext context)
        {
            if (_completed) return;
            if (_choiceUI == null) _choiceUI = FindFirstObjectByType<MirrorChoiceUI>();
            if (_choiceUI == null)
            {
                FinishPullIntoHouse();
                return;
            }

            _choiceUI.BeginMirrorCreation(OnChoiceStep, FinishPullIntoHouse);
        }

        private void OnChoiceStep(int step)
        {
            HorrorAudioManager.Instance?.PlayFlashlightClick();
            // Reflection moves out of sync with Nara!
            if (aksaReflectionTransform != null)
            {
                aksaReflectionTransform.localPosition += new Vector3(0f, 0f, -0.18f);
                aksaReflectionTransform.localRotation = Quaternion.Euler(0f, 180f, step * 7f - 10f);
            }

            if (step == 1)
                PorcelainStateManager.Instance?.ShowSubtitle("Nara", "(Kenapa bayanganku di cermin menegakkan bahu lebih dulu dariku...?)", 3.8f);
            else if (step == 2)
                PorcelainStateManager.Instance?.ShowSubtitle("Aksa", "Bagus... suara gemetar itu tidak cocok untukmu.", 3.8f);
        }

        private void FinishPullIntoHouse()
        {
            _completed = true;
            if (aksaReachingArm != null) aksaReachingArm.gameObject.SetActive(true);
            PorcelainStateManager.Instance?.ShowSubtitle("Aksa", "Kemarilah. Biar aku bantu membuang semua yang membuatmu malu.", 3.5f);
            Invoke(nameof(ExecuteTransition), 1.4f);
        }

        private void ExecuteTransition()
        {
            PorcelainStateManager.Instance?.CompletePrologueMirror();
        }
    }
}
