using Actors;
using UnityEngine;

namespace Strategy.Movement
{
    public abstract class Movement : Actor, IMovable
    {
        public virtual float Speed => Stats.WalkSpeed;

        private CharacterController _controller;

        private void Awake() => _controller = GetComponent<CharacterController>();

        public void Move(Vector3 direction)
        {
            var step = direction * (Time.deltaTime * Speed);

            // transform.Translate ignora la fisica: sin CharacterController el personaje
            // atraviesa las paredes. Se mantiene como fallback para no romper escenas viejas.
            if (_controller == null)
            {
                transform.Translate(step);
                return;
            }

            // CharacterController.Move espera el desplazamiento en espacio de mundo.
            _controller.Move(transform.TransformDirection(step));
        }
    }
}
