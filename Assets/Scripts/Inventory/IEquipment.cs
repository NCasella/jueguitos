using System;
using Combat.Weapons;
using Commands;
using Inventory.Items;

namespace Inventory
{
    public interface IEquipment
    {
        event Action<IGun> OnActiveGunChanged;
        event Action OnReserveChanged;

        IGun ActiveGun { get; }
        int ReserveAmmo { get; }
        ICommand AttackCommand { get; }
        ICommand ReloadCommand { get; }

        void Equip(Item weapon);
        void ReloadWeapon();
    }
}
