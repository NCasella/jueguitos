using System.Collections.Generic;
using Core;
using Inventory.Items;
using UnityEngine;

namespace Inventory
{
    public class PlayerInventory
    {
        private readonly GameMode _mode;
        private readonly List<InventorySlot> _slots;

        public PlayerInventory(GameMode mode, int capacity)
        {
            _mode = mode;
            _slots = new List<InventorySlot>(capacity);
            for (int i = 0; i < capacity; i++) _slots.Add(new InventorySlot());
        }

        public IReadOnlyList<InventorySlot> Slots => _slots;
        public int Capacity => _slots.Count;
        public int SelectedIndex { get; private set; }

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

        public void Select(int index)
        {
            SelectedIndex = ((index % Capacity) + Capacity) % Capacity;
            Raise();
        }

        public void UseSelected()
        {
            var slot = _slots[SelectedIndex];
            if (slot.IsEmpty) return;

            slot.Definition.Use();
            if (slot.Definition.ConsumeOnUse) slot.RemoveOne();
            Raise();
        }

        private void Raise() => ActionsManager.instance?.ActionInventoryChanged(_mode, this);
    }
}
