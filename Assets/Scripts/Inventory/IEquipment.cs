using Combat.Weapons;
using Commands;

namespace Inventory
{
    public interface IEquipment
    {
        IGun ActiveGun { get; }
        ICommand AttackCommand { get; }
        ICommand ReloadCommand { get; }

        void ReloadWeapon();
    }
}
