using Actors;
using UnityEngine;

namespace Strategy.Movement
{
    public abstract class Movement : Actor, IMovable
    {
        public virtual float Speed => Stats.WalkSpeed;

        public void Move(Vector3 direction)
        {
            transform.Translate(direction * Time.deltaTime * Speed);
        }
    }
}
