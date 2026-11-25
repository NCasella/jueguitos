using System;
using Audio;
using Core;
using Gamemodes;
using Interaction;
using Movement;
using Objectives;
using UnityEngine;

namespace Elevators
{
    [RequireComponent(typeof(InteractionZone))]
    public class ElevatorButton : MonoBehaviour, IConditionalInteractable
    {
        [SerializeField] private GameObject _repair;
        [SerializeField] private GameObject _rider;
        [SerializeField] private Transform _destination;
        [SerializeField] private SoundEvent _rideSound;
        [SerializeField] private GameMode _arrivalMode;

        private IObjective _repairPuzzle;
        private IWarpable _warpable;

        public event Action OnAvailabilityChanged;

        public bool IsAvailable => _repairPuzzle != null && _repairPuzzle.IsCompleted;

        private void Awake()
        {
            _repairPuzzle = _repair != null ? _repair.GetComponent<IObjective>() : null;
            _warpable = _rider != null ? _rider.GetComponent<IWarpable>() : null;

            if (_repairPuzzle == null || _warpable == null || _destination == null)
            {
                Debug.LogError($"{nameof(ElevatorButton)} on '{name}' needs an {nameof(IObjective)} on '{nameof(_repair)}', " +
                               $"an {nameof(IWarpable)} on '{nameof(_rider)}' and a '{nameof(_destination)}'.", this);
                _repairPuzzle = null;
                enabled = false;
                return;
            }

            _repairPuzzle.OnCompleted += HandleRepaired;
        }

        private void OnDestroy()
        {
            if (_repairPuzzle != null) _repairPuzzle.OnCompleted -= HandleRepaired;
        }

        public void Interact()
        {
            if (!IsAvailable) return;

            _warpable.WarpTo(_destination.position, _destination.rotation);
            AudioManager.instance.Play(_rideSound, _destination.position);
            ModeManager.instance.SwitchTo(_arrivalMode);
        }

        private void HandleRepaired() => OnAvailabilityChanged?.Invoke();
    }
}
