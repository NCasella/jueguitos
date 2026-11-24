using System;
using Actors;
using Core;
using UnityEngine;

namespace Objectives
{
    public class DefeatObjective : MonoBehaviour, IObjective
    {
        [SerializeField] private Actor _target;

        public event Action OnCompleted;

        public bool IsCompleted { get; private set; }

        private void Start()
        {
            if (_target == null)
            {
                Debug.LogError($"{nameof(DefeatObjective)} on '{name}' needs an {nameof(Actor)} " +
                               $"assigned to '{nameof(_target)}'.", this);
                enabled = false;
                return;
            }

            ActionsManager.instance.OnActorDied += HandleActorDied;
        }

        private void OnDestroy() => Unsubscribe();

        private void HandleActorDied(Actor actor)
        {
            if (actor != _target) return;

            Unsubscribe();
            IsCompleted = true;
            OnCompleted?.Invoke();
        }

        private void Unsubscribe()
        {
            if (ActionsManager.instance != null) ActionsManager.instance.OnActorDied -= HandleActorDied;
        }
    }
}
