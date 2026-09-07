using UnityEngine;

public class Walk : MonoBehaviour, IMovable
{
    public float Speed =>_speed;
    [SerializeField] private float _speed=15f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void Move(Vector3 direction){
        //transform.position+=direction*Time.deltaTime*_speed   
        transform.Translate(direction*Time.deltaTime*_speed);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
