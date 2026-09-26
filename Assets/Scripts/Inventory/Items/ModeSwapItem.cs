using Gamemodes;
using UnityEngine;

namespace Inventory.Items
{
    [CreateAssetMenu(menuName = "Items/Mode Swap")]
    public class ModeSwapItem : Item
    {
        public override void Use() => ModeManager.instance.Toggle();
    }
}
