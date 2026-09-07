using UnityEngine;

public class Turn : MonoBehaviour, IMovable
{
    public float Speed =>_speed;
    [SerializeField] private float _speed=15f;
    // Start is called onc  Behaviour is created
    void Start()
    {
        
    }
    public void Move(Vector3 direction){
        //transform.position+=direction*Time.deltaTime*_speed   
        transform.Rotate(direction*Time.deltaTime*_speed);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
