using System.Collections.Generic;
using Combat.Weapons;
using Commands;
using Core;
using Inventory.Items;
using UnityEngine;

namespace Inventory
{
    public class Equipment : MonoBehaviour, IEquipment
    {
        [SerializeField] private Transform _socket;

        private readonly Dictionary<WeaponItem, Gun> _instances = new();

        private WeaponItem _activeWeapon;

        public IGun ActiveGun { get; private set; }
        public ICommand AttackCommand { get; private set; }
        public ICommand ReloadCommand { get; private set; }

        private void Start()
        {
            ActionsManager.instance.OnInventoryChanged += HandleInventoryChanged;
            ReloadCommand = new CmdReload(this);

            var bag = InventoryManager.instance.GetBag(GameMode.THIRD_PERSON);
            Preload(bag);
            HandleInventoryChanged(GameMode.THIRD_PERSON, bag);
        }

        private void OnDestroy()
        {
            if (ActionsManager.instance != null)
                ActionsManager.instance.OnInventoryChanged -= HandleInventoryChanged;
        }

        private void Preload(PlayerInventory bag)
        {
            foreach (var slot in bag.Slots)
                if (!slot.IsEmpty && slot.Definition is WeaponItem weapon) GetOrCreate(weapon);
        }

        private Gun GetOrCreate(WeaponItem weapon)
        {
            if (_instances.TryGetValue(weapon, out var existing)) return existing;
            if (weapon.GunPrefab == null) return null;

            var gun = Instantiate(weapon.GunPrefab);
            gun.SnapToSocket(_socket);
            gun.Unequip();
            _instances[weapon] = gun;
            return gun;
        }

        private void Equip(WeaponItem weapon)
        {
            var gun = GetOrCreate(weapon);
            if (gun == null || ActiveGun == gun) return;

            Holster();
            gun.Equip();
            ActiveGun = gun;
            _activeWeapon = weapon;
            AttackCommand = new CmdAttack(gun);
        }

        private void Holster()
        {
            if (ActiveGun == null) return;
            ActiveGun.Unequip();
            ActiveGun = null;
            _activeWeapon = null;
            AttackCommand = null;
        }

        public void ReloadWeapon()
        {
            if (ActiveGun == null || _activeWeapon == null || _activeWeapon.Ammo == null) return;

            var bag = InventoryManager.instance.GetBag(GameMode.THIRD_PERSON);
            int available = bag.CountOf(_activeWeapon.Ammo);
            if (available <= 0) return;

            int used = ActiveGun.Reload(available);
            if (used > 0) bag.Consume(_activeWeapon.Ammo, used);
        }

        private void HandleInventoryChanged(GameMode mode, PlayerInventory inventory)
        {
            if (mode != GameMode.THIRD_PERSON) return;

            var slot = inventory.Slots[inventory.SelectedIndex];
            if (!slot.IsEmpty && slot.Definition is WeaponItem weapon) Equip(weapon);
            else Holster();
        }
    }
}
