using UnityEngine;

public class Pistol:Gun{
    public override void Attack()
    {
        if (_bulletCount > 0)
        {
            GameObject bullet=Instanciate(Bullet,transform.position,transform.rotation, Parent);
            _bulletCount--;
            bullet.GetComponent<IBullet>().setGunOwner(this);
        }
    }

}