using System.Collections.Generic;
using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;

namespace HorrorFramework.Story.Jilid3
{
    /// <summary>
    /// Babak 3 Trilogy Twist: Opening the small rusted door behind Aksa's empty throne
    /// dissolves the grand white marble around it, exposing the frozen 10-year-old bedroom corner
    /// and the terrified 10-year-old child core of Aksa curled inside a closet.
    /// </summary>
    public class ThroneSecretDoorInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private List<GameObject> marbleIllusionShells = new List<GameObject>();
        [SerializeField] private GameObject childhoodRoomReveal;

        private bool _opened;

        public void Configure(List<GameObject> shells, GameObject roomReveal)
        {
            marbleIllusionShells = shells ?? new List<GameObject>();
            childhoodRoomReveal = roomReveal;
            if (childhoodRoomReveal != null) childhoodRoomReveal.SetActive(false);
        }

        public bool CanInteract(PlayerContext context)
        {
            return !_opened && Jilid3StateManager.Instance != null
                   && Jilid3StateManager.Instance.CurrentAct == Jilid3Act.Act3_BehindTheThrone;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            return InputDevicePrompt.FormatInteract("Buka Pintu Berkarat di Balik Takhta (Jarum Jahit)");
        }

        public void Interact(PlayerContext context)
        {
            if (_opened) return;
            _opened = true;

            HorrorAudioManager.Instance?.PlayDoorCreak(transform.position);
            foreach (var s in marbleIllusionShells) if (s != null) s.SetActive(false);
            if (childhoodRoomReveal != null) childhoodRoomReveal.SetActive(true);

            Jilid3StateManager.Instance?.DiscoverAksaChildOrigin();
            gameObject.SetActive(false);
        }
    }
}
