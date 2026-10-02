using Audio;
using UnityEngine;

namespace Flyweight
{
    public abstract class ActorStats : ScriptableObject
    {
        [SerializeField] private ActorStruct _actorStruct;
        [SerializeField] private SoundEvent _hurtSound;
        [SerializeField] private SoundEvent _deathSound;
        [SerializeField] private SoundEvent _footstepSound;
        // Life
        public int MaxLife => _actorStruct.MaxLife;

        // Movimiento
        public float WalkSpeed => _actorStruct.WalkSpeed;
        public float RunSpeed => _actorStruct.RunSpeed;
        public float TurnSpeed => _actorStruct.TurnSpeed;

        // SFX
        public SoundEvent HurtSound => _hurtSound;
        public SoundEvent DeathSound => _deathSound;
        public SoundEvent FootstepSound => _footstepSound;
    }

    [System.Serializable]
    public struct ActorStruct
    {
        // Life
        public int MaxLife;

        // Movimiento
        public float WalkSpeed;
        public float RunSpeed;
        public float TurnSpeed;
    }
}
