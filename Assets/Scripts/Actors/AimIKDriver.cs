using UnityEngine;

namespace Actors
{
    /// <summary>
    /// Apunta el arma en vertical con el IK de mano del Humanoid, sin enderezar el brazo: toma la
    /// mano donde la dejo la pose de apuntar y la gira alrededor del hombro segun el Pitch del
    /// AimState. Asi el brazo mantiene su flexion y solo sube o baja. Ambas manos giran alrededor
    /// del mismo pivote, asi que conservan su separacion y el agarre a dos manos no se rompe. Como
    /// el arma esta encastrada en la mano derecha, la punta acompana.
    ///
    /// DEBE estar en el MISMO objeto que el Animator del personaje (el Visual): Unity solo llama
    /// OnAnimatorIK ahi. Y ese Animator necesita 'IK Pass' activo en alguna capa, si no nunca lo llama.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class AimIKDriver : MonoBehaviour
    {
        [SerializeField] private AimState _aim;

        [Tooltip("Pivote del giro vertical (hombro derecho). Si esta vacio usa el hueso RightUpperArm.")]
        [SerializeField] private Transform _origin;

        [Tooltip("Que tan rapido entra y sale el IK.")]
        [SerializeField] private float _weightSpeed = 8f;

        [Tooltip("Armas a dos manos: la izquierda tambien gira. Apagalo para pistolas.")]
        [SerializeField] private bool _twoHanded = true;

        private Animator _animator;
        private float _weight;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            if (_aim == null) _aim = GetComponentInParent<AimState>();
        }

        private void Update()
        {
            var target = _aim != null && _aim.IsAiming ? 1f : 0f;
            _weight = Mathf.MoveTowards(_weight, target, _weightSpeed * Time.deltaTime);
        }

        private void OnAnimatorIK(int layerIndex)
        {
            if (_aim == null) return;

            _animator.SetIKPositionWeight(AvatarIKGoal.RightHand, _weight);
            if (_twoHanded) _animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, _weight);
            if (_weight <= 0f) return;

            var shoulder = _origin != null ? _origin : _animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            if (shoulder == null) return;

            var pivot = shoulder.position;
            var pitch = Quaternion.AngleAxis(-_aim.Pitch, transform.right);

            _animator.SetIKPosition(AvatarIKGoal.RightHand, PitchAround(HumanBodyBones.RightHand, pivot, pitch));
            if (_twoHanded)
                _animator.SetIKPosition(AvatarIKGoal.LeftHand, PitchAround(HumanBodyBones.LeftHand, pivot, pitch));
        }

        private Vector3 PitchAround(HumanBodyBones hand, Vector3 pivot, Quaternion pitch)
        {
            var current = _animator.GetBoneTransform(hand).position;
            return pivot + pitch * (current - pivot);
        }
    }
}
