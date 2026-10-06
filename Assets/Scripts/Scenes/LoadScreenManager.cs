using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Scenes
{
    public class LoadScreenManager : MonoBehaviour
    {
        private const float READY_PROGRESS = 0.9f;

        [SerializeField] private SceneLoadRequest _request;
        [SerializeField] private string _fallbackScene = "Asylum";
        [SerializeField] private float _minimumDisplaySeconds = 1f;

        [Tooltip("Opcional: si esta asignado, la escena espera a que lo aprieten en vez de avanzar sola.")]
        [SerializeField] private Button _continueButton;

        private IEnumerator Start()
        {
            if (_continueButton != null) _continueButton.gameObject.SetActive(false);

            AsyncOperation loading = SceneManager.LoadSceneAsync(ResolveTargetScene());
            loading.allowSceneActivation = false;

            float elapsed = 0f;
            while (loading.progress < READY_PROGRESS || elapsed < _minimumDisplaySeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            if (_continueButton == null)
            {
                loading.allowSceneActivation = true;
                yield break;
            }

            OfferContinue(() => loading.allowSceneActivation = true);
        }

        private void OfferContinue(UnityAction proceed)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            _continueButton.onClick.AddListener(proceed);
            _continueButton.gameObject.SetActive(true);
            _continueButton.Select();
        }

        private string ResolveTargetScene()
        {
            string requested = _request.Consume();
            return string.IsNullOrEmpty(requested) ? _fallbackScene : requested;
        }
    }
}
