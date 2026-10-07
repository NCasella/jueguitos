using System.Collections;
using Core;
using Gamemodes;
using TMPro;
using UnityEngine;

namespace UI
{
    public class ModeEnterMessageView : MonoBehaviour
    {
        [SerializeField] private GameMode _mode = GameMode.FIRST_PERSON;
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private TMP_Text _label;
        [SerializeField, TextArea] private string _message = "Your weapons are not welcome here...";
        [SerializeField, Min(0f)] private float _fadeInSeconds = 0.6f;
        [SerializeField, Min(0f)] private float _holdSeconds = 2.5f;
        [SerializeField, Min(0f)] private float _fadeOutSeconds = 1.2f;

        private GameMode _current;
        private Coroutine _showing;

        private void Start()
        {
            _group.alpha = 0f;
            _current = ModeManager.instance.CurrentMode;
            ActionsManager.instance.OnModeChanged += HandleModeChanged;
        }

        private void OnDestroy()
        {
            if (ActionsManager.instance != null) ActionsManager.instance.OnModeChanged -= HandleModeChanged;
        }

        private void HandleModeChanged(GameMode mode)
        {
            var hasEntered = mode != _current && mode == _mode;
            _current = mode;
            if (!hasEntered) return;

            if (_showing != null) StopCoroutine(_showing);
            _showing = StartCoroutine(Show());
        }

        private IEnumerator Show()
        {
            _label.text = _message;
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
