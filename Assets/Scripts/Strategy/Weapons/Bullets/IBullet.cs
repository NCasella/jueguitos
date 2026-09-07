using UnityEngine;


public interface IBullet
{
    Gun GunOwner{get;}
    Material Material {get;}
    float Speed {get;}
    float LifeTime {get;}
    float DamageMultiplier{get;}

    void Move();
    void Die();
    void OnCollisionEnter(Collision collision);
    void SetGunOwner(Gun owner);
}