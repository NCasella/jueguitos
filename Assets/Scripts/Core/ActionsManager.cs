using System;
using Actors.AI;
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

        public event Action<IHunter, bool> OnHuntingChanged;
        public void ActionHuntingChanged(IHunter hunter, bool isHunting) => OnHuntingChanged?.Invoke(hunter, isHunting);
    }
}
