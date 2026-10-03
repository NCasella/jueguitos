using UnityEngine;
using Combat.Weapons.Bullets;



namespace Combat.Weapons
{
    public class Rifle: Gun{
        [SerializeField] private float _bulletsDistance = .5f;
        protected override void FireMechanism()
        {
            for(int i=0; i< BulletsPerFire; i++)
            {
                GameObject bullet=Instantiate(Bullet,transform.position+transform.forward*i*0.5f*_bulletsDistance ,transform.rotation, Parent);
                bullet.GetComponent<IBullet>().SetGunOwner(this);
                
            } 
            
        }


    }
}
