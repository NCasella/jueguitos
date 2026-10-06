using System.Collections.Generic;
using Core;
using Inventory.Items;
using UnityEngine;

namespace Inventory
{
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager instance;

        [SerializeField] private int _thirdPersonCapacity = 8;
        [SerializeField] private int _firstPersonCapacity = 8;
        [SerializeField] private Item[] _thirdPersonStartingItems;
        [SerializeField] private Item[] _firstPersonStartingItems;

        private Dictionary<GameMode, PlayerInventory> _bags;

        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;

            _bags = new Dictionary<GameMode, PlayerInventory>
            {
                { GameMode.THIRD_PERSON, new PlayerInventory(GameMode.THIRD_PERSON, _thirdPersonCapacity) },
                { GameMode.FIRST_PERSON, new PlayerInventory(GameMode.FIRST_PERSON, _firstPersonCapacity) }
            };

            Seed(GameMode.THIRD_PERSON, _thirdPersonStartingItems);
            Seed(GameMode.FIRST_PERSON, _firstPersonStartingItems);
        }

        private void Seed(GameMode mode, Item[] items)
        {
            if (items == null) return;
            foreach (var item in items) _bags[mode].TryAdd(item);
        }

        public PlayerInventory GetBag(GameMode mode) => _bags[mode];

        public bool Collect(Item definition, int amount = 1)
        {
            if (definition.AutoUseOnPickup)
            {
                definition.Use();
                return true;
            }

            return _bags[definition.Scope].TryAdd(definition, amount);
        }

        public bool Holds(Item definition) => _bags[definition.Scope].CountOf(definition) > 0;

        public bool TrySpend(Item definition)
        {
            if (!Holds(definition)) return false;

            _bags[definition.Scope].Consume(definition, 1);
            return true;
        }
    }
}
