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
            var provider = GetComponentInParent<IInventoryProvider>();
            if (provider?.Inventory == null || !provider.Inventory.TryAdd(_item)) return;

            AudioManager.instance.Play(_item.PickUpSound, transform.position);
            Destroy(gameObject);
        }
    }
}
