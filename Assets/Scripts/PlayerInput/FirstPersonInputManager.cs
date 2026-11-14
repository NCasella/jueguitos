using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerInput
{
    public class FirstPersonInputManager : InputManager
    {
        [Header("REFERENCES")]
        [SerializeField] private Transform _head;

        [Header("KEY BINDING - MOVEMENT")]
        [SerializeField] private KeyCode _strafeLeft = KeyCode.A;
        [SerializeField] private KeyCode _strafeRight = KeyCode.D;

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

        protected override void OnDisable()
        {
            base.OnDisable();
            SetCursorCaptured(false);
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
            UpdateHand();
            ProcessMovement(_moveMapping, ActiveMovement);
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
