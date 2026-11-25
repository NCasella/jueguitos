using System;
using Core;
using TMPro;
using UnityEngine;

namespace UI
{
    public class NoteView : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _body;
        [SerializeField] private KeyCode[] _closeKeys = { KeyCode.Space, KeyCode.Escape };

        private int _openedOnFrame;

        private void Start()
        {
            ActionsManager.instance.OnNoteRequested += Open;
            _root.SetActive(false);
            enabled = false;
        }

        private void OnDestroy()
        {
            if (ActionsManager.instance != null) ActionsManager.instance.OnNoteRequested -= Open;
        }

        private void Open(string text)
        {
            if (string.IsNullOrWhiteSpace(text) || GameManager.instance.IsPaused) return;

            _body.text = text;
            _root.SetActive(true);
            _openedOnFrame = Time.frameCount;
            enabled = true;
            GameManager.instance.SetPaused(true);
        }

        private void Update()
        {
            if (Time.frameCount == _openedOnFrame) return;
            if (Array.Exists(_closeKeys, Input.GetKeyDown)) Close();
        }

        private void Close()
        {
            _root.SetActive(false);
            enabled = false;
            GameManager.instance.SetPaused(false);
        }
    }
}
