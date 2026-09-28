using System;
using System.Collections.Generic;
using Actors;
using Commands;
using Core;
using Inventory;
using Inventory.Items;
using Movement;
using UnityEngine;

namespace PlayerInput
{
    public class PlayerInputManager : MovementInputManager
    {
        [Header("REFERENCES")]
        [SerializeField] private Equipment _equipment;
        [SerializeField] private AimState _aimState;

        private IMovable _turn;

        private Dictionary<KeyCode, Func<Vector3>> _moveMapping;
        private Dictionary<KeyCode, Func<Vector3>> _turnMapping;

        [Header("KEY BINDING - MOVEMENT")]
        [SerializeField] private KeyCode _moveLeft = KeyCode.A;
        [SerializeField] private KeyCode _moveRight = KeyCode.D;

        [Header("KEY BINDING - WEAPONS")]
        [SerializeField] private KeyCode _attack = KeyCode.Mouse0;
        [SerializeField] private KeyCode _aim = KeyCode.Mouse1;
        [SerializeField] private KeyCode _reload = KeyCode.R;

        [SerializeField] private KeyCode _nextItem = KeyCode.E;
        [SerializeField] private KeyCode _previousItem = KeyCode.Q;
        [Header("KEY BINDING - INVENTORY")]
        [SerializeField] private KeyCode _useItem = KeyCode.F;

        private PlayerInventory _inventory;

        #region UNITY_EVENTS
        protected override void Start()
        {
            base.Start();

            _turn = GetComponent<Turn>();
            if (_aimState == null) _aimState = GetComponentInParent<AimState>();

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

            UpdateRunToggle();

            bool aiming = _equipment != null && _equipment.ActiveGun != null && Input.GetKey(_aim);
            if (_aimState != null) _aimState.SetAiming(aiming);

            if (aiming)
            {
                float pitchDirection = (Input.GetKey(_moveForward) ? 1f : 0f) - (Input.GetKey(_moveBack) ? 1f : 0f);
                if (_aimState != null) _aimState.AdjustPitch(pitchDirection, Time.deltaTime);
            }
            else ProcessMovement(_moveMapping, ActiveMovement);

            ProcessMovement(_turnMapping, _turn);

            if (_equipment != null && _equipment.ActiveGun != null)
            {
                if (aiming && Input.GetKeyDown(_attack)) EventQueueManager.instance.AddCommand(_equipment.AttackCommand);
                if (Input.GetKeyDown(_reload)) EventQueueManager.instance.AddCommand(_equipment.ReloadCommand);
            }

            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (_inventory != null)
            {
                if (scroll > 0f || Input.GetKeyDown(_nextItem)) _inventory.Select(_inventory.SelectedIndex + 1);
                if (scroll < 0f || Input.GetKeyDown(_previousItem)) _inventory.Select(_inventory.SelectedIndex - 1);
                if (Input.GetKeyDown(_useItem)) _inventory.UseSelected();
            }

            if (Input.GetKeyDown(KeyCode.F11)) ActionsManager.instance.ActionGameOver(true);
            if (Input.GetKeyDown(KeyCode.F12)) ActionsManager.instance.ActionGameOver(false);
        }
        #endregion
    }
}
