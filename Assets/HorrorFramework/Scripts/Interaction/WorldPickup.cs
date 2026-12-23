using UnityEngine;
using HorrorFramework.Audio;
using HorrorFramework.Core;
using HorrorFramework.Inventory;
using HorrorFramework.Player;

namespace HorrorFramework.Interaction
{
    public class WorldPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private string saveId = "pickup_default";
        [SerializeField] private ItemData itemData;

        private bool _collected;

        public string SaveId => saveId;
        public ItemData ItemData => itemData;

        public void Configure(string id, ItemData data)
        {
            saveId = id;
            itemData = data;
        }

        public bool CanInteract(PlayerContext context)
        {
            return !_collected && itemData != null;
        }

        public string GetInteractPrompt(PlayerContext context)
        {
            return itemData != null
                ? InputDevicePrompt.FormatInteract($"Pick up {itemData.displayName}")
                : InputDevicePrompt.FormatInteract("Pick up");
        }

        public void Interact(PlayerContext context)
        {
            if (_collected || context == null || context.Inventory == null || itemData == null) return;

            if (context.Inventory.AddItem(itemData))
            {
                _collected = true;
                GameManager.Instance?.RegisterPickupCollected(saveId);
                HorrorAudioManager.Instance?.PlayPickup();
                GameManager.Instance?.ShowToast($"Picked up {itemData.displayName}");
                SetCollectedVisual(true);
            }
        }

        public void SetCollectedVisual(bool collected)
        {
            _collected = collected;
            gameObject.SetActive(!collected);
        }
    }
}
