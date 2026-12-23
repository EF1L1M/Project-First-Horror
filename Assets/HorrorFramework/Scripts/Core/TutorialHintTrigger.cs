using UnityEngine;

namespace HorrorFramework.Core
{
    public enum TutorialTopic
    {
        BasicMoveAndFlashlight,
        StealthCrouchAndHide,
        HoldToInteract,
        TearVisionAndHoldBreath
    }

    /// <summary>
    /// Natural diegetic tutorial zone showing contextual, input-device-aware hints as the player explores.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class TutorialHintTrigger : MonoBehaviour
    {
        [SerializeField] private TutorialTopic topic = TutorialTopic.BasicMoveAndFlashlight;
        [SerializeField] private string customMessage = "";

        private bool _shown;

        public void Configure(TutorialTopic t, string custom = "")
        {
            topic = t;
            customMessage = custom;
        }

        private void Reset()
        {
            var c = GetComponent<Collider>();
            if (c != null) c.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_shown || !other.CompareTag("Player")) return;
            if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing) return;

            _shown = true;
            string msg = !string.IsNullOrEmpty(customMessage) ? customMessage : topic switch
            {
                TutorialTopic.BasicMoveAndFlashlight =>
                    $"TIP: Tekan {InputDevicePrompt.FlashlightKey} untuk Senter, {InputDevicePrompt.SprintKey} untuk Lari, {InputDevicePrompt.InteractKey} untuk Interaksi.",
                TutorialTopic.StealthCrouchAndHide =>
                    $"TIP STEALTH: Tekan {InputDevicePrompt.CrouchKey} untuk Jongkok senyap, matikan Senter ({InputDevicePrompt.FlashlightKey}) & bersembunyi di Lemari.",
                TutorialTopic.HoldToInteract =>
                    $"TIP: Beberapa objek penting membutuhkan TAHAN tombol {InputDevicePrompt.InteractKey} hingga bar penuh.",
                TutorialTopic.TearVisionAndHoldBreath =>
                    $"TIP SURVIVAL: Tekan {InputDevicePrompt.TearVisionKey} untuk Penglihatan Air Mata & tahan {InputDevicePrompt.HoldBreathKey} untuk menahan napas dekat Pengawas.",
                _ => string.Empty
            };

            GameManager.Instance.ShowToast(msg);
        }
    }
}
