using Core;
using UnityEngine;

namespace Gamemodes
{
    public class ModeManager : MonoBehaviour
    {
        public static ModeManager instance;

        public GameMode CurrentMode { get; private set; }

        [SerializeField] private GameMode _startingMode = GameMode.THIRD_PERSON;
        [SerializeField] private KeyCode _toggleKey = KeyCode.V;

        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
            CurrentMode = _startingMode;   // set before any subscriber's Start() reads it

            // Uncomment when moving to Option B with additive/loaded scenes:
            // DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            // broadcast the initial mode so listeners sync on scene load
            ActionsManager.instance.ActionModeChanged(CurrentMode);
        }

        private void Update()
        {
            if (_toggleKey != KeyCode.None && Input.GetKeyDown(_toggleKey)) Toggle();
        }

        public void Toggle()
        {
            CurrentMode = CurrentMode == GameMode.THIRD_PERSON
                ? GameMode.FIRST_PERSON
                : GameMode.THIRD_PERSON;

            ActionsManager.instance.ActionModeChanged(CurrentMode);
        }
    }
}
