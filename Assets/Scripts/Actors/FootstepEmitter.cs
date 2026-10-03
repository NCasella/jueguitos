using Audio;
using UnityEngine;

namespace Actors
{
    public class FootstepEmitter : MonoBehaviour
    {
        private const float DominantClipWeight = 0.5f;

        private Actor _actor;

        private void Awake() => _actor = GetComponentInParent<Actor>();

        public void OnFootstep(AnimationEvent footstep)
        {
            if (footstep.animatorClipInfo.weight < DominantClipWeight) return;

            AudioManager.instance.Play(_actor.Stats.FootstepSound, transform.position);
        }
    }
}
