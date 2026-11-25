using Audio;
using Core;
using Interaction;
using UnityEngine;

namespace Narration
{
    [RequireComponent(typeof(InteractionZone))]
    public class Note : MonoBehaviour, IInteractable
    {
        [SerializeField, TextArea(4, 20)] private string _text;
        [SerializeField] private SoundEvent _readSound;

        public void Interact()
        {
            AudioManager.instance.Play(_readSound, transform.position);
            ActionsManager.instance.ActionNoteRequested(_text);
        }
    }
}
