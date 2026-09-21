using System;
using Items;
using UnityEngine;

namespace Manager
{
    public class ActionsManager: MonoBehaviour
    {
        public static ActionsManager instance;

        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
        }

        public event Action<bool> OnGameOver;
        public void ActionGameOver(bool isVictory)=> OnGameOver?.Invoke(isVictory);

        public event Action<GameMode> OnModeChanged;
        public void ActionModeChanged(GameMode mode) => OnModeChanged?.Invoke(mode);

        public event Action<GameMode, Inventory> OnInventoryChanged;
        public void ActionInventoryChanged(GameMode mode, Inventory inventory) => OnInventoryChanged?.Invoke(mode, inventory);
    }
}
