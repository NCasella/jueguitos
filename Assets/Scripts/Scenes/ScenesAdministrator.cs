using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scenes
{
    public class ScenesAdministrator : MonoBehaviour
    {
        private const string MENU = "Menu";
        private const string DEATH_SCENE = "DeathScene";
        private const string VICTORY_SCENE = "VictoryScene";
        private const string ASYLUM = "Asylum";
        private const string ASYNC = "Async";

        [SerializeField] private SceneLoadRequest _request;

        public void LoadMenu() => SceneManager.LoadScene(MENU);
        public void LoadAsylum() => LoadWithScreen(ASYLUM);
        public void LoadDeathScene() => SceneManager.LoadScene(DEATH_SCENE);
        public void LoadVictoryScene() => SceneManager.LoadScene(VICTORY_SCENE);
        public void QuitGame() => Application.Quit();

        private void LoadWithScreen(string targetScene)
        {
            _request.Request(targetScene);
            SceneManager.LoadScene(ASYNC);
        }
    }
}
