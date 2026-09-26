using UnityEngine;
using Combat.Weapons.Bullets;

namespace Combat.Weapons
{
    public class Pistol : Gun
    {
        public override void Attack()
        {
            if (_bulletCount > 0)
            {
                GameObject bullet=Instantiate(Bullet,transform.position,transform.rotation, Parent);
                _bulletCount--;
                bullet.GetComponent<IBullet>().SetGunOwner(this);
                base.Attack();
            }
        }

    }
}
