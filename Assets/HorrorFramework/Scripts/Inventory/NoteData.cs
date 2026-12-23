using UnityEngine;

namespace HorrorFramework.Inventory
{
    /// <summary>
    /// Modular ScriptableObject for lore documents and clues. Populate later when writing the story!
    /// </summary>
    [CreateAssetMenu(fileName = "NewNoteData", menuName = "Horror Game/Note Data")]
    public class NoteData : ScriptableObject
    {
        public string noteId = "note_01";
        public string title = "Untitled Document";
        public string author = "Unknown";
        [TextArea(6, 16)] public string bodyText = "Write your story note here...";
    }
}
