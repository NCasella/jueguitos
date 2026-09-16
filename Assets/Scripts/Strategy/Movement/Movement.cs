using UnityEngine;

namespace Strategy.Movement
{
    public abstract class Movement : MonoBehaviour, IMovable
    {
        public float Speed => _speed;
        [SerializeField] protected float _speed = 5f;

        public void Move(Vector3 direction)
        {
            transform.Translate(direction * Time.deltaTime * _speed);
        }
    }
}
