using UnityEngine;
using Actors;

namespace Movement
{
    public class Turn : Actor, IMovable
    {
        public float Speed =>Stats.TurnSpeed;
        // Start is called onc  Behaviour is created
        void Start()
        {

        }
        public void Move(Vector3 direction){
            //transform.position+=direction*Time.deltaTime*_speed
            transform.Rotate(direction*Time.deltaTime*Speed);
        }
        // Update is called once per frame
        void Update()
        {

        }
    }
}
