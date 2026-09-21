using UnityEngine;

namespace Items
{
    [CreateAssetMenu(menuName = "Items/Weapon")]
    public class WeaponItem : Item
    {
        public override bool ConsumeOnUse => false;

        public override void Use() { }
    }
}
