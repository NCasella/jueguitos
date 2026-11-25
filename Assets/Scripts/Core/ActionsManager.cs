using System;
using Actors;
using Actors.AI;
using Inventory;
using Puzzles;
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

        public event Action<bool> OnPauseChanged;
        public void ActionPauseChanged(bool isPaused) => OnPauseChanged?.Invoke(isPaused);

        public event Action<IHunter, bool> OnHuntingChanged;
        public void ActionHuntingChanged(IHunter hunter, bool isHunting) => OnHuntingChanged?.Invoke(hunter, isHunting);

        public event Action<Actor> OnActorHurt;
        public void ActionActorHurt(Actor actor) => OnActorHurt?.Invoke(actor);

        public event Action<Actor> OnActorDied;
        public void ActionActorDied(Actor actor) => OnActorDied?.Invoke(actor);

        public event Action<ICodeLock> OnCodeEntryRequested;
        public void ActionCodeEntryRequested(ICodeLock codeLock) => OnCodeEntryRequested?.Invoke(codeLock);

        public event Action<bool> OnPlayerControlSuspended;
        public void ActionPlayerControlSuspended(bool isSuspended) => OnPlayerControlSuspended?.Invoke(isSuspended);

        public event Action<string> OnMessageRequested;
        public void ActionMessageRequested(string message) => OnMessageRequested?.Invoke(message);

        public event Action<string> OnNoteRequested;
        public void ActionNoteRequested(string text) => OnNoteRequested?.Invoke(text);
    }
}
