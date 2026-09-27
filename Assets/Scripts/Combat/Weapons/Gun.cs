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


        public int Damage => _stats.Damage;
        public int Capacity => _stats.Capacity;
        public int FireRate => _stats.FireRate;
        public bool QuickFiremode => _stats.QuickFireMod;
        public int BulletsPerFire=>_stats.BulletsPerFire;
        [SerializeField] protected int _bulletCount;

        [Header("AGARRE")]
        [Tooltip("Punto por donde la mano toma el arma. Se alinea contra el WeaponSocket del personaje.")]
        [SerializeField] private Transform _grip;
        public Transform Grip => _grip;

        protected void PlayShoot() => AudioManager.instance.Play(_stats.ShootSound, transform.position);
        protected void PlayReload() => AudioManager.instance.Play(_stats.ReloadSound, transform.position);

        public virtual void Attack() => PlayShoot();
        public virtual void Reload()
        {
            if(_bulletCount >= Capacity)
                return;
            _bulletCount = Capacity;
            PlayReload();
        }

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
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}
