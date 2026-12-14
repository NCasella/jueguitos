using System.Linq;
using Objectives;
using UnityEngine;

namespace Puzzles
{
    public class HideWhenSolved : MonoBehaviour
    {
        [SerializeField] private GameObject _objective;
        [SerializeField] private GameObject[] _hidden;

        private IObjective _source;

        private void Awake()
        {
            _source = _objective != null ? _objective.GetComponent<IObjective>() : null;

            if (_source == null || _hidden == null || _hidden.Length == 0 || _hidden.Any(target => target == null))
            {
                Debug.LogError($"{nameof(HideWhenSolved)} on '{name}' needs an {nameof(IObjective)} on " +
                               $"'{nameof(_objective)}' and every entry of '{nameof(_hidden)}' assigned.", this);
                enabled = false;
                return;
            }

            _source.OnCompleted += Hide;
            if (_source.IsCompleted) Hide();
        }

        private void OnDestroy()
        {
            if (_source != null) _source.OnCompleted -= Hide;
        }

        private void Hide()
        {
            foreach (var target in _hidden) target.SetActive(false);
        }
    }
}
