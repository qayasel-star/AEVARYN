using UnityEngine;

namespace AEVARYN.Data
{
    public enum ItemCategory { Consumable, Material, Equipment, Quest, Currency, Crafting }
    public enum ItemRarity { Common, Uncommon, Rare, Epic, Legendary, Mythic }

    [CreateAssetMenu(menuName = "AEVARYN/Items/Item Definition", fileName = "Item_")]
    public sealed class ItemDefinition : ScriptableObject
    {
        [SerializeField] private string contentId;
        [SerializeField] private string displayName;
        [TextArea(2, 5)] [SerializeField] private string description;
        [SerializeField] private ItemCategory category;
        [SerializeField] private ItemRarity rarity;
        [SerializeField, Min(1)] private int maxStack = 1;
        [SerializeField, Min(0)] private int vendorValue;
        [SerializeField] private Sprite icon;
        [SerializeField] private GameObject worldPrefab;

        public string ContentId => contentId;
        public string DisplayName => displayName;
        public string Description => description;
        public ItemCategory Category => category;
        public ItemRarity Rarity => rarity;
        public int MaxStack => Mathf.Max(1, maxStack);
        public int VendorValue => Mathf.Max(0, vendorValue);
        public Sprite Icon => icon;
        public GameObject WorldPrefab => worldPrefab;

#if UNITY_EDITOR
        private void OnValidate()
        {
            maxStack = Mathf.Max(1, maxStack);
            vendorValue = Mathf.Max(0, vendorValue);
        }
#endif
    }
}
