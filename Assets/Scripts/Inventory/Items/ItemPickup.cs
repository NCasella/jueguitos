using Actors;
using Inventory;
using UnityEngine;

namespace Inventory.Items
{
    [RequireComponent(typeof(Collider))]
    public class ItemPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private Item _definition;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<Player>() == null) return;
            Interact(other);
        }

        public void Interact(Collider collider)
        {
            if (InventoryManager.instance.Collect(_definition)) Destroy(gameObject);
        }
    }
}
