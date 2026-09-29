using UnityEngine;

namespace Inventory.Items
{
    [CreateAssetMenu(menuName = "Items/Ammo")]
    public class AmmoItem : Item
    {
        public override bool ConsumeOnUse => false;

        public override void Use() { }
    }
}
