using System;
using Inventory;
using Inventory.Items;
using UnityEngine;

namespace Combat.Throwing
{
    public class Thrower : MonoBehaviour, IThrower, IThrowTrajectory
    {
        [Tooltip("La cabeza o la camara del jugador: desde ahi sale lo que se tira y hacia donde mira se lanza.")]
        [SerializeField] private Transform _launchPoint;
        [SerializeField, Min(0f)] private float _throwSpeed = 12f;
        [SerializeField, Min(0f)] private float _lift = 2f;
        [Tooltip("Donde aparece lo que se tira, relativo al launch point: derecha, arriba, adelante.")]
        [SerializeField] private Vector3 _launchOffset = new(0f, -0.08f, 0.4f);
        [Tooltip("Giro de lo que se sostiene mientras se apunta; (90, 0, 0) lo acuesta mirando al frente.")]
        [SerializeField] private Vector3 _holdRotation = new(90f, 0f, 0f);

        private IInventory _bag;
        private Transform _world;
        private Collider[] _throwerBody = Array.Empty<Collider>();
        private ThrownProjectile _held;
        private ThrowableItem _heldItem;

        public event Action<bool> OnAimingChanged;

        public bool IsAiming { get; private set; }
        public Vector3 LaunchOrigin => _launchPoint.position + _launchPoint.rotation * _launchOffset;
        public Vector3 LaunchVelocity => _launchPoint.forward * _throwSpeed + Vector3.up * _lift;

        private bool CanThrow => _bag != null && _launchPoint != null && FindThrowable() != null;

        private void Start()
        {
            var provider = GetComponentInParent<IInventoryProvider>();
            _bag = provider?.Inventory;
            _world = provider is Component owner ? owner.transform : transform;

            var body = _launchPoint != null ? _launchPoint.GetComponentInParent<CharacterController>() : null;
            if (body != null) _throwerBody = body.GetComponentsInChildren<Collider>();

            if (_bag == null || _launchPoint == null)
            {
                Debug.LogError($"{nameof(Thrower)} on '{name}' needs an inventory above it and a launch point.", this);
                return;
            }

            _bag.OnChanged += HandleBagChanged;
        }

        private void OnDisable() => SetAiming(false);

        private void OnDestroy()
        {
            if (_bag != null) _bag.OnChanged -= HandleBagChanged;
        }

        public void SetAiming(bool isAiming)
        {
            var next = isAiming && CanThrow;
            if (next == IsAiming) return;

            IsAiming = next;
            if (IsAiming) TakeInHand();
            else PutAway();

            OnAimingChanged?.Invoke(IsAiming);
        }

        public bool TryThrow()
        {
            if (!IsAiming || _held == null) return false;

            var item = _heldItem;
            var projectile = Instantiate(item.Projectile, LaunchOrigin, _held.transform.rotation, _world);
            projectile.Launch(LaunchVelocity, _throwerBody);

            PutAway();
            _bag.Consume(item, 1);
            return true;
        }

        public bool IsThrower(Collider collider) => Array.IndexOf(_throwerBody, collider) >= 0;

        private void HandleBagChanged()
        {
            if (!IsAiming) return;

            if (!CanThrow) SetAiming(false);
            else if (_held == null) TakeInHand();
        }

        private void TakeInHand()
        {
            _heldItem = FindThrowable();
            if (_heldItem == null || _heldItem.Projectile == null) return;

            var holdRotation = _launchPoint.rotation * Quaternion.Euler(_holdRotation);
            _held = Instantiate(_heldItem.Projectile, LaunchOrigin, holdRotation, _launchPoint);
            _held.Hold();
        }

        private void PutAway()
        {
            if (_held != null) Destroy(_held.gameObject);
            _held = null;
        }

        private ThrowableItem FindThrowable()
        {
            foreach (var slot in _bag.Slots)
                if (!slot.IsEmpty && slot.Definition is ThrowableItem throwable) return throwable;

            return null;
        }
    }
}
