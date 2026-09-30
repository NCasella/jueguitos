using UnityEngine;

namespace Flyweight
{
    [CreateAssetMenu(fileName = "EnemyStat", menuName = "Stats/Enemy", order = 1)]
    public class EnemyStats : ActorStats
    {
        [SerializeField] private EnemyStruct _enemyStruct;

        public float DetectionRadius => _enemyStruct.DetectionRadius;
        public float AttackRange => _enemyStruct.AttackRange;
        public int AttackDamage => _enemyStruct.AttackDamage;
        public float AttackCooldown => _enemyStruct.AttackCooldown;
    }

    [System.Serializable]
    public struct EnemyStruct
    {
        public float DetectionRadius;
        public float AttackRange;
        public int AttackDamage;
        public float AttackCooldown;
    }
}
