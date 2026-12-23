using UnityEngine;
using HorrorFramework.Player;
using HorrorFramework.Story.Jilid2;

namespace HorrorFramework.Audio
{
    /// <summary>
    /// Dynamically muffles audio using AudioLowPassFilter when Nara hides inside a locker,
    /// holds her breath, or is critically injured (1 HP).
    /// </summary>
    [RequireComponent(typeof(AudioListener))]
    public class PlayerAudioFilterController : MonoBehaviour
    {
        [SerializeField] private float normalCutoffHz = 22000f;
        [SerializeField] private float hidingCutoffHz = 760f;
        [SerializeField] private float holdBreathCutoffHz = 950f;
        [SerializeField] private float criticalHpCutoffHz = 1450f;

        private AudioLowPassFilter _lowPass;
        private PlayerContext _player;

        private void Awake()
        {
            _lowPass = GetComponent<AudioLowPassFilter>();
            if (_lowPass == null) _lowPass = gameObject.AddComponent<AudioLowPassFilter>();
            _lowPass.cutoffFrequency = normalCutoffHz;
            _lowPass.lowpassResonanceQ = 1.15f;
        }

        private void Start()
        {
            _player = GetComponentInParent<PlayerContext>();
        }

        private void Update()
        {
            float targetCutoff = normalCutoffHz;

            if (_player != null)
            {
                if (_player.Hiding != null && _player.Hiding.IsHiding)
                {
                    targetCutoff = Mathf.Min(targetCutoff, hidingCutoffHz);
                }
                if (_player.Vitals != null && _player.Vitals.IsCriticallyInjured)
                {
                    targetCutoff = Mathf.Min(targetCutoff, criticalHpCutoffHz);
                }
            }

            if (Jilid2StateManager.Instance != null && Jilid2StateManager.Instance.IsHoldingBreath)
            {
                targetCutoff = Mathf.Min(targetCutoff, holdBreathCutoffHz);
            }

            _lowPass.cutoffFrequency = Mathf.Lerp(_lowPass.cutoffFrequency, targetCutoff, Time.unscaledDeltaTime * 7f);
        }
    }
}
