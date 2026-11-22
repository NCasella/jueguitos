using System;
using Interaction;
using UnityEngine;

namespace Doors
{
    [RequireComponent(typeof(InteractionZone))]
    public class OpenOnInteract : MonoBehaviour, IConditionalInteractable
    {
        private IOpenable _openable;

        public event Action OnAvailabilityChanged;

        public bool IsAvailable => _openable != null && !_openable.IsOpen;

        private void Awake()
        {
            _openable = GetComponent<IOpenable>();
            if (_openable != null) return;

            Debug.LogError($"{nameof(OpenOnInteract)} on '{name}' needs an {nameof(IOpenable)} " +
                           $"({nameof(HingedDoor)} or {nameof(SlidingDrawer)}) on the same GameObject.", this);
            enabled = false;
        }

        public void Interact()
        {
            _openable.Open();
            OnAvailabilityChanged?.Invoke();
        }
    }
}
