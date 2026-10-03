using System;
using Combat.Weapons;
using Commands;

namespace Inventory
{
    public interface IEquipment
    {
        event Action<IGun> OnActiveGunChanged;

        IGun ActiveGun { get; }
        int ReserveAmmo { get; }
        ICommand AttackCommand { get; }
        ICommand ReloadCommand { get; }

        void ReloadWeapon();
    }
}
