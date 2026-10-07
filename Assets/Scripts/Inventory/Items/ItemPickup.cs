using Audio;
using Interaction;
using UnityEngine;

namespace Inventory.Items
{
    [RequireComponent(typeof(InteractionZone))]
    public class ItemPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private Item _definition;
        [SerializeField, Min(1)] private int _amount = 1;

        public void Interact()
        {
            var provider = GetComponentInParent<IInventoryProvider>();
            if (provider?.Inventory == null || !provider.Inventory.TryAdd(_definition, _amount)) return;

            AudioManager.instance.Play(_definition.PickUpSound, transform.position);
            Destroy(gameObject);
        }
    }
}
