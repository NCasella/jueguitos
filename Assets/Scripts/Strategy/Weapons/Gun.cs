using UnityEngine;

public class Gun : MonoBehaviour, IGun
{
    public GameObject Bullet =>_bullet;
    [SerializeField] private GameObject _bullet;

    public Transform Parent => _parent;
    [SerializeField] private Transform _parent;

    public float LifeTime => _lifetime;
    [SerializeField] private int _lifetime;

    public int Damage => _damage;
    [SerializeField] private int _damage;

    public int Capacity => _capacity;
    [SerializeField] private int _capacity;
    
    public int FireRate => _fireRate;
    [SerializeField] private int _fireRate;

    public bool QuickFiremode=> _quickFireMode;
    [SerializeField] private bool _quickFireMode;

    public int BulletsPerFire=>_bulletsPerFire;
    [SerializeField] protected int _bulletsPerFire;

    [SerializeField] protected int _bulletCount;

    [SerializeField] private SoundEffectController _shootSfx;
    [SerializeField] private SoundEffectController _reloadSfx;

    public virtual void Attack() => _shootSfx.PlayOnShot();
    public void Reload()
    {
        _bulletCount=Capacity;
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
