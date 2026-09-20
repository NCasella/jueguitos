using Unity.Cinemachine;
using UnityEngine;

namespace Manager
{
    [RequireComponent(typeof(Collider))]
    public class CameraZone : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera _camera;
        [SerializeField] private int _activePriority = 10;
        [SerializeField] private int _inactivePriority = 0;

        private static CameraZone _active;

        private void OnTriggerEnter(Collider other)
        {
            if (_active == this) return;
            if (_active != null) _active.Deactivate();

            _camera.Priority = _activePriority;
            _active = this;
        }

        private void Deactivate() => _camera.Priority = _inactivePriority;
    }
}
