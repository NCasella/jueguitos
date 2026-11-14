using System;
using Inventory.Items;

namespace Inventory
{
    public interface IEquipment
    {
        event Action OnChanged;

        Equippable Equipped { get; }
        IHeldObject Held { get; }
        int Supply { get; }
        bool IsAiming { get; }

        void Equip(Equippable item);
        void SetAiming(bool isAiming);
        void PrimaryAction();
        void Reload();
    }
}
