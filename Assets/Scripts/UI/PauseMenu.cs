using Core;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _quitToMenuButton;
        [SerializeField] private KeyCode _toggle = KeyCode.Escape;

        private bool _isOpen;
        private bool _isControlSuspended;
        private int _otherScreenClosedOnFrame = -1;

        private void Awake()
        {
            _resumeButton.onClick.AddListener(Resume);
            _quitToMenuButton.onClick.AddListener(QuitToMenu);
        }

        private void Start()
        {
            ActionsManager.instance.OnPauseChanged += HandlePauseChanged;
            ActionsManager.instance.OnPlayerControlSuspended += HandleControlSuspended;
            _root.SetActive(false);
        }

        private void OnDestroy()
        {
            if (ActionsManager.instance == null) return;

            ActionsManager.instance.OnPauseChanged -= HandlePauseChanged;
            ActionsManager.instance.OnPlayerControlSuspended -= HandleControlSuspended;
        }

        private void Update()
        {
            if (!Input.GetKeyDown(_toggle) || Time.frameCount == _otherScreenClosedOnFrame) return;

            if (_isOpen) Resume();
            else if (!GameManager.instance.IsPaused && !_isControlSuspended) Open();
        }

        private void Open()
        {
            GameManager.instance.SetPaused(true);
            if (!GameManager.instance.IsPaused) return;

            _isOpen = true;
            _root.SetActive(true);
        }

        private void Resume()
        {
            _isOpen = false;
            _root.SetActive(false);
            GameManager.instance.SetPaused(false);
        }

        private void QuitToMenu()
        {
            _isOpen = false;
            GameManager.instance.QuitToMenu();
        }

        private void HandlePauseChanged(bool isPaused)
        {
            if (!isPaused && !_isOpen) _otherScreenClosedOnFrame = Time.frameCount;
        }

        private void HandleControlSuspended(bool isSuspended)
        {
            _isControlSuspended = isSuspended;
            if (!isSuspended) _otherScreenClosedOnFrame = Time.frameCount;
        }
    }
}
