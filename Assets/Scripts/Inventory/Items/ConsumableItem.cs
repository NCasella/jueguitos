using Life;
using UnityEngine;

namespace Inventory.Items
{
    [CreateAssetMenu(menuName = "Items/Consumable")]
    public class ConsumableItem : Item
    {
        private const string Label = "Use";

        [SerializeField, Min(1)] private int _lifeRecovery = 25;
        public int LifeRecovery => _lifeRecovery;

        public override string UseLabel => Label;

        public override bool Use(IDamageable user, IEquipment hand)
        {
            if (user == null || user.Life >= user.MaxLife) return false;
            user.ApplyLifeRecovery(_lifeRecovery);
            return true;
        }
    }
}
