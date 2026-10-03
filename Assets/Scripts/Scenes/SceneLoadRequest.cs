using System;
using UnityEngine;

namespace Scenes
{
    [CreateAssetMenu(fileName = "SceneLoadRequest", menuName = "Scenes/Scene Load Request")]
    public class SceneLoadRequest : ScriptableObject
    {
        [NonSerialized] private string _targetScene;

        public void Request(string sceneName) => _targetScene = sceneName;

        public string Consume()
        {
            string sceneName = _targetScene;
            _targetScene = null;
            return sceneName;
        }
    }
}
