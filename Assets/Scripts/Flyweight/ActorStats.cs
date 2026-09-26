using UnityEngine;

namespace Flyweight
{
    [CreateAssetMenu(fileName = "ActorStat", menuName = "Stats/Actor", order = 0)]
    public class ActorStats : ScriptableObject
    {
        [SerializeField] private ActorStruct _actorStruct;

        // Life
        public int MaxLife => _actorStruct.MaxLife;
        public int MaxShield => _actorStruct.MaxShield;

        // Movimiento
        public float WalkSpeed => _actorStruct.WalkSpeed;
        public float RunSpeed => _actorStruct.RunSpeed;
        public float TurnSpeed => _actorStruct.TurnSpeed;
    }

    [System.Serializable]
    public struct ActorStruct
    {
        // Life
        public int MaxLife;
        public int MaxShield;

        // Movimiento
        public float WalkSpeed;
        public float RunSpeed;
        public float TurnSpeed;
    }
}
