using Commands;
using Life;
using UnityEngine;

namespace Combat.Weapons.Bullets
{
    [RequireComponent(typeof(Rigidbody))]
    public class NormalBullet : MonoBehaviour, IBullet
    {
        public IGun GunOwner => _gunOwner;
        [SerializeField] private IGun _gunOwner;
        public Material Material => _material;
        [SerializeField] private Material _material;
        public float Speed => _speed;
        [SerializeField] private float _speed;
        public float LifeTime => _lifeTime;
        [SerializeField] private float _lifeTime;
        public  float DamageMultiplier => _damageMultiplier;
        [SerializeField] private float _damageMultiplier;

        private Rigidbody _body;

        public void SetGunOwner(IGun owner) => _gunOwner = owner;

        public void Move() => transform.Translate(Vector3.forward * (Time.deltaTime * Speed));
        public void Die() => Destroy(gameObject);

        private int DamageDealt => _gunOwner == null ? 0 : Mathf.RoundToInt(_gunOwner.Damage * DamageMultiplier);

        private void Awake() => _body = GetComponent<Rigidbody>();

        private void Start() => GetComponent<Renderer>().material = Material;

        private void Update()
        {
            if (SweepForward(Time.deltaTime * Speed, out IDamageable target))
            {
                if (target != null)
                    EventQueueManager.instance.AddCommand(new CmdApplyDamage(target, DamageDealt));
                Die();
                return;
            }

            Move();
            _lifeTime -= Time.deltaTime;
            if (_lifeTime < 0) Die();
        }

        private bool SweepForward(float distance, out IDamageable target)
        {
            target = null;
            if (!_body.SweepTest(transform.forward, out RaycastHit hit, distance, QueryTriggerInteraction.Ignore))
                return false;

            target = hit.collider.GetComponentInParent<IDamageable>();
            return true;
        }
    }
}