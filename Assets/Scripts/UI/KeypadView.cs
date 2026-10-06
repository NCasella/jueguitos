using System.Text;
using Core;
using Puzzles;
using TMPro;
using UnityEngine;

namespace UI
{
    public class KeypadView : MonoBehaviour
    {
        private const char Erase = '\b';

        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _display;
        [SerializeField] private char _emptyDigit = '_';
        [SerializeField] private KeyCode _cancel = KeyCode.Escape;

        private readonly StringBuilder _entry = new();
        private ICodeLock _lock;

        private void Start()
        {
            ActionsManager.instance.OnCodeEntryRequested += Open;
            _root.SetActive(false);
            enabled = false;
        }

        private void OnDestroy()
        {
            if (ActionsManager.instance != null) ActionsManager.instance.OnCodeEntryRequested -= Open;
        }

        private void Open(ICodeLock codeLock)
        {
            _lock = codeLock;
            _entry.Clear();
            _root.SetActive(true);
            enabled = true;
            ActionsManager.instance.ActionPlayerControlSuspended(true);
            Redraw();
        }

        private void Update()
        {
            if (Input.GetKeyDown(_cancel))
            {
                Close();
                return;
            }

            foreach (var key in Input.inputString)
            {
                if (_lock == null) return;
                Type(key);
            }
        }

        private void Type(char key)
        {
            if (char.IsDigit(key)) _entry.Append(key);
            else if (key == Erase && _entry.Length > 0) _entry.Length--;
            else return;

            if (_entry.Length < _lock.CodeLength) Redraw();
            else Submit();
        }

        private void Submit()
        {
            if (_lock.TrySubmit(_entry.ToString()))
            {
                Close();
                return;
            }

            _entry.Clear();
            Redraw();
        }

        private void Close()
        {
            _lock = null;
            _root.SetActive(false);
            enabled = false;
            ActionsManager.instance.ActionPlayerControlSuspended(false);
        }

        private void Redraw()
        {
            var padded = _entry.ToString().PadRight(_lock.CodeLength, _emptyDigit);
            _display.text = string.Join(" ", padded.ToCharArray());
        }
    }
}
