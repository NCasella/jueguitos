using System.Linq;
using Core;
using UnityEngine;

namespace Puzzles
{
    public class VictoryWhenSolved : MonoBehaviour
    {
        [SerializeField] private GameObject[] _puzzles;

        private IPuzzle[] _required;

        private void Awake()
        {
            _required = _puzzles.Select(puzzle => puzzle != null ? puzzle.GetComponent<IPuzzle>() : null).ToArray();

            if (_required.Length == 0 || _required.Any(puzzle => puzzle == null))
            {
                Debug.LogError($"{nameof(VictoryWhenSolved)} on '{name}' needs every entry of " +
                               $"'{nameof(_puzzles)}' to have an {nameof(IPuzzle)}.", this);
                enabled = false;
                return;
            }

            foreach (var puzzle in _required) puzzle.OnSolved += Evaluate;
        }

        private void OnDestroy()
        {
            if (_required == null) return;

            foreach (var puzzle in _required)
                if (puzzle != null) puzzle.OnSolved -= Evaluate;
        }

        private void Evaluate()
        {
            if (_required.All(puzzle => puzzle.IsSolved)) ActionsManager.instance.ActionGameOver(true);
        }
    }
}
