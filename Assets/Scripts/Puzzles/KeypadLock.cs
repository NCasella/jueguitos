using System;
using Audio;
using Core;
using Interaction;
using UnityEngine;

namespace Puzzles
{
    public class KeypadLock : MonoBehaviour, IConditionalInteractable, ICodeLock, IPuzzle
    {
        [SerializeField] private string _code = "483172";
        [SerializeField] private SoundEvent _acceptedSound;
        [SerializeField] private SoundEvent _rejectedSound;

        public event Action OnAvailabilityChanged;
        public event Action OnSolved;

        public bool IsSolved { get; private set; }
        public bool IsAvailable => !IsSolved;
        public int CodeLength => _code.Length;

        public void Interact() => ActionsManager.instance.ActionCodeEntryRequested(this);

        public bool TrySubmit(string attempt)
        {
            if (IsSolved) return true;

            if (attempt != _code)
            {
                AudioManager.instance.Play(_rejectedSound, transform.position);
                return false;
            }

            IsSolved = true;
            AudioManager.instance.Play(_acceptedSound, transform.position);
            OnSolved?.Invoke();
            OnAvailabilityChanged?.Invoke();
            return true;
        }
    }
}
