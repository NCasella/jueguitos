using Combat.Weapons;
using UnityEngine;

namespace Inventory.Items
{
    [CreateAssetMenu(menuName = "Items/Weapon")]
    public class WeaponItem : Item
    {
        [SerializeField] private Gun _gunPrefab;
        public Gun GunPrefab => _gunPrefab;

        [SerializeField] private AmmoItem _ammo;
        public AmmoItem Ammo => _ammo;

        public override bool ConsumeOnUse => false;

        public override void Use() { }
    }
}
