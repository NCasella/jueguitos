using Audio;
using Flyweight;
using Inventory;
using UnityEngine;

namespace Combat.Weapons
{
    public abstract class Gun : HeldObject, IGun
    {
        [SerializeField] private WeaponStats _stats;
        public GameObject Bullet =>_stats.Bullet;

        public Transform Parent => _parent;
        [SerializeField] private Transform _parent;

        [Tooltip("Punta del cañon. Su eje Z (flecha azul) marca hacia donde salen las balas.")]
        [SerializeField] private Transform _muzzle;
        public Transform Muzzle => _muzzle != null ? _muzzle : transform;
        public override Transform AimPoint => Muzzle;


        public int Damage => _stats.Damage;
        public int Capacity => _stats.Capacity;
        public int FireRate => _stats.FireRate;
        public bool QuickFiremode => _stats.QuickFireMod;
        public int BulletsPerFire=>_stats.BulletsPerFire;
        [SerializeField] private int _bulletCount;
        public int BulletCount => _bulletCount;

        protected void PlayReload() => AudioManager.instance.Play(_stats.ReloadSound, transform.position);

        public override bool PrimaryAction()
        {
            Fire();
            return false;
        }

        public virtual int Reload(int availableBullets)
        {
            int need = Capacity - _bulletCount;
            if (need <= 0 || availableBullets <= 0) return 0;
            int loaded = Mathf.Min(need, availableBullets);
            SetBulletCount(_bulletCount + loaded);
            PlayReload();
            return loaded;
        }

        protected void SetBulletCount(int count)
        {
            _bulletCount = count;
            RaiseChanged();
        }

        protected abstract void FireMechanism();

        private void Fire()
        {
            if (_bulletCount <= 0)
            {
                AudioManager.instance.Play(_stats.DryFire, transform.position);
                return;
            }
            AudioManager.instance.Play(_stats.ShootSound, transform.position);
            FireMechanism();
            SetBulletCount(_bulletCount - 1);
        }

        public void Pickup(){}
        public void Drop(){}
        public void Sell(){}

        private void Awake() => _bulletCount = Capacity;
    }
}
