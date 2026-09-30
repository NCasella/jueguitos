using UnityEngine;

namespace Actors
{
    /// <summary>
    /// Sube y baja el peso de la capa de apuntado segun el AimState. La capa lleva la pose de
    /// apuntar con una mascara de tren superior; el peso decide cuanto se ve, asi las piernas
    /// siguen caminando desde la capa base. El IK afina despues la punteria vertical de la mano.
    /// </summary>
    public class AimAnimatorDriver : MonoBehaviour
    {
        [SerializeField] private Animator _animator;
        [SerializeField] private AimState _aim;

        [Tooltip("Nombre de la capa del Animator con la pose de apuntar. Debe coincidir exactamente.")]
        [SerializeField] private string _aimLayer = "Aim";

        [Tooltip("Que tan rapido sube y baja el brazo, en peso por segundo.")]
        [SerializeField] private float _blendSpeed = 8f;

        private int _layerIndex;

        private void Awake()
        {
            if (_animator == null) _animator = GetComponentInChildren<Animator>();
            if (_aim == null) _aim = GetComponentInParent<AimState>();
            _layerIndex = _animator != null ? _animator.GetLayerIndex(_aimLayer) : -1;
        }

        private void Update()
        {
            if (_animator == null || _aim == null || _layerIndex < 0) return;

            var target = _aim.IsAiming ? 1f : 0f;
            var weight = Mathf.MoveTowards(
                _animator.GetLayerWeight(_layerIndex), target, _blendSpeed * Time.deltaTime);
            _animator.SetLayerWeight(_layerIndex, weight);
        }
    }
}
