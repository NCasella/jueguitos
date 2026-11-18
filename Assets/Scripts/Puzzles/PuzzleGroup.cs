using System;
using System.Linq;
using UnityEngine;

namespace Puzzles
{
    public class PuzzleGroup : MonoBehaviour, IPuzzle
    {
        [SerializeField] private GameObject[] _puzzles;

        private IPuzzle[] _parts = Array.Empty<IPuzzle>();

        public event Action OnSolved;

        public bool IsSolved { get; private set; }

        private void Awake()
        {
            var parts = _puzzles.Select(puzzle => puzzle != null ? puzzle.GetComponent<IPuzzle>() : null).ToArray();

            if (parts.Length == 0 || parts.Any(part => part == null))
            {
                Debug.LogError($"{nameof(PuzzleGroup)} on '{name}' needs every entry of " +
                               $"'{nameof(_puzzles)}' to have an {nameof(IPuzzle)}.", this);
                enabled = false;
                return;
            }

            _parts = parts;
            foreach (var part in _parts) part.OnSolved += Evaluate;
            Evaluate();
        }

        private void OnDestroy()
        {
            foreach (var part in _parts) part.OnSolved -= Evaluate;
        }

        private void Evaluate()
        {
            if (IsSolved || !_parts.All(part => part.IsSolved)) return;

            IsSolved = true;
            OnSolved?.Invoke();
        }
    }
}
