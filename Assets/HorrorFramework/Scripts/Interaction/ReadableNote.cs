using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Inventory;
using HorrorFramework.Player;

namespace HorrorFramework.Interaction
{
    public class ReadableNote : MonoBehaviour, IInteractable
    {
        [SerializeField] private NoteData noteData;

        public NoteData NoteData => noteData;

        public void Configure(NoteData data)
        {
            noteData = data;
        }

        public bool CanInteract(PlayerContext context)
        {
            return noteData != null;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            return noteData != null
                ? InputDevicePrompt.FormatInteract($"Read \"{noteData.title}\"")
                : InputDevicePrompt.FormatInteract("Read Note");
        }

        public void Interact(PlayerContext context)
        {
            if (noteData == null) return;
            HorrorAudioManager.Instance?.PlayPickup();
            GameManager.Instance?.OpenNote(noteData);
        }
    }
}
