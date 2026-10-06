using UnityEngine;
using Combat.Weapons.Bullets;


namespace Combat.Weapons
{
    public class Shotgun : Gun
    {
        [SerializeField] private float _spreadAngle = 1.5f;
        protected override void FireMechanism()
        {
            for (int i = 0; i < BulletsPerFire; i++)
            {
                Quaternion spread = Quaternion.Euler(
                    Random.Range(-_spreadAngle, _spreadAngle),
                    Random.Range(-_spreadAngle, _spreadAngle),
                    0f);
                GameObject bullet = Instantiate(Bullet, transform.position, transform.rotation * spread, Parent);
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
