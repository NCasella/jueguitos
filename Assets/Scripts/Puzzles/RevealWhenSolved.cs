using System.Linq;
using UnityEngine;

namespace Puzzles
{
    public class RevealWhenSolved : MonoBehaviour
    {
        [SerializeField] private GameObject _puzzle;
        [SerializeField] private GameObject[] _revealed;

        private IPuzzle _source;

        private void Awake()
        {
            _source = _puzzle != null ? _puzzle.GetComponent<IPuzzle>() : null;

            if (_source == null || _revealed == null || _revealed.Length == 0 || _revealed.Any(target => target == null))
            {
                Debug.LogError($"{nameof(RevealWhenSolved)} on '{name}' needs an {nameof(IPuzzle)} on " +
                               $"'{nameof(_puzzle)}' and every entry of '{nameof(_revealed)}' assigned.", this);
                enabled = false;
                return;
            }

            if (_revealed.Contains(gameObject))
            {
                Debug.LogError($"{nameof(RevealWhenSolved)} on '{name}' cannot reveal its own GameObject: " +
                               "it would be inactive and never hear the puzzle. Put it on another object.", this);
                enabled = false;
                return;
            }

            foreach (var target in _revealed) target.SetActive(false);

            _source.OnSolved += Reveal;
            if (_source.IsSolved) Reveal();
        }

        private void OnDestroy()
        {
            if (_source != null) _source.OnSolved -= Reveal;
        }

        private void Reveal()
        {
            foreach (var target in _revealed) target.SetActive(true);
        }
    }
}
