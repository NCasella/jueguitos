using System;
using Core;
using Interaction;
using Objectives;
using UnityEngine;

namespace Narration
{
    [RequireComponent(typeof(InteractionZone))]
    public class Remark : MonoBehaviour, IConditionalInteractable
    {
        [SerializeField, TextArea] private string _message;
        [Tooltip("Opcional: el comentario deja de ofrecerse cuando se completa este objetivo.")]
        [SerializeField] private GameObject _resolvedBy;
        [Tooltip("Opcional: mientras este interactuable este disponible, el comentario se hace a un lado.")]
        [SerializeField] private GameObject _yieldsTo;

        private IObjective _resolution;
        private IConditionalInteractable _preferred;

        public event Action OnAvailabilityChanged;

        public bool IsAvailable => !IsResolved && !IsYielding;

        private bool IsResolved => _resolution != null && _resolution.IsCompleted;
        private bool IsYielding => _preferred != null && _preferred.IsAvailable;

        private void Awake()
        {
            if (_resolvedBy != null)
            {
                _resolution = _resolvedBy.GetComponent<IObjective>();
                if (_resolution == null)
                    Debug.LogError($"{nameof(Remark)} on '{name}' needs an {nameof(IObjective)} on '{nameof(_resolvedBy)}'.", this);
                else
                    _resolution.OnCompleted += NotifyAvailabilityChanged;
            }

            if (_yieldsTo != null)
            {
                _preferred = _yieldsTo.GetComponent<IConditionalInteractable>();
                if (_preferred == null)
                    Debug.LogError($"{nameof(Remark)} on '{name}' needs an {nameof(IConditionalInteractable)} on '{nameof(_yieldsTo)}'.", this);
                else
                    _preferred.OnAvailabilityChanged += NotifyAvailabilityChanged;
            }
        }

        private void OnDestroy()
        {
            if (_resolution != null) _resolution.OnCompleted -= NotifyAvailabilityChanged;
            if (_preferred != null) _preferred.OnAvailabilityChanged -= NotifyAvailabilityChanged;
        }

        public void Interact() => ActionsManager.instance.ActionMessageRequested(_message);

        private void NotifyAvailabilityChanged() => OnAvailabilityChanged?.Invoke();
    }
}
