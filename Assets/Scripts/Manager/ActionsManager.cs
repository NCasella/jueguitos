using System;
using UnityEngine;

namespace Manager
{
    public class ActionsManager: MonoBehaviour
    {
        public static ActionsManager instance;

        private void Awake()
        {
            if (instance != null) Destroy(instance);
            instance = this;
        }

        public event Action<bool> OnGameOver; 
        public void ActionGameOver(bool isVictory)=> OnGameOver?.Invoke(isVictory);
    }
}
