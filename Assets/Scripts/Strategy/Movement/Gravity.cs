using UnityEngine;

namespace Strategy.Movement
{
    /// <summary>
    /// El CharacterController no aplica gravedad por su cuenta. Sin esto el personaje
    /// camina en el aire y no baja escaleras ni rampas.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class Gravity : MonoBehaviour
    {
        [SerializeField] private float _gravity = -9.81f;

        [Tooltip("Empuje hacia abajo mientras esta apoyado. Evita que el personaje 'flote' en las rampas.")]
        [SerializeField] private float _groundedPull = -1f;

        private CharacterController _controller;
        private float _verticalSpeed;

        private void Awake() => _controller = GetComponent<CharacterController>();

        private void Update()
        {
            if (_controller.isGrounded && _verticalSpeed < 0f) _verticalSpeed = _groundedPull;
            else _verticalSpeed += _gravity * Time.deltaTime;

            _controller.Move(Vector3.up * (_verticalSpeed * Time.deltaTime));
        }
    }
}
