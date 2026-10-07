using Combat.Throwing;
using UnityEngine;

namespace Inventory.Items
{
    [CreateAssetMenu(menuName = "Items/Throwable")]
    public class ThrowableItem : Item
    {
        [SerializeField] private ThrownProjectile _projectile;
        public ThrownProjectile Projectile => _projectile;

        public override GameObject PreviewModel =>
            base.PreviewModel != null ? base.PreviewModel
            : _projectile != null ? _projectile.gameObject
            : null;
    }
}
