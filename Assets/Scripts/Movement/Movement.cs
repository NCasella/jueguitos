using Actors;
using Flyweight;
using UnityEngine;

namespace Movement
{
    public abstract class Movement : MonoBehaviour, IMovable
    {
        private Actor _actor;
        private CharacterController _controller;

        protected ActorStats Stats => _actor.Stats;

        public virtual float Speed => Stats.WalkSpeed;

        private void Awake()
        {
            _actor = GetComponentInParent<Actor>();
            _controller = GetComponent<CharacterController>();
        }

        public void Move(Vector3 direction)
        {
            var step = direction * (Time.deltaTime * Speed);

            if (_controller == null)
            {
                transform.Translate(step);
                return;
            }

            if (!_controller.enabled || !gameObject.activeInHierarchy) return;

            _controller.Move(transform.TransformDirection(step));
        }
    }
}
