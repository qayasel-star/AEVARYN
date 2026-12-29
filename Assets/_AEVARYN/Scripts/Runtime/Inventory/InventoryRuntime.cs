using System;
using System.Collections.Generic;
using AEVARYN.Data;

namespace AEVARYN.Inventory
{
    [Serializable]
    public sealed class InventoryStack
    {
        public string ItemId;
        public int Amount;
        public bool IsLocked;
        public bool IsFavorite;
    }

    public sealed class InventoryRuntime
    {
        public const int DefaultCapacity = 40;
        private readonly InventoryStack[] _slots;
        private readonly Func<string, ItemDefinition> _itemResolver;

        public event Action<int> SlotChanged;
        public int Capacity => _slots.Length;
        public IReadOnlyList<InventoryStack> Slots => _slots;

        public InventoryRuntime(Func<string, ItemDefinition> itemResolver, int capacity = DefaultCapacity)
        {
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            _itemResolver = itemResolver ?? throw new ArgumentNullException(nameof(itemResolver));
            _slots = new InventoryStack[capacity];
        }

        public int Count(string itemId)
        {
            int total = 0;
            foreach (var stack in _slots)
                if (stack != null && stack.ItemId == itemId) total += stack.Amount;
            return total;
        }

        public bool CanAdd(string itemId, int amount)
        {
            if (amount <= 0) return false;
            var definition = _itemResolver(itemId);
            if (definition == null) return false;

            int remaining = amount;
            for (int i = 0; i < _slots.Length; i++)
            {
                var stack = _slots[i];
                if (stack != null && !stack.IsLocked && stack.ItemId == itemId)
                    remaining -= Math.Max(0, definition.MaxStack - stack.Amount);
                if (remaining <= 0) return true;
            }

            for (int i = 0; i < _slots.Length; i++)
                if (_slots[i] == null) remaining -= definition.MaxStack;
            return remaining <= 0;
        }

        public bool TryAdd(string itemId, int amount)
        {
            if (!CanAdd(itemId, amount)) return false;
            var definition = _itemResolver(itemId);
            int remaining = amount;

            for (int i = 0; i < _slots.Length && remaining > 0; i++)
            {
                var stack = _slots[i];
                if (stack == null || stack.IsLocked || stack.ItemId != itemId) continue;
                int moved = Math.Min(remaining, definition.MaxStack - stack.Amount);
                stack.Amount += moved;
                remaining -= moved;
                SlotChanged?.Invoke(i);
            }

            for (int i = 0; i < _slots.Length && remaining > 0; i++)
            {
                if (_slots[i] != null) continue;
                int moved = Math.Min(remaining, definition.MaxStack);
                _slots[i] = new InventoryStack { ItemId = itemId, Amount = moved };
                remaining -= moved;
                SlotChanged?.Invoke(i);
            }
            return remaining == 0;
        }

        public bool TryRemove(string itemId, int amount)
        {
            if (amount <= 0 || CountRemovable(itemId) < amount) return false;
            int remaining = amount;
            for (int i = 0; i < _slots.Length && remaining > 0; i++)
            {
                var stack = _slots[i];
                if (stack == null || stack.IsLocked || stack.ItemId != itemId) continue;
                int removed = Math.Min(remaining, stack.Amount);
                stack.Amount -= removed;
                remaining -= removed;
                if (stack.Amount == 0) _slots[i] = null;
                SlotChanged?.Invoke(i);
            }
            return remaining == 0;
        }

        public bool TrySetProtection(int slot, bool locked, bool favorite)
        {
            if (!IsValidSlot(slot) || _slots[slot] == null) return false;
            _slots[slot].IsLocked = locked;
            _slots[slot].IsFavorite = favorite;
            SlotChanged?.Invoke(slot);
            return true;
        }

        public bool TryMove(int from, int to)
        {
            if (!IsValidSlot(from) || !IsValidSlot(to) || from == to) return false;
            if (_slots[from] == null || _slots[from].IsLocked) return false;

            var source = _slots[from];
            var target = _slots[to];
            if (target == null)
            {
                _slots[to] = source;
                _slots[from] = null;
            }
            else if (!target.IsLocked && target.ItemId == source.ItemId)
            {
                var definition = _itemResolver(source.ItemId);
                if (definition == null) return false;
                int moved = Math.Min(source.Amount, definition.MaxStack - target.Amount);
                if (moved <= 0) return false;
                target.Amount += moved;
                source.Amount -= moved;
                if (source.Amount == 0) _slots[from] = null;
            }
            else
            {
                if (target.IsLocked) return false;
                _slots[to] = source;
                _slots[from] = target;
            }
            SlotChanged?.Invoke(from);
            SlotChanged?.Invoke(to);
            return true;
        }

        public InventoryStack GetSlot(int index) =>
            IsValidSlot(index) ? _slots[index] : null;

        private int CountRemovable(string itemId)
        {
            int total = 0;
            foreach (var stack in _slots)
                if (stack != null && !stack.IsLocked && stack.ItemId == itemId) total += stack.Amount;
            return total;
        }

        private bool IsValidSlot(int index) => index >= 0 && index < _slots.Length;
    }
}
