using UnityEngine;

namespace Combat.Weapons.Bullets
{
    public interface IBullet
    {
        IGun GunOwner{get;}
        Material Material {get;}
        float Speed {get;}
        float LifeTime {get;}
        float DamageMultiplier{get;}

        void Move();
        void Die();
        void OnCollisionEnter(Collision collision);
        void SetGunOwner(IGun owner);
    }
}
