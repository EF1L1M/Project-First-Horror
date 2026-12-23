using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;

namespace HorrorFramework.Story
{
    /// <summary>
    /// Act 4 Climax in the Porcelain Workshop (Floor 3):
    /// Nara hands back the Surgical Scissors to Aksa -> piano cuts dead -> Aksa's smile widens ->
    /// player movement turns cold & stiff -> Aksa pulls the lever opening the porcelain trapdoor into the Pit.
    /// </summary>
    public class AksaBetrayalInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameObject trapdoorFloorMesh;
        [SerializeField] private Transform leverHandle;
        [SerializeField] private Transform aksaSmileVisual;

        private bool _betrayalStarted;
        private bool _trapdoorOpened;
        private float _sequenceTimer;

        public void Configure(GameObject trapdoorFloor, Transform lever, Transform smile)
        {
            trapdoorFloorMesh = trapdoorFloor;
            leverHandle = lever;
            aksaSmileVisual = smile;
        }

        private void Update()
        {
            if (!_betrayalStarted || _trapdoorOpened) return;

            _sequenceTimer += Time.deltaTime;

            // Unnaturally symmetrical widening smile
            if (aksaSmileVisual != null)
            {
                Vector3 s = aksaSmileVisual.localScale;
                s.x = Mathf.Lerp(s.x, 0.36f, Time.deltaTime * 2.5f);
                aksaSmileVisual.localScale = s;
            }

            if (_sequenceTimer >= 4.2f)
            {
                OpenTrapdoor();
            }
        }

        public bool CanInteract(PlayerContext context)
        {
            return !_betrayalStarted && PorcelainStateManager.Instance != null
                   && PorcelainStateManager.Instance.CurrentAct == StoryAct.Act4_PorcelainWorkshop;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            return InputDevicePrompt.FormatInteract("Serahkan Gunting Bedah kepada Aksa");
        }

        public void Interact(PlayerContext context)
        {
            if (_betrayalStarted) return;
            _betrayalStarted = true;
            _sequenceTimer = 0f;
            PorcelainStateManager.Instance?.TriggerAct4Betrayal();
        }

        private void OpenTrapdoor()
        {
            _trapdoorOpened = true;
            if (leverHandle != null)
            {
                leverHandle.localRotation = Quaternion.Euler(55f, 0f, 0f);
            }
            HorrorAudioManager.Instance?.PlayDoorCreak(transform.position);
            if (trapdoorFloorMesh != null)
            {
                trapdoorFloorMesh.SetActive(false);
            }

            Invoke(nameof(TriggerFallToPit), 0.55f);
        }

        private void TriggerFallToPit()
        {
            PorcelainStateManager.Instance?.EnterEpiloguePit();
        }
    }
}
