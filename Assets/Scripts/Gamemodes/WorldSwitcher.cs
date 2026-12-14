using Core;
using UnityEngine;

namespace Gamemodes
{
    public class WorldSwitcher : MonoBehaviour
    {
        [SerializeField] private GameObject _thirdPersonWorld;
        [SerializeField] private GameObject _firstPersonWorld;

        public GameObject ThirdPersonWorld => _thirdPersonWorld;
        public GameObject FirstPersonWorld => _firstPersonWorld;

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
            bool isFirstPerson = mode == GameMode.FIRST_PERSON;
            _firstPersonWorld.SetActive(isFirstPerson);
            _thirdPersonWorld.SetActive(!isFirstPerson);
            // NOTE: SetActive re-enables the SAME objects, so state carries over.
            // For a true "reset each swap", make the two fields prefabs and
            // Destroy the old instance + Instantiate a fresh one here instead.
        }
    }
}
