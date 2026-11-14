using System;
using System.Collections.Generic;
using Inventory.Items;
using UnityEngine;

namespace Inventory
{
    [RequireComponent(typeof(WorldInventory))]
    public class Equipment : MonoBehaviour, IEquipment
    {
        [SerializeField] private Transform _socket;

        private readonly Dictionary<Equippable, HeldObject> _instances = new();

        private IInventory _bag;
        private HeldObject _held;

        public event Action OnChanged;

        public Equippable Equipped { get; private set; }
        public IHeldObject Held => _held;

        public bool IsAiming => _held != null && _held.IsAiming;

        public int Supply =>
            Equipped != null && Equipped.Supply != null ? _bag.CountOf(Equipped.Supply) : 0;

        private void Awake()
        {
            if (_socket == null)
            {
                Debug.LogError($"{nameof(Equipment)} on '{name}' needs a socket.", this);
                enabled = false;
                return;
            }

            _bag = GetComponent<IInventoryProvider>().Inventory;
            _bag.OnChanged += Reconcile;
        }

        private void OnEnable()
        {
            Reconcile();
            if (_held != null) _held.SetHeld(true);
        }

        private void OnDisable()
        {
            if (_held != null) _held.SetHeld(false);
        }

        private void OnDestroy()
        {
            if (_bag != null) _bag.OnChanged -= Reconcile;
        }

        public void Equip(Equippable item)
        {
            if (_bag == null || item == null || item == Equipped || item.Held == null) return;
            if (_bag.CountOf(item) == 0) return;

            if (Equipped != null) PutAway();
            Hold(item);
            RaiseChanged();
        }

        public void SetAiming(bool isAiming)
        {
            if (_held != null) _held.SetAiming(isAiming);
        }

        public void PrimaryAction()
        {
            if (!IsAiming) return;

            bool spentItself = _held.PrimaryAction();
            if (spentItself) _bag.Consume(Equipped, 1);
        }

        public void Reload()
        {
            if (_held is not IReloadable reloadable || Equipped.Supply == null) return;

            int loaded = reloadable.Reload(Supply);
            if (loaded > 0) _bag.Consume(Equipped.Supply, loaded);
        }

        private void Reconcile()
        {
            if (Equipped != null && _bag.CountOf(Equipped) == 0) PutAway();
            if (Equipped == null) Hold(FirstEquippable());
            RaiseChanged();
        }

        private void Hold(Equippable item)
        {
            if (item == null) return;

            Equipped = item;
            _held = InstanceOf(item);
            _held.OnChanged += RaiseChanged;
            _held.SetHeld(isActiveAndEnabled);
        }

        private void PutAway()
        {
            _held.OnChanged -= RaiseChanged;
            _held.SetHeld(false);
            _held = null;
            Equipped = null;
        }

        private HeldObject InstanceOf(Equippable item)
        {
            if (_instances.TryGetValue(item, out var existing)) return existing;

            var held = item.Held.TakeInHand(_socket, transform);
            _instances[item] = held;
            return held;
        }

        private Equippable FirstEquippable()
        {
            foreach (var slot in _bag.Slots)
                if (!slot.IsEmpty && slot.Definition is Equippable item && item.Held != null) return item;

            return null;
        }

        private void RaiseChanged() => OnChanged?.Invoke();
    }
}
