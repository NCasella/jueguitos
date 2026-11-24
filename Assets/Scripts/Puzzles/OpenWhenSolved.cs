using Doors;
using Objectives;
using UnityEngine;
using UnityEngine.Serialization;

namespace Puzzles
{
    public class OpenWhenSolved : MonoBehaviour
    {
        [FormerlySerializedAs("_puzzle")]
        [SerializeField] private GameObject _objective;

        private IObjective _source;
        private IOpenable _openable;

        private void Awake()
        {
            _openable = GetComponent<IOpenable>();
            _source = _objective != null ? _objective.GetComponent<IObjective>() : null;

            if (_openable == null || _source == null)
            {
                Debug.LogError($"{nameof(OpenWhenSolved)} on '{name}' needs an {nameof(IOpenable)} on itself " +
                               $"and an {nameof(IObjective)} on '{nameof(_objective)}'.", this);
                enabled = false;
                return;
            }

            _source.OnCompleted += _openable.Open;
            if (_source.IsCompleted) _openable.Open();
        }

        private void OnDestroy()
        {
            if (_source != null && _openable != null) _source.OnCompleted -= _openable.Open;
        }
    }
}
