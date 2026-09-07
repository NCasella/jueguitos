using UnityEngine;

public class NormalBullet : MonoBehaviour, IBullet
{
    public Gun GunOwner => _gunOwner;
    [SerializeField] private Gun _gunOwner;
    public Material Material => _material;
    [SerializeField] private Material _material;
    public float Speed => _speed;
    [SerializeField] private float _speed;
    public float LifeTime => _lifeTime;
    [SerializeField] private float _lifeTime;
    public  float DamageMultiplier => _damageMultiplier;
    [SerializeField] private float _damageMultiplier;

    public void SetGunOwner(Gun owner) => _gunOwner = owner;

    public void Move() => transform.Translate(Vector3.forward * Time.deltaTime * Speed);
    public void setGunOwner(Gun gun) => _gunOwner = gun;
    public void Die() => Destroy(gameObject);
    public void OnCollisionEnter(Collision collision)
    {
    }
    private void Start()
    {
        GetComponent<Renderer>().material = Material;
    }
    private void Update() {
        Move();
        _lifeTime -= Time.deltaTime;
        if (_lifeTime < 0) Die();
    }
}