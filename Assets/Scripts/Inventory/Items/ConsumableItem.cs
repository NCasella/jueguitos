using Life;
using UnityEngine;

namespace Inventory.Items
{
    [CreateAssetMenu(menuName = "Items/Consumable")]
    public class ConsumableItem : Item, IUsableItem
    {
        [SerializeField, Min(1)] private int _lifeRecovery = 25;
        public int LifeRecovery => _lifeRecovery;

        public bool Use(IDamageable life)
        {
            if (life == null || life.Life >= life.MaxLife) return false;
            life.ApplyLifeRecovery(_lifeRecovery);
            return true;
        }
    }
}
