using Strategy.Commands;
using Strategy.Life;
using UnityEngine;

namespace Strategy.Weapons.Bullets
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
        public void OnCollisionEnter(Collision collision)
        {
            IDamageable lifeStrategy = collision.gameObject.GetComponent<IDamageable>();
            if (lifeStrategy!=null)
            { 
                EventQueueManager.instance.AddCommand(new CmdApplyDamage(lifeStrategy,_gunOwner.Damage));
            }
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