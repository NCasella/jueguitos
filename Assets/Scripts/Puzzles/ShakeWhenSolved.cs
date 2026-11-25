using Objectives;
using Unity.Cinemachine;
using UnityEngine;

namespace Puzzles
{
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public class ShakeWhenSolved : MonoBehaviour
    {
        [SerializeField] private GameObject _objective;

        private IObjective _source;
        private CinemachineImpulseSource _impulse;

        private void Awake()
        {
            _impulse = GetComponent<CinemachineImpulseSource>();
            _source = _objective != null ? _objective.GetComponent<IObjective>() : null;

            if (_source == null)
            {
                Debug.LogError($"{nameof(ShakeWhenSolved)} on '{name}' needs an {nameof(IObjective)} on '{nameof(_objective)}'.", this);
                enabled = false;
                return;
            }

            _source.OnCompleted += Shake;
        }

        private void OnDestroy()
        {
            if (_source != null) _source.OnCompleted -= Shake;
        }

        private void Shake() => _impulse.GenerateImpulse();
    }
}
