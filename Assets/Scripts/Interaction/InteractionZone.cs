using System;
using Actors;
using UnityEngine;

namespace Interaction
{
    [RequireComponent(typeof(Collider))]
    public class InteractionZone : MonoBehaviour
    {
        private IInteractable _interactable;
        private IConditionalInteractable _conditional;
        private IInteractor _interactor;
        private int _playerCollidersInside;

        private bool IsAvailable => _conditional == null || _conditional.IsAvailable;

        private void Awake()
        {
            _interactable = GetComponent<IInteractable>();
            _conditional = _interactable as IConditionalInteractable;

            if (!Array.Exists(GetComponents<Collider>(), candidate => candidate.isTrigger))
                Debug.LogWarning($"{nameof(InteractionZone)} on '{name}' has no trigger collider: " +
                                 "the player will never reach it. Tick 'Is Trigger' on a collider here.", this);

            if (_interactable != null) return;

            Debug.LogError($"{nameof(InteractionZone)} on '{name}' has no {nameof(IInteractable)} to offer.", this);
            enabled = false;
        }

        private void OnEnable()
        {
            if (_conditional != null) _conditional.OnAvailabilityChanged += Refresh;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!enabled) return;

            var player = other.GetComponentInParent<Player>();
            if (player == null) return;

            _playerCollidersInside++;
            _interactor = player.Interactor;
            Refresh();
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<Player>() == null) return;

            _playerCollidersInside--;
            if (_playerCollidersInside <= 0) Release();
        }

        private void OnDisable()
        {
            if (_conditional != null) _conditional.OnAvailabilityChanged -= Refresh;
            Release();
        }

        private void Refresh()
        {
            if (_interactor == null) return;

            if (IsAvailable) _interactor.Offer(_interactable);
            else _interactor.Withdraw(_interactable);
        }

        private void Release()
        {
            _playerCollidersInside = 0;
            if (_interactor == null) return;

            _interactor.Withdraw(_interactable);
            _interactor = null;
        }
    }
}
