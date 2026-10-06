using System;
using Audio;
using Interaction;
using Inventory;
using Inventory.Items;
using UnityEngine;

namespace Puzzles
{
    public class KeyItemReceptacle : MonoBehaviour, IConditionalInteractable, IPuzzle
    {
        [SerializeField] private KeyItem _accepts;
        [SerializeField] private GameObject _placedVisual;
        [SerializeField] private SoundEvent _placeSound;

        public event Action OnAvailabilityChanged;
        public event Action OnSolved;

        private IInventory _inventory;

        public bool IsSolved { get; private set; }
        public bool IsAvailable => !IsSolved && _inventory != null && _inventory.CountOf(_accepts) > 0;

        private void Start()
        {
            if (_placedVisual != null) _placedVisual.SetActive(false);

            _inventory = GetComponentInParent<IInventoryProvider>()?.Inventory;
            if (_inventory != null) _inventory.OnChanged += HandleInventoryChanged;
        }

        private void OnDestroy()
        {
            if (_inventory != null) _inventory.OnChanged -= HandleInventoryChanged;
        }

        public void Interact()
        {
            if (IsSolved || _inventory == null || _inventory.CountOf(_accepts) <= 0) return;

            _inventory.Consume(_accepts, 1);

            IsSolved = true;
            if (_placedVisual != null) _placedVisual.SetActive(true);
            AudioManager.instance.Play(_placeSound, transform.position);

            OnSolved?.Invoke();
            OnAvailabilityChanged?.Invoke();
        }

        private void HandleInventoryChanged() => OnAvailabilityChanged?.Invoke();
    }
}
