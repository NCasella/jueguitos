using System;
using System.Collections.Generic;
using Strategy.Commands;
using Strategy.Movement;
using UnityEngine;

namespace Manager
{
    public class FirstPersonInputManager : ModeBehaviour
    {
        [Header("REFERENCES")]
        [SerializeField] private Transform _head;

        [Header("KEY BINDING - MOVEMENT")]
        [SerializeField] private KeyCode _moveForward = KeyCode.W;
        [SerializeField] private KeyCode _moveBack = KeyCode.S;
        [SerializeField] private KeyCode _strafeLeft = KeyCode.A;
        [SerializeField] private KeyCode _strafeRight = KeyCode.D;
        [SerializeField] private KeyCode _triggerRun = KeyCode.LeftShift;

        [Header("MOUSE LOOK")]
        [SerializeField] private float _lookSensitivity = 2f;
        [SerializeField] private float _minPitch = -80f;
        [SerializeField] private float _maxPitch = 80f;

        private IMovable _walk;
        private IMovable _run;
        private IMovable _activeMovement;

        private Dictionary<KeyCode, Func< Vector3>> _moveMapping;
        private float _pitch;

        protected override void Start()
        {
            base.Start();

            _walk = GetComponent<Walk>();
            _run = GetComponent<Run>();
            _activeMovement = _walk;

            _moveMapping = new Dictionary<KeyCode, Func<Vector3>>
            {
                { _moveForward,()=> Vector3.forward },
                { _moveBack,   ()=> -Vector3.forward },
                { _strafeLeft, ()=> -Vector3.right },
                { _strafeRight,()=> Vector3.right }
            };
        }

        protected override void OnModeApplied(bool isActive)
        {
            Cursor.lockState = isActive ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !isActive;
        }

        private void Update()
        {
            if (!IsActive) return;

            Look();
            MoveRequests();
        }

        private void Look()
        {
            float yaw = Input.GetAxis("Mouse X") * _lookSensitivity;
            float pitchDelta = Input.GetAxis("Mouse Y") * _lookSensitivity;

            transform.Rotate(Vector3.up * yaw);

            _pitch = Mathf.Clamp(_pitch - pitchDelta, _minPitch, _maxPitch);
            _head.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private void MoveRequests()
        {
            if (Input.GetKeyDown(_triggerRun)) _activeMovement = _run;
            if (Input.GetKeyUp(_triggerRun)) _activeMovement = _walk;

            foreach (var entry in _moveMapping)
                if (Input.GetKey(entry.Key))
                    EventQueueManager.instance.AddCommand(new CmdPlayerMove(_activeMovement, entry.Value));
        }
    }
}
