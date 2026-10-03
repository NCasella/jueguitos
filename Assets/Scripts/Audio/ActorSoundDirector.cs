using Actors;
using Core;
using UnityEngine;

namespace Audio
{
    public class ActorSoundDirector : MonoBehaviour
    {
        private void Start()
        {
            ActionsManager.instance.OnActorHurt += PlayHurt;
            ActionsManager.instance.OnActorDied += PlayDeath;
        }

        private void OnDestroy()
        {
            if (ActionsManager.instance == null) return;

            ActionsManager.instance.OnActorHurt -= PlayHurt;
            ActionsManager.instance.OnActorDied -= PlayDeath;
        }

        private void PlayHurt(Actor actor) => AudioManager.instance.Play(actor.Stats.HurtSound, actor.transform.position);

        private void PlayDeath(Actor actor) => AudioManager.instance.Play(actor.Stats.DeathSound, actor.transform.position);
    }
}
