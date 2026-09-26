using Core;
using Gamemodes;
using Unity.Cinemachine;
using UnityEngine;

namespace Cameras
{
    public class CameraSwitcher : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera _firstPersonCamera;
        [SerializeField] private int _firstPersonPriority = 100;
        [SerializeField] private int _inactivePriority = 0;

        private void Start()
        {
            ActionsManager.instance.OnModeChanged += Apply;
            Apply(ModeManager.instance.CurrentMode);
        }

        private void OnDestroy()
        {
            if (ActionsManager.instance != null)
                ActionsManager.instance.OnModeChanged -= Apply;
        }

        private void Apply(GameMode mode)
        {
            _firstPersonCamera.Priority = mode == GameMode.FIRST_PERSON
                ? _firstPersonPriority
                : _inactivePriority;
        }
    }
}
