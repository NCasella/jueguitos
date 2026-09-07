using UnityEngine;



public class Rifle: Gun{
    public override void Attack()
    {
        
        if (_bulletCount > 0)
        {
            for(int i=0; i< BulletsPerFire; i++)
            {
            GameObject bullet=Instanciate(Bullet,transform.position+transform.forward*i*0.5f*_bulletDistance ,transform.rotation, Parent);
            _bulletCount--;
            }
        }
    }
}

