using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Interaction;
using HorrorFramework.Player;

namespace HorrorFramework.Story.Jilid3
{
    /// <summary>
    /// Babak 1 Memory Anchor (Suara Ibu, Buku Sketsa Masa Kecil, Hangat Kopi Pagi).
    /// Player holds Interact to lock warm memories before the White Erasure Wave wipes them away.
    /// </summary>
    public class MemoryAnchorInteractable : MonoBehaviour, IHoldInteractable
    {
        [SerializeField] private string anchorTitle = "Suara Ibu";
        [SerializeField] private string memoryWhisper = "\"Kalau kamu lelah, pulang saja ya, Nak...\"";
        [SerializeField] private float holdDuration = 2.2f;
        [SerializeField] private Renderer anchorRenderer;

        public float HoldDuration => holdDuration;
        public string HoldActionLabel => $"MENGUNCI JANGKAR INGATAN: {anchorTitle.ToUpperInvariant()}...";

        private bool _saved;

        public void Configure(string title, string whisper, Renderer rend)
        {
            anchorTitle = title;
            memoryWhisper = whisper;
            anchorRenderer = rend;
        }

        public bool CanInteract(PlayerContext context) => !_saved;

        public string GetInteractPrompt(PlayerContext context)
        {
            return $"Tahan {InputDevicePrompt.InteractKey} — Kunci Jangkar Ingatan ({anchorTitle})";
        }

        public void OnHoldTick(PlayerContext context, float normalizedProgress)
        {
            if (anchorRenderer != null && anchorRenderer.material != null && anchorRenderer.material.HasProperty("_EmissionColor"))
            {
                anchorRenderer.material.EnableKeyword("_EMISSION");
                anchorRenderer.material.SetColor("_EmissionColor", new Color(1f, 0.8f, 0.35f) * (0.8f + normalizedProgress * 2.5f));
            }
        }

        public void OnHoldCancelled() { }

        public void Interact(PlayerContext context)
        {
            if (_saved) return;
            _saved = true;

            HorrorAudioManager.Instance?.PlayKintsugiWarmChord();
            Jilid3StateManager.Instance?.ShowSubtitle("Kenangan", memoryWhisper, 4.5f);
            Jilid3StateManager.Instance?.RegisterMemoryAnchorSaved(anchorTitle);
        }
    }
}
