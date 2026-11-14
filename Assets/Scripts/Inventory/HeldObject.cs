using System;
using UnityEngine;

namespace Inventory
{
    public abstract class HeldObject : MonoBehaviour, IHeldObject
    {
        [Header("AGARRE")]
        [Tooltip("Punto por donde la mano toma el objeto. Se alinea contra el socket de la mano.")]
        [SerializeField] private Transform _grip;

        public event Action OnChanged;

        public Transform Grip => _grip;
        public bool IsHeld { get; private set; }
        public bool IsAiming { get; private set; }

        public virtual Transform AimPoint => transform;

        protected HeldObject Source { get; private set; }
        protected virtual bool IsVisible => IsHeld;

        public HeldObject TakeInHand(Transform socket, Transform world)
        {
            var held = Instantiate(this);
            held.Source = this;
            held.SnapToSocket(socket);
            held.OnAttach(world);
            held.gameObject.SetActive(held.IsVisible);
            return held;
        }

        public void SnapToSocket(Transform socket)
        {
            if (socket == null) return;
            if (transform.parent != socket) transform.SetParent(socket, false);

            if (_grip == null)
            {
                transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                return;
            }

            var gripRotation = Quaternion.Inverse(transform.rotation) * _grip.rotation;
            var gripPosition = transform.InverseTransformPoint(_grip.position);

            var rotation = Quaternion.Inverse(gripRotation);
            transform.SetLocalPositionAndRotation(
                -(rotation * Vector3.Scale(transform.localScale, gripPosition)),
                rotation);
        }

        public void SetHeld(bool isHeld)
        {
            if (IsHeld == isHeld) return;

            IsHeld = isHeld;
            if (!isHeld) IsAiming = false;
            Refresh();
        }

        public void SetAiming(bool isAiming)
        {
            var next = isAiming && IsHeld;
            if (IsAiming == next) return;

            IsAiming = next;
            Refresh();
        }

        public abstract bool PrimaryAction();

        protected virtual void OnAttach(Transform world) { }

        protected void RaiseChanged() => OnChanged?.Invoke();

        private void Refresh()
        {
            gameObject.SetActive(IsVisible);
            RaiseChanged();
        }
    }
}
