using Audio;
using Interaction;
using UnityEngine;

namespace Inventory.Items
{
    public class KeyItemPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private KeyItem _item;

        public void Interact()
        {
            if (!InventoryManager.instance.Collect(_item)) return;

            AudioManager.instance.Play(_item.PickUpSound, transform.position);
            Destroy(gameObject);
        }
    }
}
