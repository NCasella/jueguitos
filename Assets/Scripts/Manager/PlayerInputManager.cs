using System;
using System.Collections.Generic;
using System.Linq;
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

        // WEAPONS PROPERTIES
        [Header("PROPERTIES - WEAPONS")]
        private Gun _gun; // gun actual equipada
        [SerializeField] private Gun[] _guns;
        private int _gunIndex;

        // WEAPONS COMMANDS
        private CmdAttack _cmdAttack;
        private CmdReload _cmdReload;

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
        [SerializeField] private KeyCode _store = KeyCode.T;
        [SerializeField] private KeyCode _nextWeapon = KeyCode.E;
        [SerializeField] private KeyCode _previousWeapon = KeyCode.Q;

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

            EquipGun(0);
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
            if (Input.GetMouseButtonDown(0)) EventQueueManager.instance.AddCommand(_cmdAttack);
            if (Input.GetKeyDown(_reload)) EventQueueManager.instance.AddCommand(_cmdReload);
            if (Input.GetKeyDown(_nextWeapon)) NextWeapon();
            if (Input.GetKeyDown(_previousWeapon)) PreviousWeapon();

            
            // Rueda del mouse
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if(scroll > 0f) EquipGun(_gunIndex + 1);
            if(scroll < 0f) EquipGun(_gunIndex - 1);

            // Teclas numericas 1..9 para seleccion directa
            for (int i = 0; i < _guns.Length && i < 9; i++)
                if (Input.GetKeyDown(KeyCode.Alpha1 + i)) EquipGun(i);
            // ENDGAME REQUESTS
            if (Input.GetKeyDown(KeyCode.F11)) ActionsManager.instance.ActionGameOver(true);
            if (Input.GetKeyDown(KeyCode.F12)) ActionsManager.instance.ActionGameOver(false);
        }
        #endregion

        #region PRIVATE_METHDOS
        private void NextWeapon() 
        { 
            _gunIndex = (_gunIndex + 1) < _guns.Count() ? _gunIndex + 1 : 0;
            Debug.Log($"Next Weapon: {_gunIndex}");
            EquipGun(_gunIndex);
        }

        private void PreviousWeapon() 
        {
            _gunIndex = (_gunIndex - 1) >= 0 ? _gunIndex - 1 : _guns.Count()-1;
            Debug.Log($"Previous Weapon: {_gunIndex}");
            EquipGun(_gunIndex);
        }

        private void EquipGun(int index)
        {
            if (_guns == null || _guns.Length == 0) return;

            _gunIndex = ((index % _guns.Length) + _guns.Length) % _guns.Length;

            for (int i = 0; i < _guns.Length; i++)
            {
                if (_guns[i] == null) continue;
                if (i == _gunIndex) _guns[i].Equip();
                else _guns[i].Unequip();
            }

            _gun = _guns[_gunIndex];
            _cmdAttack = new CmdAttack(_gun);
            _cmdReload = new CmdReload(_gun);
        }

        #endregion
    }
}
