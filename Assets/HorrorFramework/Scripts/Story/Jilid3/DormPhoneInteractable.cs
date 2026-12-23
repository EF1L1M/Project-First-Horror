using UnityEngine;
using HorrorFramework.Atmosphere;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;

namespace HorrorFramework.Story.Jilid3
{
    /// <summary>
    /// Jilid III Prologue: Ringing phone from Mother in 20-year-old Nara's dorm room.
    /// Triggers blinding white explosion from the phone and starts "Prosedur Putih",
    /// opening the dorm door directly onto the Faceless Campus ruins.
    /// </summary>
    public class DormPhoneInteractable : MonoBehaviour, IInteractable
    {
        private bool _answered;
        private float _ringTimer = 1.5f;

        private void Update()
        {
            if (_answered) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;

            _ringTimer -= Time.deltaTime;
            if (_ringTimer <= 0f)
            {
                _ringTimer = 3.2f;
                HorrorAudioManager.Instance?.PlayPhoneRing(transform.position);
            }
        }

        public bool CanInteract(PlayerContext context)
        {
            return !_answered && Jilid3StateManager.Instance != null
                   && Jilid3StateManager.Instance.CurrentAct == Jilid3Act.Prologue_DormRoom;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            return InputDevicePrompt.FormatInteract("Angkat Telepon dari Ibu");
        }

        public void Interact(PlayerContext context)
        {
            if (_answered) return;
            _answered = true;

            HorrorAtmosphereController.Instance?.TriggerWhiteFlash();
            HorrorAtmosphereController.Instance?.TriggerCameraShake(0.8f, 0.25f);
            Jilid3StateManager.Instance?.PushWhiteErasure(0.75f);
            Jilid3StateManager.Instance?.ShowSubtitle("Ibu", "\"Halo, Nara? Kamu baik-baik sa—\" [CAHAYA PUTIH MELEDAK DARI GAGANG TELEPON]", 3.8f);
            Invoke(nameof(BeginCampusAct), 3.2f);
        }

        private void BeginCampusAct()
        {
            Jilid3StateManager.Instance?.SetAct(Jilid3Act.Act1_FacelessCampus);
            GameManager.Instance?.SaveCheckpoint("Jilid III - Lorong Kampus Tanpa Wajah");
        }
    }
}
