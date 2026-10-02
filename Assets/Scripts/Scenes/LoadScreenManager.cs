using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scenes
{
    public class LoadScreenManager : MonoBehaviour
    {
        private const float READY_PROGRESS = 0.9f;

        [SerializeField] private SceneLoadRequest _request;
        [SerializeField] private string _fallbackScene = "Asylum";
        [SerializeField] private float _minimumDisplaySeconds = 1f;

        private IEnumerator Start()
        {
            AsyncOperation loading = SceneManager.LoadSceneAsync(ResolveTargetScene());
            loading.allowSceneActivation = false;

            float elapsed = 0f;
            while (loading.progress < READY_PROGRESS || elapsed < _minimumDisplaySeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            loading.allowSceneActivation = true;
        }



        private string ResolveTargetScene()
        {
            string requested = _request.Consume();
            return string.IsNullOrEmpty(requested) ? _fallbackScene : requested;
        }
    }
}
