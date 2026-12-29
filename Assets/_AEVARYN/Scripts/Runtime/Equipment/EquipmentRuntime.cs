using System;
using System.Collections.Generic;

namespace AEVARYN.Equipment
{
    public enum EquipmentSlot
    {
        Helmet, Shoulders, Chest, Gloves, Legs, Boots,
        Belt, Amulet, RingLeft, RingRight, MainHand, OffHand
    }

    [Serializable]
    public sealed class EquippedItem
    {
        public string ItemId;
        public EquipmentSlot Slot;
    }

    public sealed class EquipmentRuntime
    {
        private readonly Dictionary<EquipmentSlot, EquippedItem> _items =
            new Dictionary<EquipmentSlot, EquippedItem>();

        public event Action<EquipmentSlot> SlotChanged;

        public bool TryEquip(string itemId, EquipmentSlot slot, Func<string, bool> isCompatible)
        {
            if (string.IsNullOrWhiteSpace(itemId) || isCompatible == null) return false;
            if (!Enum.IsDefined(typeof(EquipmentSlot), slot) || !isCompatible(itemId)) return false;
            _items[slot] = new EquippedItem { ItemId = itemId, Slot = slot };
            SlotChanged?.Invoke(slot);
            return true;
        }

        public bool TryUnequip(EquipmentSlot slot)
        {
            if (!_items.Remove(slot)) return false;
            SlotChanged?.Invoke(slot);
            return true;
        }

        public EquippedItem Get(EquipmentSlot slot) =>
            _items.TryGetValue(slot, out var item) ? item : null;

        public IReadOnlyCollection<EquippedItem> GetAll() => _items.Values;
    }
}
