using UnityEngine;

namespace Combat.Weapons
{
    public interface IGun
    {
        GameObject Bullet {get;}
        Transform Parent {get;}
        int Damage {get;}
        int Capacity {get;}
        int FireRate {get;}
        bool QuickFiremode{get;}
        int BulletsPerFire{get;}

        void Attack();
        void Reload();
       void Equip();
       void Unequip();
       // void Pickup();
       // void Drop();
       //void Sell();
    }
}
