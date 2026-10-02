using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scenes
{
    public class ScenesAdministrator : MonoBehaviour
    {
        private const string MENU = "Menu";
        private const string ENDGAME = "Endgame";
        private const string ASYLUM = "Asylum";
        private const string ASYNC = "Async";

        [SerializeField] private SceneLoadRequest _request;

        public void LoadMenu() => SceneManager.LoadScene(MENU);
        public void LoadAsylum() => LoadWithScreen(ASYLUM);
        public void QuitGame() => Application.Quit();

        private void LoadWithScreen(string targetScene)
        {
            _request.Request(targetScene);
            SceneManager.LoadScene(ASYNC);
        }
    }
}
