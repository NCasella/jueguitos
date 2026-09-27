using UnityEngine;

namespace Inventory.Items
{
    public interface IInteractable
    {
        void Interact(Collider collider);
        
    }
}