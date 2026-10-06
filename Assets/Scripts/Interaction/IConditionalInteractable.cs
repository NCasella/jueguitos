using System;

namespace Interaction
{
    public interface IConditionalInteractable : IInteractable
    {
        event Action OnAvailabilityChanged;

        bool IsAvailable { get; }
    }
}
