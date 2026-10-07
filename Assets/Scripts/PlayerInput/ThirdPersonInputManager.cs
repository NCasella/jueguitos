using System;
using System.Collections.Generic;
using Actors;
using Commands;
using Core;
using Movement;
using UnityEngine;

namespace PlayerInput
{
    public class ThirdPersonInputManager : InputManager
    {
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

        #region UNITY_EVENTS
        protected override void Start()
        {
            base.Start();
            if (!enabled) return;

            _turn = Player.Turn;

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
        }

        void Update()
        {
            UpdateRunToggle();
            UpdateInteract();

            var equipment = Player.Equipment;
            var aim = Player.Aim;

            bool aiming = equipment != null && equipment.ActiveGun != null && Input.GetKey(_aim);
            bool aimStarted = aiming && aim != null && !aim.IsAiming;
            if (aim != null) aim.SetAiming(aiming);

            if (aiming)
            {
                float pitchDirection = (Input.GetKey(_moveForward) ? 1f : 0f) - (Input.GetKey(_moveBack) ? 1f : 0f);
                if (aim != null) aim.AdjustPitch(pitchDirection, Time.deltaTime);
            }
            else ProcessMovement(_moveMapping, ActiveMovement);

            ProcessMovement(_turnMapping, _turn);
            UpdateAimAssist(aiming, aimStarted);

            if (equipment != null && equipment.ActiveGun != null)
            {
                if (aiming && Input.GetKeyDown(_attack)) EventQueueManager.instance.AddCommand(equipment.AttackCommand);
                if (Input.GetKeyDown(_reload)) EventQueueManager.instance.AddCommand(equipment.ReloadCommand);
            }

            if (Input.GetKeyDown(KeyCode.F11)) ActionsManager.instance.ActionGameOver(true);
            if (Input.GetKeyDown(KeyCode.F12)) ActionsManager.instance.ActionGameOver(false);
        }

        private void OnDisable()
        {
            if (Player != null && Player.AimAssist != null) Player.AimAssist.Cancel();
        }
        #endregion

        private bool IsTurning => Input.GetKey(_moveLeft) || Input.GetKey(_moveRight);
        private bool IsPitching => Input.GetKey(_moveForward) || Input.GetKey(_moveBack);

        private void UpdateAimAssist(bool aiming, bool aimStarted)
        {
            var aimAssist = Player.AimAssist;
            if (aimAssist == null) return;

            if (!aiming || IsTurning) aimAssist.Cancel();
            else if (aimStarted) aimAssist.Begin(Player.Equipment.ActiveGun.Muzzle);

            if (IsPitching) aimAssist.LeavePitchToPlayer();

            aimAssist.Tick();
        }
    }
}
