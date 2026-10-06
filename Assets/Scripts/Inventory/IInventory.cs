using System;
using System.Collections.Generic;
using Inventory.Items;

namespace Inventory
{
    public interface IInventory
    {
        event Action OnChanged;

        IReadOnlyList<InventorySlot> Slots { get; }
        int Capacity { get; }

        bool TryAdd(Item definition, int amount = 1);
        int CountOf(Item definition);
        void Consume(Item definition, int amount);
    }
}
