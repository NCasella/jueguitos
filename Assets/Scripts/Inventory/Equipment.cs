using System;
using System.Collections.Generic;
using Combat.Weapons;
using Commands;
using Core;
using Gamemodes;
using Inventory.Items;
using UnityEngine;

namespace Inventory
{
    public class Equipment : ModeBehaviour, IEquipment
    {
        [SerializeField] private Transform _socket;

        private readonly Dictionary<WeaponItem, Gun> _instances = new();

        private WeaponItem _activeWeapon;

        public event Action<IGun> OnActiveGunChanged;

        public IGun ActiveGun { get; private set; }
        public ICommand AttackCommand { get; private set; }
        public ICommand ReloadCommand { get; private set; }

        public int ReserveAmmo =>
            _activeWeapon != null && _activeWeapon.Ammo != null ? Bag.CountOf(_activeWeapon.Ammo) : 0;

        private PlayerInventory Bag => InventoryManager.instance.GetBag(ActiveMode);

        protected override void Start()
        {
            ActionsManager.instance.OnInventoryChanged += HandleInventoryChanged;
            ReloadCommand = new CmdReload(this);
            Preload(Bag);

            base.Start();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (ActionsManager.instance != null)
                ActionsManager.instance.OnInventoryChanged -= HandleInventoryChanged;
        }

        protected override void OnModeApplied(bool isActive)
        {
            if (isActive) EquipSelected(Bag);
            else Holster();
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
            OnActiveGunChanged?.Invoke(ActiveGun);
        }

        private void Holster()
        {
            if (ActiveGun == null) return;
            ActiveGun.Unequip();
            ActiveGun = null;
            _activeWeapon = null;
            AttackCommand = null;
            OnActiveGunChanged?.Invoke(null);
        }

        public void ReloadWeapon()
        {
            if (ActiveGun == null) return;

            int used = ActiveGun.Reload(ReserveAmmo);
            if (used > 0) Bag.Consume(_activeWeapon.Ammo, used);
        }

        private void HandleInventoryChanged(GameMode mode, PlayerInventory inventory)
        {
            if (mode == ActiveMode && IsActive) EquipSelected(inventory);
        }

        private void EquipSelected(PlayerInventory inventory)
        {
            var slot = inventory.Slots[inventory.SelectedIndex];
            if (!slot.IsEmpty && slot.Definition is WeaponItem weapon) Equip(weapon);
            else Holster();
        }
    }
}
