using UnityEngine;
using Combat.Weapons.Bullets;

namespace Combat.Weapons
{
    public class Pistol : Gun
    {
        protected override void FireMechanism()
        {
            GameObject bullet=Instantiate(Bullet,Muzzle.position,Muzzle.rotation, Parent);
            bullet.GetComponent<IBullet>().SetGunOwner(this);
        }

    }
}
