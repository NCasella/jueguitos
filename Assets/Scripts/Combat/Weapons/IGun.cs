using Inventory;
using UnityEngine;

namespace Combat.Weapons
{
    public interface IGun : IHeldObject, IReloadable
    {
        GameObject Bullet {get;}
        Transform Parent {get;}
        Transform Muzzle {get;}
        int Damage {get;}
        int Capacity {get;}
        int BulletCount {get;}
        int FireRate {get;}
        bool QuickFiremode{get;}
        int BulletsPerFire{get;}

       // void Pickup();
       // void Drop();
       //void Sell();
    }
}
