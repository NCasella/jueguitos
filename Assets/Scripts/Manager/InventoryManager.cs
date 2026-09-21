using System.Collections.Generic;
using Items;
using UnityEngine;

namespace Manager
{
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager instance;

        [SerializeField] private int _thirdPersonCapacity = 8;
        [SerializeField] private int _firstPersonCapacity = 8;
        [SerializeField] private Item[] _thirdPersonStartingItems;
        [SerializeField] private Item[] _firstPersonStartingItems;

        private Dictionary<GameMode, Inventory> _bags;

        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;

            _bags = new Dictionary<GameMode, Inventory>
            {
                { GameMode.THIRD_PERSON, new Inventory(GameMode.THIRD_PERSON, _thirdPersonCapacity) },
                { GameMode.FIRST_PERSON, new Inventory(GameMode.FIRST_PERSON, _firstPersonCapacity) }
            };

            Seed(GameMode.THIRD_PERSON, _thirdPersonStartingItems);
            Seed(GameMode.FIRST_PERSON, _firstPersonStartingItems);
        }

        private void Seed(GameMode mode, Item[] items)
        {
            if (items == null) return;
            foreach (var item in items) _bags[mode].TryAdd(item);
        }

        public Inventory GetBag(GameMode mode) => _bags[mode];

        public bool Collect(Item definition)
        {
            if (definition.AutoUseOnPickup)
            {
                definition.Use();
                return true;
            }

            return _bags[definition.Scope].TryAdd(definition);
        }
    }
}
