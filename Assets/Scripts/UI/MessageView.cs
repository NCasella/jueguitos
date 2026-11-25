using System.Collections;
using Core;
using TMPro;
using UnityEngine;

namespace UI
{
    public class MessageView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private TMP_Text _label;
        [SerializeField, Min(0f)] private float _fadeInSeconds = 0.3f;
        [SerializeField, Min(0f)] private float _holdSeconds = 2.5f;
        [SerializeField, Min(0f)] private float _fadeOutSeconds = 0.8f;

        private Coroutine _showing;

        private void Start()
        {
            _group.alpha = 0f;
            ActionsManager.instance.OnMessageRequested += Show;
        }

        private void OnDestroy()
        {
            if (ActionsManager.instance != null) ActionsManager.instance.OnMessageRequested -= Show;
        }

        private void Show(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;

            if (_showing != null) StopCoroutine(_showing);
            _showing = StartCoroutine(Display(message));
        }

        private IEnumerator Display(string message)
        {
            _label.text = message;
            yield return Fade(_group.alpha, 1f, _fadeInSeconds);
            yield return new WaitForSecondsRealtime(_holdSeconds);
            yield return Fade(1f, 0f, _fadeOutSeconds);
            _showing = null;
        }

        private IEnumerator Fade(float from, float to, float seconds)
        {
            for (var elapsed = 0f; elapsed < seconds; elapsed += Time.unscaledDeltaTime)
            {
                _group.alpha = Mathf.Lerp(from, to, elapsed / seconds);
                yield return null;
            }

            _group.alpha = to;
        }
    }
}
