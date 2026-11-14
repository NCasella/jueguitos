using System;
using System.Collections.Generic;
using Actors;
using Commands;
using Core;
using Inventory;
using Movement;
using UnityEngine;

namespace PlayerInput
{
    public abstract class InputManager : MonoBehaviour
    {
        [SerializeField] private Player _player;

        [Header("KEY BINDING - MOVEMENT")]
        [SerializeField] protected KeyCode _moveForward = KeyCode.W;
        [SerializeField] protected KeyCode _moveBack = KeyCode.S;
        [SerializeField] protected KeyCode _triggerRun = KeyCode.LeftShift;

        [Header("KEY BINDING - INTERACTION")]
        [SerializeField] private KeyCode _interact = KeyCode.Space;

        [Header("KEY BINDING - HAND")]
        [SerializeField] private KeyCode _aim = KeyCode.Mouse1;
        [SerializeField] private KeyCode _primary = KeyCode.Mouse0;
        [SerializeField] private KeyCode _reload = KeyCode.R;

        private IEquipment _hand;
        private IMovable _activeMovement;
        private bool _isGameOver;
        private bool _isSuspended;
        private bool _isPaused;

        protected Player Player => _player;
        protected IEquipment Hand => _hand;
        protected IMovable ActiveMovement => _activeMovement;

        protected virtual void Start()
        {
            if (_player == null)
            {
                Debug.LogError($"{nameof(InputManager)} on '{name}' has no {nameof(Player)} to drive.", this);
                enabled = false;
                return;
            }

            _activeMovement = _player.Walk;
            _hand = GetComponentInParent<IEquipment>();

            ActionsManager.instance.OnGameOver += OnGameOver;
            ActionsManager.instance.OnPlayerControlSuspended += OnControlSuspended;
            ActionsManager.instance.OnPauseChanged += OnPauseChanged;
        }

        protected virtual void OnDestroy()
        {
            if (ActionsManager.instance == null) return;

            ActionsManager.instance.OnGameOver -= OnGameOver;
            ActionsManager.instance.OnPlayerControlSuspended -= OnControlSuspended;
            ActionsManager.instance.OnPauseChanged -= OnPauseChanged;
        }

        protected virtual void OnDisable()
        {
            if (_hand != null) _hand.SetAiming(false);
        }

        private void OnGameOver(bool isVictory)
        {
            _isGameOver = true;
            RefreshEnabled();
        }

        private void OnControlSuspended(bool isSuspended)
        {
            _isSuspended = isSuspended;
            RefreshEnabled();
        }

        private void OnPauseChanged(bool isPaused)
        {
            _isPaused = isPaused;
            RefreshEnabled();
        }

        private void RefreshEnabled() => enabled = !_isGameOver && !_isSuspended && !_isPaused;

        protected void UpdateRunToggle()
        {
            if (Input.GetKeyDown(_triggerRun)) _activeMovement = _player.Run;
            if (Input.GetKeyUp(_triggerRun)) _activeMovement = _player.Walk;
        }

        protected void UpdateInteract()
        {
            var interactor = _player.Interactor;
            if (!Input.GetKeyDown(_interact) || !interactor.HasTarget) return;

            EventQueueManager.instance.AddCommand(new CmdInteract(interactor));
        }

        protected bool UpdateHand()
        {
            if (_hand == null) return false;

            _hand.SetAiming(Input.GetKey(_aim));
            if (Input.GetKeyDown(_primary)) EventQueueManager.instance.AddCommand(new CmdPrimaryAction(_hand));
            if (Input.GetKeyDown(_reload)) EventQueueManager.instance.AddCommand(new CmdReload(_hand));

            return _hand.IsAiming;
        }

        protected void ProcessMovement(Dictionary<KeyCode, Func<Vector3>> mapping, IMovable movable)
        {
            foreach (var entry in mapping)
                if (Input.GetKey(entry.Key))
                    EventQueueManager.instance.AddCommand(new CmdPlayerMove(movable, entry.Value));
        }
    }
}
