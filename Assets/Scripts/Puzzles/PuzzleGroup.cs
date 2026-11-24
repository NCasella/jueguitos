using System;
using System.Linq;
using Objectives;
using UnityEngine;
using UnityEngine.Serialization;

namespace Puzzles
{
    public class PuzzleGroup : MonoBehaviour, IObjective
    {
        [FormerlySerializedAs("_puzzles")]
        [SerializeField] private GameObject[] _objectives;

        private IObjective[] _parts = Array.Empty<IObjective>();

        public event Action OnCompleted;

        public bool IsCompleted { get; private set; }

        private void Awake()
        {
            var parts = _objectives.Select(objective => objective != null ? objective.GetComponent<IObjective>() : null)
                                   .ToArray();

            if (parts.Length == 0 || parts.Any(part => part == null))
            {
                Debug.LogError($"{nameof(PuzzleGroup)} on '{name}' needs every entry of " +
                               $"'{nameof(_objectives)}' to have an {nameof(IObjective)}.", this);
                enabled = false;
                return;
            }

            _parts = parts;
            foreach (var part in _parts) part.OnCompleted += Evaluate;
            Evaluate();
        }

        private void OnDestroy()
        {
            foreach (var part in _parts) part.OnCompleted -= Evaluate;
        }

        private void Evaluate()
        {
            if (IsCompleted || !_parts.All(part => part.IsCompleted)) return;

            IsCompleted = true;
            OnCompleted?.Invoke();
        }
    }
}
