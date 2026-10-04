using System;
using System.Collections.Generic;

namespace Interaction
{
    public class Interactor : IInteractor
    {
        private readonly List<IInteractable> _inReach = new List<IInteractable>();

        public event Action OnTargetChanged;

        public bool HasTarget => _inReach.Count > 0;

        public void Offer(IInteractable interactable)
        {
            if (_inReach.Contains(interactable)) return;

            _inReach.Add(interactable);
            OnTargetChanged?.Invoke();
        }

        public void Withdraw(IInteractable interactable)
        {
            if (_inReach.Remove(interactable)) OnTargetChanged?.Invoke();
        }

        public void Interact()
        {
            if (!HasTarget) return;
            _inReach[_inReach.Count - 1].Interact();
        }
    }
}
