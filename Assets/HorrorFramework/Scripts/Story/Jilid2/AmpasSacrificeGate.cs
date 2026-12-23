using UnityEngine;
using HorrorFramework.Atmosphere;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;

namespace HorrorFramework.Story.Jilid2
{
    /// <summary>
    /// End of Babak 2 -> Babak 3: Blinding white-light hydraulic hatch sealing the White Cathedral.
    /// Ampas steps into the burning white light to hold the lever open so Nara can climb up alone.
    /// </summary>
    public class AmpasSacrificeGate : MonoBehaviour, IInteractable
    {
        [SerializeField] private AmpasCompanionAI ampas;
        [SerializeField] private Transform leverSpot;
        [SerializeField] private GameObject sealedGateMesh;
        [SerializeField] private Transform cathedralEntryPoint;

        private bool _sacrificeTriggered;
        private bool _playerEnteredCathedral;
        private float _openTimer;

        public void Configure(AmpasCompanionAI companion, Transform leverAnchor, GameObject gateMesh, Transform cathedralEntry)
        {
            ampas = companion;
            leverSpot = leverAnchor;
            sealedGateMesh = gateMesh;
            cathedralEntryPoint = cathedralEntry;
        }

        private void Update()
        {
            if (!_sacrificeTriggered || _playerEnteredCathedral) return;

            _openTimer -= Time.deltaTime;
            if (_openTimer <= 0f)
            {
                // Auto-seal warning if player waits too long; allow re-interacting if still below
                _sacrificeTriggered = false;
                if (sealedGateMesh != null) sealedGateMesh.SetActive(true);
            }
        }

        public bool CanInteract(PlayerContext context)
        {
            return !_playerEnteredCathedral && Jilid2StateManager.Instance != null
                   && Jilid2StateManager.Instance.HasWeepingEyes;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            if (!_sacrificeTriggered)
                return InputDevicePrompt.FormatInteract("Minta Ampas Menahan Tuas Cahaya Putih (Naik ke Katedral)");
            return InputDevicePrompt.FormatInteract("Panjat Cepat Menembus Pintu Katedral Putih!");
        }

        public void Interact(PlayerContext context)
        {
            if (_playerEnteredCathedral || context == null) return;

            if (!_sacrificeTriggered)
            {
                _sacrificeTriggered = true;
                _openTimer = 18f;
                if (ampas != null && leverSpot != null)
                {
                    ampas.BeginSacrificeHold(leverSpot);
                }
                if (sealedGateMesh != null) sealedGateMesh.SetActive(false);

                HorrorAudioManager.Instance?.PlayGeneratorStart(transform.position);
                HorrorAtmosphereController.Instance?.TriggerWhiteFlash();
                Jilid2StateManager.Instance?.ShowSubtitle("Ampas", "(Tubuh Ampas berasap terbakar cahaya putih sambil menahan tuas hidrolik — 'Cepat naik, Nara!')", 5.5f);
                return;
            }

            // Climb up into the White Cathedral!
            _playerEnteredCathedral = true;
            if (cathedralEntryPoint != null && context.Controller != null)
            {
                context.Controller.TeleportTo(cathedralEntryPoint.position, cathedralEntryPoint.eulerAngles.y);
            }
            Jilid2StateManager.Instance?.SetAct(Jilid2Act.Act3_WhiteCathedral);
            GameManager.Instance?.SaveCheckpoint("Jilid II - Katedral Putih");
        }
    }
}
