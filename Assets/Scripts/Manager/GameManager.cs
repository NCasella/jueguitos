using UnityEngine;

namespace Manager
{
    public class GameManager:MonoBehaviour
    {
        static public GameManager instance;

        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
        }
        
        private bool _isGameOver;
        private bool _isVictory;
        private bool IsGamePaused { get; set; }
        private void GameoverSubscribe() => ActionsManager.instance.OnGameOver += OnGameOver;
        private void GameoverUnsubscribe() => ActionsManager.instance.OnGameOver -= OnGameOver;
        
        private void OnDestroy()
        {
            GameoverUnsubscribe();
        }

        private void Start()
        {
            GameoverSubscribe();
        }

        private void Update()
        {
            if(Input.GetKeyDown(KeyCode.Escape)) IsGamePaused = !IsGamePaused;
        }

        private void OnGameOver(bool isVictory)
        {
            _isGameOver = true;
            _isVictory = isVictory;
        }

    }
    
}