using System;
using System.Collections.Generic;
using Commands;
using Core;
using Gamemodes;
using Movement;
using UnityEngine;

namespace PlayerInput
{
    public abstract class MovementInputManager : ModeBehaviour
    {
        [Header("KEY BINDING - MOVEMENT")]
        [SerializeField] protected KeyCode _moveForward = KeyCode.W;
        [SerializeField] protected KeyCode _moveBack = KeyCode.S;
        [SerializeField] protected KeyCode _triggerRun = KeyCode.LeftShift;

        private IMovable _walk;
        private IMovable _run;
        private IMovable _activeMovement;

        protected IMovable ActiveMovement => _activeMovement;

        protected override void Start()
        {
            base.Start();

            _walk = GetComponent<Walk>();
            _run = GetComponent<Run>();
            _activeMovement = _walk;

            ActionsManager.instance.OnGameOver += OnGameOver;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            if (ActionsManager.instance != null) ActionsManager.instance.OnGameOver -= OnGameOver;
        }

        private void OnGameOver(bool isVictory) => enabled = false;

        protected void UpdateRunToggle()
        {
            if (Input.GetKeyDown(_triggerRun)) _activeMovement = _run;
            if (Input.GetKeyUp(_triggerRun)) _activeMovement = _walk;
        }

        protected void ProcessMovement(Dictionary<KeyCode, Func<Vector3>> mapping, IMovable movable)
        {
            foreach (var entry in mapping)
                if (Input.GetKey(entry.Key))
                    EventQueueManager.instance.AddCommand(new CmdPlayerMove(movable, entry.Value));
        }
    }
}
