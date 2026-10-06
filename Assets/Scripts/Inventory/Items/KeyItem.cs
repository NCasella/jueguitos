using UnityEngine;

namespace Inventory.Items
{
    [CreateAssetMenu(menuName = "Items/Key Item")]
    public class KeyItem : Item
    {
        public override bool ConsumeOnUse => false;

        public override void Use() { }
    }
}
