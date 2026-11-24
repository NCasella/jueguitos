using System.Linq;
using Objectives;
using UnityEngine;
using UnityEngine.Serialization;

namespace Puzzles
{
    public class RevealWhenSolved : MonoBehaviour
    {
        [FormerlySerializedAs("_puzzle")]
        [SerializeField] private GameObject _objective;
        [SerializeField] private GameObject[] _revealed;

        private IObjective _source;

        private void Awake()
        {
            _source = _objective != null ? _objective.GetComponent<IObjective>() : null;

            if (_source == null || _revealed == null || _revealed.Length == 0 || _revealed.Any(target => target == null))
            {
                Debug.LogError($"{nameof(RevealWhenSolved)} on '{name}' needs an {nameof(IObjective)} on " +
                               $"'{nameof(_objective)}' and every entry of '{nameof(_revealed)}' assigned.", this);
                enabled = false;
                return;
            }

            if (_revealed.Contains(gameObject))
            {
                Debug.LogError($"{nameof(RevealWhenSolved)} on '{name}' cannot reveal its own GameObject: " +
                               "it would be inactive and never hear the objective. Put it on another object.", this);
                enabled = false;
                return;
            }

            foreach (var target in _revealed) target.SetActive(false);

            _source.OnCompleted += Reveal;
            if (_source.IsCompleted) Reveal();
        }

        private void OnDestroy()
        {
            if (_source != null) _source.OnCompleted -= Reveal;
        }

        private void Reveal()
        {
            foreach (var target in _revealed) target.SetActive(true);
        }
    }
}
