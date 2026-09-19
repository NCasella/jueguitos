using UnityEngine;

public abstract class Gun : MonoBehaviour, IGun
{
    [SerializeField] private WeaponStats _stats;
    public GameObject Bullet =>_stats.Bullet;

    public Transform Parent => _parent;
    [SerializeField] private Transform _parent;


    public int Damage => _stats.Damage;
    public int Capacity => _stats.Capacity;
    public int FireRate => _stats.FireRate;
    public bool QuickFiremode => _stats.QuickFireMod;
    public int BulletsPerFire=>_stats.BulletsPerFire;
    [SerializeField] protected int _bulletCount;

    [SerializeField] private SoundEffectController _shootSfx;
    [SerializeField] protected SoundEffectController _reloadSfx;

    public virtual void Attack() => _shootSfx.PlayOnShot();
    public virtual void Reload()
    {
        if(_bulletCount >= Capacity)
            return;
        _bulletCount = Capacity;
        _reloadSfx.PlayOnShot();
    }

    public void Equip() => gameObject.SetActive(true);
    public void Unequip() => gameObject.SetActive(false);
    public void Pickup(){}
    public void Drop(){}
    public void Sell(){}
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
