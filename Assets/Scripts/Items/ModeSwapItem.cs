using Manager;
using UnityEngine;

namespace Items
{
    [CreateAssetMenu(menuName = "Items/Mode Swap")]
    public class ModeSwapItem : Item
    {
        public override void Use() => ModeManager.instance.Toggle();
    }
}
