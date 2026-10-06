using Doors;
using UnityEngine;

namespace Puzzles
{
    public class OpenWhenSolved : MonoBehaviour
    {
        [SerializeField] private GameObject _puzzle;

        private IPuzzle _source;
        private IOpenable _openable;

        private void Awake()
        {
            _openable = GetComponent<IOpenable>();
            _source = _puzzle != null ? _puzzle.GetComponent<IPuzzle>() : null;

            if (_openable == null || _source == null)
            {
                Debug.LogError($"{nameof(OpenWhenSolved)} on '{name}' needs an {nameof(IOpenable)} on itself " +
                               $"and an {nameof(IPuzzle)} on '{nameof(_puzzle)}'.", this);
                enabled = false;
                return;
            }

            _source.OnSolved += _openable.Open;
            if (_source.IsSolved) _openable.Open();
        }

        private void OnDestroy()
        {
            if (_source != null && _openable != null) _source.OnSolved -= _openable.Open;
        }
    }
}
