using Actors;
using Core;
using UnityEngine;
using UnityEngine.Playables;

namespace Cinematics
{
    [RequireComponent(typeof(Collider))]
    public class CutsceneTrigger : MonoBehaviour
    {
        [SerializeField] private PlayableDirector _director;

        private bool _hasPlayed;

        private void OnTriggerEnter(Collider other)
        {
            if (_hasPlayed || other.GetComponentInParent<Player>() == null) return;

            _hasPlayed = true;
            ActionsManager.instance.ActionPlayerControlSuspended(true);
            _director.Play();
        }
    }
}
