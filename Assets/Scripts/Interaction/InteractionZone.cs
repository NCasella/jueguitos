using Actors;
using UnityEngine;

namespace Interaction
{
    [RequireComponent(typeof(Collider))]
    public class InteractionZone : MonoBehaviour
    {
        private IInteractable _interactable;
        private IInteractor _interactor;
        private int _playerCollidersInside;

        private void Awake()
        {
            _interactable = GetComponent<IInteractable>();
            if (_interactable != null) return;

            Debug.LogError($"{nameof(InteractionZone)} on '{name}' has no {nameof(IInteractable)} to offer.", this);
            enabled = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!enabled) return;

            var player = other.GetComponentInParent<Player>();
            if (player == null) return;

            _playerCollidersInside++;
            _interactor = player.Interactor;
            _interactor.Offer(_interactable);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<Player>() == null) return;

            _playerCollidersInside--;
            if (_playerCollidersInside <= 0) Release();
        }

        private void OnDisable() => Release();

        private void Release()
        {
            _playerCollidersInside = 0;
            if (_interactor == null) return;

            _interactor.Withdraw(_interactable);
            _interactor = null;
        }
    }
}
