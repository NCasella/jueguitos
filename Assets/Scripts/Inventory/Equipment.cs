using System;
using System.Collections.Generic;
using Combat.Weapons;
using Commands;
using Gamemodes;
using Inventory.Items;
using UnityEngine;

namespace Inventory
{
    public class Equipment : ModeBehaviour, IEquipment
    {
        [SerializeField] private Transform _socket;
        [SerializeField] private WorldInventory _inventorySource;

        private readonly Dictionary<IEquippableItem, Gun> _instances = new();

        private IInventory _bag;
        private Item _activeWeapon;

        public event Action<IGun> OnActiveGunChanged;
        public event Action OnReserveChanged;

        public IGun ActiveGun { get; private set; }
        public ICommand AttackCommand { get; private set; }
        public ICommand ReloadCommand { get; private set; }

        public int ReserveAmmo =>
            _bag != null && _activeWeapon is IEquippableItem w && w.Ammo != null ? _bag.CountOf(w.Ammo) : 0;

        protected override void Start()
        {
            ReloadCommand = new CmdReload(this);
            _bag = _inventorySource != null ? _inventorySource.Inventory : null;

            if (_bag != null)
            {
                Preload();
                _bag.OnChanged += HandleBagChanged;
            }

            base.Start();

            if (IsActive) EquipFirstWeapon();
        }

        private void EquipFirstWeapon()
        {
            if (_bag == null) return;

            foreach (var slot in _bag.Slots)
                if (!slot.IsEmpty && slot.Definition is IEquippableItem)
                {
                    Equip(slot.Definition);
                    return;
                }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_bag != null) _bag.OnChanged -= HandleBagChanged;
        }

        protected override void OnModeApplied(bool isActive)
        {
            if (ActiveGun == null) return;
            if (isActive) ActiveGun.Equip();
            else ActiveGun.Unequip();
        }

        private void Preload()
        {
            foreach (var slot in _bag.Slots)
                if (!slot.IsEmpty && slot.Definition is IEquippableItem weapon) GetOrCreate(weapon);
        }

        private Gun GetOrCreate(IEquippableItem weapon)
        {
            if (_instances.TryGetValue(weapon, out var existing)) return existing;
            if (weapon.GunPrefab == null) return null;

            var gun = Instantiate(weapon.GunPrefab);
            gun.SnapToSocket(_socket);
            gun.Unequip();
            _instances[weapon] = gun;
            return gun;
        }

        public void Equip(Item weapon)
        {
            if (!IsActive || weapon is not IEquippableItem equippable) return;

            var gun = GetOrCreate(equippable);
            if (gun == null || ActiveGun == gun) return;

            if (ActiveGun != null) ActiveGun.Unequip();

            gun.Equip();
            ActiveGun = gun;
            _activeWeapon = weapon;
            AttackCommand = new CmdAttack(gun);
            OnActiveGunChanged?.Invoke(ActiveGun);
            OnReserveChanged?.Invoke();
        }

        private void Holster()
        {
            if (ActiveGun == null) return;

            ActiveGun.Unequip();
            ActiveGun = null;
            _activeWeapon = null;
            AttackCommand = null;

            OnActiveGunChanged?.Invoke(null);
            OnReserveChanged?.Invoke();
        }

        public void ReloadWeapon()
        {
            if (ActiveGun == null || _activeWeapon is not IEquippableItem w || w.Ammo == null) return;

            int used = ActiveGun.Reload(ReserveAmmo);
            if (used > 0)
            {
                _bag.Consume(w.Ammo, used);
                OnReserveChanged?.Invoke();
            }
        }

        private void HandleBagChanged()
        {
            if (_activeWeapon != null && _bag.CountOf(_activeWeapon) == 0) Holster();
            OnReserveChanged?.Invoke();
        }
    }
}
