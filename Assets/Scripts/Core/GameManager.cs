using System.Collections;
using Actors;
using Scenes;
using UnityEngine;

namespace Core
{
    public class GameManager:MonoBehaviour
    {
        static public GameManager instance;

        [SerializeField] private ScenesAdministrator _scenes;
        [SerializeField] private float _gameOverDelaySeconds = 2.5f;

        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
        }
        
        private bool _isGameOver;
        private bool _isVictory;

        public bool IsPaused { get; private set; }

        public void SetPaused(bool paused)
        {
            if (_isGameOver || IsPaused == paused) return;

            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            ActionsManager.instance.ActionPauseChanged(paused);
        }

        public void QuitToMenu()
        {
            SetPaused(false);
            _scenes.LoadMenu();
        }
        private void GameoverSubscribe() => ActionsManager.instance.OnGameOver += OnGameOver;
        private void GameoverUnsubscribe() => ActionsManager.instance.OnGameOver -= OnGameOver;
        private void ActorDiedSubscribe() => ActionsManager.instance.OnActorDied += OnActorDied;
        private void ActorDiedUnsubscribe() => ActionsManager.instance.OnActorDied -= OnActorDied;

        private void OnDestroy()
        {
            GameoverUnsubscribe();
            ActorDiedUnsubscribe();
        }

        private void Start()
        {
            GameoverSubscribe();
            ActorDiedSubscribe();
        }

        private void OnGameOver(bool isVictory)
        {
            if (_isGameOver) return;

            if (IsPaused) SetPaused(false);
            _isGameOver = true;
            _isVictory = isVictory;
            StartCoroutine(LoadEndSceneAfterDelay());
        }

        private IEnumerator LoadEndSceneAfterDelay()
        {
            yield return new WaitForSecondsRealtime(_gameOverDelaySeconds);

            if (_isVictory) _scenes.LoadVictoryScene();
            else _scenes.LoadDeathScene();
        }

        private void OnActorDied(Actor actor)
        {
            if (_isGameOver || actor is not Player) return;

            ActionsManager.instance.ActionGameOver(false);
        }

    }
    
}