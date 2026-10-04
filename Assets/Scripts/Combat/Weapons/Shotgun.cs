using UnityEngine;
using Combat.Weapons.Bullets;


namespace Combat.Weapons
{
    public class Shotgun : Gun
    {
        [SerializeField] private float _bulletsPerRadius = 1.1f;
        protected override void FireMechanism()
        {

            for (int i = 0; i < BulletsPerFire; i++)
            {
                GameObject bullet = Instantiate(Bullet, transform.position + Random.insideUnitSphere * _bulletsPerRadius, transform.rotation, Parent);
                bullet.GetComponent<IBullet>().SetGunOwner(this);
            }
            
            
        }

        public override int Reload(int available)
        {
            if (BulletCount >= Capacity || available <= 0) return 0;
            SetBulletCount(BulletCount + 1);
            PlayReload();
            return 1;
        }
    }
}
