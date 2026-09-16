using Strategy.Life;
using UnityEngine;

namespace Items
{
    public interface IInteractable
    {
        void Interact(Collider collider);
        
    }
}