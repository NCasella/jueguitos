using Inventory.Items;

namespace Inventory
{
    public class InventorySlot
    {
        public Item Definition { get; private set; }
        public int Count { get; private set; }

        public bool IsEmpty => Definition == null;

        public void Set(Item definition, int count)
        {
            Definition = definition;
            Count = count;
        }

        public void Add(int amount) => Count += amount;

        public void RemoveOne()
        {
            Count--;
            if (Count <= 0) Clear();
        }

        public void Remove(int amount)
        {
            Count -= amount;
            if (Count <= 0) Clear();
        }

        public void Clear()
        {
            Definition = null;
            Count = 0;
        }
    }
}
