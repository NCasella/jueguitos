using Actors;
using UnityEngine;

namespace Movement
{
    public class Turn : MonoBehaviour, IMovable
    {
        private Actor _actor;

        public float Speed => _actor.Stats.TurnSpeed;

        private void Awake() => _actor = GetComponentInParent<Actor>();

        public void Move(Vector3 direction) => transform.Rotate(direction * Time.deltaTime * Speed);
    }
}
