using Gamemodes;
using UnityEngine;

namespace Inventory
{
    public class FirstPersonInventoryView : ModeBehaviour
    {
        [SerializeField] private GameObject _root;

        protected override void OnModeApplied(bool isActive)
        {
            if (_root != null) _root.SetActive(isActive);
        }
    }
}
