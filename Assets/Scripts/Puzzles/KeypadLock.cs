using System;
using Audio;
using Core;
using Interaction;
using Objectives;
using UnityEngine;

namespace Puzzles
{
    public class KeypadLock : MonoBehaviour, IConditionalInteractable, ICodeLock, IObjective
    {
        [SerializeField] private string _code = "483172";
        [SerializeField] private SoundEvent _acceptedSound;
        [SerializeField] private SoundEvent _rejectedSound;

        public event Action OnAvailabilityChanged;
        public event Action OnCompleted;

        public bool IsCompleted { get; private set; }
        public bool IsAvailable => !IsCompleted;
        public int CodeLength => _code.Length;

        public void Interact() => ActionsManager.instance.ActionCodeEntryRequested(this);

        public bool TrySubmit(string attempt)
        {
            if (IsCompleted) return true;

            if (attempt != _code)
            {
                AudioManager.instance.Play(_rejectedSound, transform.position);
                return false;
            }

            IsCompleted = true;
            AudioManager.instance.Play(_acceptedSound, transform.position);
            OnCompleted?.Invoke();
            OnAvailabilityChanged?.Invoke();
            return true;
        }
    }
}
