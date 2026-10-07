using System;
using System.Collections.Generic;
using Combat.Throwing;
using Commands;
using UnityEngine;

namespace PlayerInput
{
    public class FirstPersonInputManager : InputManager
    {
        [Header("REFERENCES")]
        [SerializeField] private Transform _head;
        [SerializeField] private Thrower _thrower;

        [Header("KEY BINDING - MOVEMENT")]
        [SerializeField] private KeyCode _strafeLeft = KeyCode.A;
        [SerializeField] private KeyCode _strafeRight = KeyCode.D;

        [Header("KEY BINDING - THROW")]
        [SerializeField] private KeyCode _aim = KeyCode.Mouse1;
        [SerializeField] private KeyCode _throw = KeyCode.Mouse0;

        [Header("MOUSE LOOK")]
        [SerializeField] private float _lookSensitivity = 2f;
        [SerializeField] private float _minPitch = -80f;
        [SerializeField] private float _maxPitch = 80f;

        private Dictionary<KeyCode, Func<Vector3>> _moveMapping;
        private float _pitch;

        protected override void Start()
        {
            base.Start();
            if (!enabled) return;

            _moveMapping = new Dictionary<KeyCode, Func<Vector3>>
            {
                { _moveForward, () => Vector3.forward },
                { _moveBack,    () => -Vector3.forward },
                { _strafeLeft,  () => -Vector3.right },
                { _strafeRight, () => Vector3.right }
            };
        }

        private void OnEnable() => SetCursorCaptured(true);

        private void OnDisable()
        {
            SetCursorCaptured(false);
            if (_thrower != null) _thrower.SetAiming(false);
        }

        private static void SetCursorCaptured(bool isCaptured)
        {
            Cursor.lockState = isCaptured ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !isCaptured;
        }

        private void Update()
        {
            Look();
            UpdateRunToggle();
            UpdateInteract();
            UpdateThrow();
            ProcessMovement(_moveMapping, ActiveMovement);
        }

        private void UpdateThrow()
        {
            if (_thrower == null) return;

            _thrower.SetAiming(Input.GetKey(_aim));
            if (_thrower.IsAiming && Input.GetKeyDown(_throw))
                EventQueueManager.instance.AddCommand(new CmdThrow(_thrower));
        }

        private void Look()
        {
            float yaw = Input.GetAxis("Mouse X") * _lookSensitivity;
            float pitchDelta = Input.GetAxis("Mouse Y") * _lookSensitivity;

            Player.transform.Rotate(Vector3.up * yaw);

            _pitch = Mathf.Clamp(_pitch - pitchDelta, _minPitch, _maxPitch);
            _head.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }
    }
}
