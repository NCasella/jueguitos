using UnityEngine;

namespace Inventory
{
    public class InventoryScreenToggle : MonoBehaviour
    {
        [SerializeField] private InventoryScreen _screen;
        [SerializeField] private KeyCode _toggle = KeyCode.Tab;

        private void Update()
        {
            if (Input.GetKeyDown(_toggle)) _screen.Toggle();
        }
    }
}
