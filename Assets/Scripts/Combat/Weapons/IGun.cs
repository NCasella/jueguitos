using System;
using UnityEngine;

namespace Combat.Weapons
{
    public interface IGun
    {
        event Action OnMagazineChanged;

        GameObject Bullet {get;}
        Transform Parent {get;}
        Transform Muzzle {get;}
        int Damage {get;}
        int Capacity {get;}
        int BulletCount {get;}
        int FireRate {get;}
        bool QuickFiremode{get;}
        int BulletsPerFire{get;}

        void Attack();
        int Reload(int available);
       void Equip();
       void Unequip();
       // void Pickup();
       // void Drop();
       //void Sell();
    }
}
