using Combat.Weapons;
using UnityEngine;

namespace Inventory.Items
{
    [CreateAssetMenu(menuName = "Items/Weapon")]
    public class WeaponItem : Item, IEquippableItem
    {
        [SerializeField] private Gun _gunPrefab;
        public Gun GunPrefab => _gunPrefab;

        [SerializeField] private AmmoItem _ammo;
        public AmmoItem Ammo => _ammo;

        public override GameObject PreviewModel =>
            base.PreviewModel != null ? base.PreviewModel
            : _gunPrefab != null ? _gunPrefab.gameObject
            : null;
    }
}
