using Combat.Weapons;

namespace Inventory.Items
{
    public interface IEquippableItem
    {
        Gun GunPrefab { get; }
        AmmoItem Ammo { get; }
    }
}
