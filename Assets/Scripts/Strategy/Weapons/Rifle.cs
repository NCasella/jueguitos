using UnityEngine;



public class Rifle: Gun{
    [SerializeField] private float _bulletsDistance = .5f;
    public override void Attack()
    {
        
        if (_bulletCount > 0)
        {
            for(int i=0; i< BulletsPerFire; i++)
            {
            GameObject bullet=Instantiate(Bullet,transform.position+transform.forward*i*0.5f*_bulletsDistance ,transform.rotation, Parent);
            _bulletCount--;
            }
            base.Attack();
        }
    }

    protected override void ReloadMechanism()
    {
        _bulletCount = _capacity;
    }
}

