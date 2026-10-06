using System;
using Audio;
using Core;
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

        public bool IsSolved { get; private set; }
        public bool IsAvailable => !IsSolved && InventoryManager.instance.Holds(_accepts);

        private void Start()
        {
            if (_placedVisual != null) _placedVisual.SetActive(false);
            ActionsManager.instance.OnInventoryChanged += HandleInventoryChanged;
        }

        private void OnDestroy()
        {
            if (ActionsManager.instance != null)
                ActionsManager.instance.OnInventoryChanged -= HandleInventoryChanged;
        }

        public void Interact()
        {
            if (IsSolved || !InventoryManager.instance.TrySpend(_accepts)) return;

            IsSolved = true;
            if (_placedVisual != null) _placedVisual.SetActive(true);
            AudioManager.instance.Play(_placeSound, transform.position);

            OnSolved?.Invoke();
            OnAvailabilityChanged?.Invoke();
        }

        private void HandleInventoryChanged(GameMode mode, PlayerInventory inventory)
        {
            if (mode == _accepts.Scope) OnAvailabilityChanged?.Invoke();
        }
    }
}
