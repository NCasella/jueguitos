using UnityEngine;

namespace Actors
{
    /// <summary>
    /// Traduce el desplazamiento real del actor a un parametro para el blend tree.
    /// Mide la posicion en vez de escuchar a las estrategias de Movement: asi no importa
    /// si el movimiento viene de Walk, Run, de un comando nuevo o de una IA, la animacion
    /// acompana igual.
    /// </summary>
    public class LocomotionAnimatorDriver : MonoBehaviour
    {
        private static readonly int SpeedHash = Animator.StringToHash("Speed");

        [SerializeField] private Animator _animator;

        [Tooltip("Suavizado del parametro Speed, en segundos. Mas alto = transiciones mas lentas.")]
        [SerializeField] private float _damping = 0.1f;

        private Vector3 _lastPosition;

        private void Awake()
        {
            if (_animator == null) _animator = GetComponentInChildren<Animator>();
            _lastPosition = transform.position;
        }

        private void Update()
        {
            if (_animator == null || Time.deltaTime <= 0f) return;

            var speed = (transform.position - _lastPosition).magnitude / Time.deltaTime;
            _lastPosition = transform.position;

            _animator.SetFloat(SpeedHash, speed, _damping, Time.deltaTime);
        }
    }
}
