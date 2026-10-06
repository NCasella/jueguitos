using System;
using System.Collections.Generic;
using Inventory.Items;
using UnityEngine;

namespace Inventory
{
    public class SlotInventory : IInventory
    {
        private readonly List<InventorySlot> _slots;

        public SlotInventory(int capacity)
        {
            _slots = new List<InventorySlot>(capacity);
            for (int i = 0; i < capacity; i++) _slots.Add(new InventorySlot());
        }

        public event Action OnChanged;

        public IReadOnlyList<InventorySlot> Slots => _slots;
        public int Capacity => _slots.Count;

        public bool TryAdd(Item definition, int amount = 1)
        {
            if (definition.Stackable)
            {
                foreach (var slot in _slots)
                {
                    if (!slot.IsEmpty && slot.Definition == definition)
                    {
                        slot.Add(amount);
                        Raise();
                        return true;
                    }
                }
            }

            foreach (var slot in _slots)
            {
                if (slot.IsEmpty)
                {
                    slot.Set(definition, amount);
                    Raise();
                    return true;
                }
            }

            return false;
        }

        public int CountOf(Item definition)
        {
            int total = 0;
            foreach (var slot in _slots)
                if (!slot.IsEmpty && slot.Definition == definition) total += slot.Count;
            return total;
        }

        public void Consume(Item definition, int amount)
        {
            foreach (var slot in _slots)
            {
                if (amount <= 0) break;
                if (slot.IsEmpty || slot.Definition != definition) continue;

                int taken = Mathf.Min(slot.Count, amount);
                slot.Remove(taken);
                amount -= taken;
            }

            Raise();
        }

        private void Raise() => OnChanged?.Invoke();
    }
}
