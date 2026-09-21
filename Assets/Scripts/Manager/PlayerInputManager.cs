using System;
using System.Collections.Generic;
using System.Linq;
using Items;
using Strategy.Commands;
using UnityEngine;
using Manager;
using Strategy.Movement;

namespace Manager
{
    public class PlayerInputManager : ModeBehaviour
    {
        // Manager -> leer un imput -> administrarlo -> derivar a estrategia correspondiente

        // MOVEMENT PROPERTIES
        private IMovable _walk;
        private IMovable _run;
        private IMovable _turn;
        private IMovable _activeMovement;

        private Dictionary<KeyCode, Func<Vector3>> _moveMapping;
        private Dictionary<KeyCode, Func<Vector3>> _turnMapping;

        // MOVEMENT COMMANDS
        private CmdPlayerMove _cmdWalkForward;
        private CmdPlayerMove _cmdWalkBack;
        private CmdPlayerMove _cmdTurnLeft;
        private CmdPlayerMove _cmdTurnRight;

        // KEY BINDINGS -> MOVEMENT
        [Header("KEY BINDING - MOVEMENT")]
        [SerializeField] private KeyCode _moveForward = KeyCode.W;
        [SerializeField] private KeyCode _moveBack = KeyCode.S;
        [SerializeField] private KeyCode _moveLeft = KeyCode.A;
        [SerializeField] private KeyCode _moveRight = KeyCode.D;
        [SerializeField] private KeyCode _triggerRun = KeyCode.LeftShift;

        // KEY BINDINGS -> WEAPONS
        [Header("KEY BINDING - WEAPONS")]
        [SerializeField] private KeyCode _attack = KeyCode.Mouse0;
        [SerializeField] private KeyCode _reload = KeyCode.R;

        [SerializeField] private KeyCode _nextItem = KeyCode.E;
        [SerializeField] private KeyCode _previousItem = KeyCode.Q;
        [Header("KEY BINDING - INVENTORY")]
        [SerializeField] private KeyCode _useItem = KeyCode.F;

        private Inventory _inventory;

        #region UNITY_EVENTS
        protected override void Start()
        {
            base.Start();

            // Movement Strategies
            _walk = GetComponent<Walk>();
            _run = GetComponent<Run>();
            _turn = GetComponent<Turn>();
            _activeMovement = _walk;

            _moveMapping = new Dictionary<KeyCode, Func<Vector3>>
            {
                { _moveForward, () => Vector3.forward },
                { _moveBack,    () => -Vector3.forward }
            };

            _turnMapping = new Dictionary<KeyCode, Func<Vector3>>
            {
                { _moveLeft,    () => -Vector3.up },
                { _moveRight,   () => Vector3.up }
            };

            _inventory = InventoryManager.instance.GetBag(ActiveMode);
        }

        void Update()
        {
            if (!IsActive) return;

            // MOVEMENT REQUESTS
            //if (Input.GetKey(_moveForward)) EventQueueManager.instance.AddMoveCommand(_cmdWalkForward);
            //if (Input.GetKey(_moveBack)) EventQueueManager.instance.AddMoveCommand(_cmdWalkBack);

            //if (Input.GetKey(_moveLeft)) EventQueueManager.instance.AddMoveCommand(_cmdTurnLeft);
            //if (Input.GetKey(_moveRight)) EventQueueManager.instance.AddMoveCommand(_cmdTurnRight);

            if (Input.GetKeyDown(_triggerRun)) _activeMovement = _run;
            if (Input.GetKeyUp(_triggerRun)) _activeMovement = _walk;

            foreach (var key in _moveMapping.Where(key => Input.GetKey(key.Key)))
                EventQueueManager.instance.AddCommand(new CmdPlayerMove(_activeMovement, key.Value));

            foreach (var key in _turnMapping.Where(key => Input.GetKey(key.Key)))
                EventQueueManager.instance.AddCommand(new CmdPlayerMove(_turn, key.Value));

            // WEAOPONS REQUESTS
            var equipment = Equipment.instance;
            if (equipment != null && equipment.ActiveGun != null)
            {
                if (Input.GetMouseButtonDown(0)) EventQueueManager.instance.AddCommand(equipment.AttackCommand);
                if (Input.GetKeyDown(_reload)) EventQueueManager.instance.AddCommand(equipment.ReloadCommand);
            }

            // Rueda del mouse
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (_inventory != null)
            {
                if (scroll > 0f || Input.GetKeyDown(_nextItem)) _inventory.Select(_inventory.SelectedIndex + 1);
                if (scroll < 0f || Input.GetKeyDown(_previousItem)) _inventory.Select(_inventory.SelectedIndex - 1);
                if (Input.GetKeyDown(_useItem)) _inventory.UseSelected();
            }

            // ENDGAME REQUESTS
            if (Input.GetKeyDown(KeyCode.F11)) ActionsManager.instance.ActionGameOver(true);
            if (Input.GetKeyDown(KeyCode.F12)) ActionsManager.instance.ActionGameOver(false);
        }
        #endregion
    }
}
