using System;
using Inventory;
using UnityEngine;

namespace Core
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

        public event Action<GameMode, PlayerInventory> OnInventoryChanged;
        public void ActionInventoryChanged(GameMode mode, PlayerInventory inventory) => OnInventoryChanged?.Invoke(mode, inventory);
    }
}
