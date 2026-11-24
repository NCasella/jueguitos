using System.Linq;
using Core;
using Objectives;
using UnityEngine;
using UnityEngine.Serialization;

namespace Puzzles
{
    public class VictoryWhenSolved : MonoBehaviour
    {
        [FormerlySerializedAs("_puzzles")]
        [SerializeField] private GameObject[] _objectives;

        private IObjective[] _required;

        private void Awake()
        {
            _required = _objectives.Select(objective => objective != null ? objective.GetComponent<IObjective>() : null)
                                   .ToArray();

            if (_required.Length == 0 || _required.Any(objective => objective == null))
            {
                Debug.LogError($"{nameof(VictoryWhenSolved)} on '{name}' needs every entry of " +
                               $"'{nameof(_objectives)}' to have an {nameof(IObjective)}.", this);
                enabled = false;
                return;
            }

            foreach (var objective in _required) objective.OnCompleted += Evaluate;
        }

        private void OnDestroy()
        {
            if (_required == null) return;

            foreach (var objective in _required)
                if (objective != null) objective.OnCompleted -= Evaluate;
        }

        private void Evaluate()
        {
            if (_required.All(objective => objective.IsCompleted)) ActionsManager.instance.ActionGameOver(true);
        }
    }
}
