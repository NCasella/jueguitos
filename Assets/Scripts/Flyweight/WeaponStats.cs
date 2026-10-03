using Audio;
using UnityEngine;

namespace Flyweight
{
    [CreateAssetMenu(fileName = "WeaponStat", menuName = "Stats/Weapon", order = 0)]
    public class WeaponStats : ScriptableObject
    {
        [SerializeField] private WeaponStruct _statsStruct;

        public GameObject Bullet => _statsStruct.Bullet;
        public int Damage => _statsStruct.Damage;
        public int Capacity => _statsStruct.Capacity;
        public int FireRate => _statsStruct.FireRate;
        public bool QuickFireMod => _statsStruct.QuickFireMod;
        public int BulletsPerFire => _statsStruct.BulletsPerFire;
        public SoundEvent ShootSound => _statsStruct.ShootSound;
        public SoundEvent ReloadSound => _statsStruct.ReloadSound;
        public SoundEvent DryFire => _statsStruct.DryFire;
    }

    [System.Serializable]
    public struct WeaponStruct
    {
        public GameObject Bullet;
        public int Damage;
        public int Capacity;
        public int FireRate;
        public bool QuickFireMod;
        public int BulletsPerFire;
        public SoundEvent ShootSound;
        public SoundEvent ReloadSound;
        public SoundEvent DryFire;
    }
}
