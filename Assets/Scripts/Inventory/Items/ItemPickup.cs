using Actors;
using Audio;
using Inventory;
using UnityEngine;

namespace Inventory.Items
{
    [RequireComponent(typeof(Collider))]
    public class ItemPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private Item _definition;
        [SerializeField, Min(1)] private int _amount = 1;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<Player>() == null) return;
            Interact(other);
        }

        public void Interact(Collider collider)
        {
            if (InventoryManager.instance.Collect(_definition, _amount))
            {
                AudioManager.instance.Play(_definition.PickUpSound, transform.position);
                Destroy(gameObject);
            }
        }
    }
}
