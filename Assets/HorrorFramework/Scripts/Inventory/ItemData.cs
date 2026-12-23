using UnityEngine;

namespace HorrorFramework.Inventory
{
    public enum ItemType
    {
        Fuse,
        Battery,
        Medkit,
        Key,
        Misc
    }

    [CreateAssetMenu(fileName = "NewItemData", menuName = "Horror Game/Item Data")]
    public class ItemData : ScriptableObject
    {
        public string itemId = "item_default";
        public string displayName = "Item";
        [TextArea(2, 4)] public string description = "A useful item.";
        public ItemType itemType = ItemType.Misc;
        public float effectValue = 50f;
        public Color badgeColor = new Color(0.75f, 0.75f, 0.75f, 1f);
        public string shortCode = "ITM";
    }
}
