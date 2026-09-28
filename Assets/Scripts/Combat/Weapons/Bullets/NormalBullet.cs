using Commands;
using Life;
using UnityEngine;

namespace Combat.Weapons.Bullets
{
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

        public void SetGunOwner(IGun owner) => _gunOwner = owner;

        public void Move() => transform.Translate(Vector3.forward * Time.deltaTime * Speed);
        public void Die() => Destroy(gameObject);

        private int DamageDealt => _gunOwner == null ? 0 : Mathf.RoundToInt(_gunOwner.Damage * DamageMultiplier);

        public void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.TryGetComponent(out IDamageable target))
                EventQueueManager.instance.AddCommand(new CmdApplyDamage(target, DamageDealt));
            Destroy(gameObject);
        }
        private void Start()
        {   
            GetComponent<Renderer>().material = Material;
        }
        private void Update() {
            Move();
            _lifeTime -= Time.deltaTime;
            if (_lifeTime < 0) Die();
        }
    }
}