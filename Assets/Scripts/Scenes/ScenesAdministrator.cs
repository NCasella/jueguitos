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

        // Niveles jugables
        private const string ASYLUM = "Asylum";

        public void LoadMenu() => SceneManager.LoadScene(MENU);
        public void LoadAsylum() => SceneManager.LoadScene(ASYLUM);
        public void QuitGame() => Application.Quit();
    }
}
