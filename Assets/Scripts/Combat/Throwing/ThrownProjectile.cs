using System.Collections.Generic;
using Actors.AI;
using Audio;
using Inventory;
using UnityEngine;

namespace Combat.Throwing
{
    [RequireComponent(typeof(Rigidbody))]
    public class ThrownProjectile : HeldObject, IThrowTrajectory
    {
        [SerializeField] private SoundEvent _impactSound;
        [Tooltip("Distancia a la que los enemigos escuchan el impacto.")]
        [SerializeField, Min(0f)] private float _noiseRadius = 15f;
        [Tooltip("Velocidad minima del choque para que cuente como impacto (y no un roce).")]
        [SerializeField, Min(0f)] private float _minImpactSpeed = 2f;
        [SerializeField, Min(0f)] private float _spin = 8f;

        [Header("EN LA MANO")]
        [SerializeField, Min(0f)] private float _throwSpeed = 15f;
        [SerializeField, Min(0f)] private float _lift = 3f;

        private Rigidbody _body;
        private Collider[] _colliders;
        private Collider[] _throwerBody = System.Array.Empty<Collider>();
        private Transform _world;
        private bool _isInFlight;

        public Vector3 LaunchOrigin => transform.position;
        public Vector3 LaunchVelocity => transform.parent.forward * _throwSpeed + Vector3.up * _lift;

        protected override bool IsVisible => IsHeld && IsAiming;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _colliders = GetComponentsInChildren<Collider>();
        }

        public override bool PrimaryAction()
        {
            var thrown = Instantiate((ThrownProjectile)Source, LaunchOrigin, transform.rotation, _world);
            thrown.Launch(LaunchVelocity, _throwerBody);
            return true;
        }

        public bool IsThrower(Collider collider) => System.Array.IndexOf(_throwerBody, collider) >= 0;

        protected override void OnAttach(Transform world)
        {
            _world = world;

            var thrower = GetComponentInParent<CharacterController>();
            if (thrower != null) _throwerBody = thrower.GetComponentsInChildren<Collider>();

            _body.isKinematic = true;
            _body.interpolation = RigidbodyInterpolation.None;
            foreach (var own in _colliders) own.enabled = false;
        }

        private void Launch(Vector3 velocity, IReadOnlyList<Collider> thrower)
        {
            foreach (var own in _colliders)
            foreach (var body in thrower)
                Physics.IgnoreCollision(own, body);

            _body.linearVelocity = velocity;
            _body.angularVelocity = Random.insideUnitSphere * _spin;
            _isInFlight = true;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!_isInFlight || collision.relativeVelocity.magnitude < _minImpactSpeed) return;
            _isInFlight = false;

            var point = collision.GetContact(0).point;
            AudioManager.instance.Play(_impactSound, point);
            Noise.Emit(point, _noiseRadius);
            Destroy(gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, _noiseRadius);
        }
    }
}
