using UnityEngine;
using Combat.Weapons.Bullets;


namespace Combat.Weapons
{
    public class Shotgun : Gun
    {
        [SerializeField] private float _bulletsPerRadius = 1.1f;
        public override void Attack()
        {
            if (_bulletCount > 0)
            {
                for (int i = 0; i < BulletsPerFire; i++)
                {
                    GameObject bullet = Instantiate(Bullet, transform.position + Random.insideUnitSphere * _bulletsPerRadius, transform.rotation, Parent);
                    bullet.GetComponent<IBullet>().SetGunOwner(this);
                }
                _bulletCount--;
                base.Attack();
            }
        }

        public override int Reload(int available)
        {
            if (_bulletCount >= Capacity || available <= 0) return 0;
            _bulletCount++;
            PlayReload();
            return 1;
        }
    }
}
