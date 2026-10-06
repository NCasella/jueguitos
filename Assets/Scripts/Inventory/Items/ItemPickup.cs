using Actors;
using Audio;
using UnityEngine;

namespace Inventory.Items
{
    [RequireComponent(typeof(Collider))]
    public class ItemPickup : MonoBehaviour
    {
        [SerializeField] private Item _definition;
        [SerializeField, Min(1)] private int _amount = 1;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<Player>() == null) return;

            var provider = GetComponentInParent<IInventoryProvider>();
            if (provider?.Inventory == null) return;
            if (!provider.Inventory.TryAdd(_definition, _amount)) return;

            AudioManager.instance.Play(_definition.PickUpSound, transform.position);
            Destroy(gameObject);
        }
    }
}
