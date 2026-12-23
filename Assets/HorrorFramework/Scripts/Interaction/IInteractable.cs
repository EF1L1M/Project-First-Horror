using HorrorFramework.Player;

namespace HorrorFramework.Interaction
{
    public interface IInteractable
    {
        bool CanInteract(PlayerContext context);
        string GetInteractPrompt(PlayerContext context);
        void Interact(PlayerContext context);
    }

    /// <summary>
    /// Optional extension for emotionally charged interactions that require holding the Interact button
    /// (e.g. severing the Wet Cloth Doll in Babak 2 while listening to its sobbing).
    /// </summary>
    public interface IHoldInteractable : IInteractable
    {
        float HoldDuration { get; }
        string HoldActionLabel { get; }
        void OnHoldTick(PlayerContext context, float normalizedProgress);
        void OnHoldCancelled();
    }
}
