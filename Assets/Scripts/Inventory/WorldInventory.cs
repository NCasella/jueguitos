using Inventory.Items;
using UnityEngine;

namespace Inventory
{
    public class WorldInventory : MonoBehaviour, IInventoryProvider
    {
        [SerializeField, Min(1)] private int _capacity = 8;
        [SerializeField] private Item[] _startingItems;

        private SlotInventory _inventory;

        public IInventory Inventory
        {
            get
            {
                if (_inventory == null)
                {
                    _inventory = new SlotInventory(_capacity);
                    Seed();
                }
                return _inventory;
            }
        }

        private void Seed()
        {
            if (_startingItems == null) return;
            foreach (var item in _startingItems)
                if (item != null) _inventory.TryAdd(item);
        }
    }
}
