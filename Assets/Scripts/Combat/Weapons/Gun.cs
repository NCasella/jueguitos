using System;
using Audio;
using Flyweight;
using UnityEngine;

namespace Combat.Weapons
{
    public abstract class Gun : MonoBehaviour, IGun
    {
        [SerializeField] private WeaponStats _stats;
        public GameObject Bullet =>_stats.Bullet;

        public Transform Parent => _parent;
        [SerializeField] private Transform _parent;

        [Tooltip("Punta del cañon. Su eje Z (flecha azul) marca hacia donde salen las balas.")]
        [SerializeField] private Transform _muzzle;
        public Transform Muzzle => _muzzle != null ? _muzzle : transform;


        public int Damage => _stats.Damage;
        public int Capacity => _stats.Capacity;
        public int FireRate => _stats.FireRate;
        public bool QuickFiremode => _stats.QuickFireMod;
        public int BulletsPerFire=>_stats.BulletsPerFire;
        [SerializeField] private int _bulletCount;
        public int BulletCount => _bulletCount;
        public event Action OnMagazineChanged;

        [Header("AGARRE")]
        [Tooltip("Punto por donde la mano toma el arma. Se alinea contra el WeaponSocket del personaje.")]
        [SerializeField] private Transform _grip;
        public Transform Grip => _grip;

        protected void PlayReload() => AudioManager.instance.Play(_stats.ReloadSound, transform.position);

        public void Attack()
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
            OnMagazineChanged?.Invoke();
        }

        protected abstract void FireMechanism();

        public void Equip() => gameObject.SetActive(true);

        /// <summary>
        /// Mueve el arma entera para que su _grip quede encima del socket de la mano.
        /// El offset queda guardado en el arma y no en la escena, asi que sobrevive a cambiar
        /// de animacion o de personaje: lo unico que cambia es donde esta el socket.
        /// </summary>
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
        public void Unequip() => gameObject.SetActive(false);
        public void Pickup(){}
        public void Drop(){}
        public void Sell(){}

        private void Awake() => _bulletCount = Capacity;
    }
}
