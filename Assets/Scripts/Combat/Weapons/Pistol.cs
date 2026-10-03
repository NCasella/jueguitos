using UnityEngine;
using Combat.Weapons.Bullets;

namespace Combat.Weapons
{
    public class Pistol : Gun
    {
        protected override void FireMechanism()
        {
            GameObject bullet=Instantiate(Bullet,transform.position,transform.rotation, Parent);
            bullet.GetComponent<IBullet>().SetGunOwner(this);
        }

    }
}
