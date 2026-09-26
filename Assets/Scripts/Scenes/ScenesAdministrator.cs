using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scenes
{
    public class ScenesAdministrator : MonoBehaviour
    {
        // Pantallas
        private const string MENU = "Menu";
        private const string ENDGAME = "Endgame";
        private const string RAKNING = "Ranking";
        private const string INFO = "Info";

        // Niveles jugables
        private const string LEVEL_1 = "Level_1";
        private const string LEVEL_2 = "Level_2";

        public void LoadMenu() => SceneManager.LoadScene(MENU);
        public void LoadLevelOne() => SceneManager.LoadScene(LEVEL_1);
        public void LoadRanking() => SceneManager.LoadScene(RAKNING);
        public void LoadInfo() => SceneManager.LoadScene(INFO);
        public void QuitGame() => Application.Quit();
    }
}
