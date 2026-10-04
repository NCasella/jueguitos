using System;

namespace Interaction
{
    public interface IInteractor
    {
        event Action OnTargetChanged;

        bool HasTarget { get; }
        void Offer(IInteractable interactable);
        void Withdraw(IInteractable interactable);
        void Interact();
    }
}
