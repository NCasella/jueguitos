using UnityEngine;

public class NormalBullet : MonoBehaviour, IBullet {
    Gun GunOwner => _gunOwner;
    [SerializeField] private Gun _gunOwner;
    Material Material => _material;
    [SerializeField] private Material _material;
    float Speed => _speed;
    [SerializeField] private float _speed;
    float LifeTime => _lifeTime;
    [SerializeField] private float _lifeTime;
    float DamageMultiplier => _damageMultiplier;
    [SerializeField] private float _damageMultiplier;

    public void Move() => transform.Translate(Vector3.forward + Time.deltaTime * Speed);
    public void setGunOwner(Gun gun) =>_gunOwner = gun;
    void Die() => Destroy(gameObject);
    void OnCollisionEnter(Collision collision) {
    }
    void Start()
    {
        GetComponent<Renderer>().material=Material;
    }

}