using System.Collections.Generic;
using Items;
using Strategy.Commands;
using UnityEngine;

namespace Manager
{
    public class Equipment : MonoBehaviour
    {
        public static Equipment instance;

        [SerializeField] private Gun[] _guns;

        private Dictionary<WeaponItem, Gun> _map;

        public Gun ActiveGun { get; private set; }
        public CmdAttack AttackCommand { get; private set; }
        public CmdReload ReloadCommand { get; private set; }

        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;

            _map = new Dictionary<WeaponItem, Gun>();
            foreach (var gun in _guns)
                if (gun != null && gun.Item != null) _map[gun.Item] = gun;
        }

        private void Start()
        {
            ActionsManager.instance.OnInventoryChanged += HandleInventoryChanged;
            foreach (var gun in _map.Values) gun.Unequip();
            HandleInventoryChanged(GameMode.THIRD_PERSON, InventoryManager.instance.GetBag(GameMode.THIRD_PERSON));
        }

        private void OnDestroy()
        {
            if (ActionsManager.instance != null)
                ActionsManager.instance.OnInventoryChanged -= HandleInventoryChanged;
        }

        private void Equip(WeaponItem item)
        {
            if (!_map.TryGetValue(item, out var gun)) return;
            if (ActiveGun == gun) return;

            Holster();
            gun.Equip();
            ActiveGun = gun;
            AttackCommand = new CmdAttack(gun);
            ReloadCommand = new CmdReload(gun);
        }

        private void Holster()
        {
            if (ActiveGun == null) return;
            ActiveGun.Unequip();
            ActiveGun = null;
            AttackCommand = null;
            ReloadCommand = null;
        }

        private void HandleInventoryChanged(GameMode mode, Inventory inventory)
        {
            if (mode != GameMode.THIRD_PERSON) return;

            var slot = inventory.Slots[inventory.SelectedIndex];
            if (!slot.IsEmpty && slot.Definition is WeaponItem weapon) Equip(weapon);
            else Holster();
        }
    }
}
