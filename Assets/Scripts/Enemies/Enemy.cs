using Commands;
using Flyweight;
using Movement;
using UnityEngine;

namespace Enemies
{
    [RequireComponent(typeof(Life.BasicLife))]
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private EnemyStats _stats;

        private ITargetProvider _target;
        private IMovable _movement;
        private float _lastAttackTime;

        public EnemyStats Stats => _stats;
        public bool HasTarget => _target != null && _target.HasTarget;
        public float DistanceToTarget =>
            HasTarget ? Vector3.Distance(transform.position, _target.Position) : Mathf.Infinity;

        public void Construct(ITargetProvider target) => _target = target;

        private void Awake() => _movement = GetComponent<IMovable>();

        public void MoveTowardsTarget()
        {
            if (!HasTarget) return;

            var toTarget = _target.Position - transform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(toTarget);

            _movement.Move(Vector3.forward);
        }

        public bool TryAttack()
        {
            if (!HasTarget) return false;
            if (Time.time - _lastAttackTime < _stats.AttackCooldown) return false;

            _lastAttackTime = Time.time;
            new CmdApplyDamage(_target.Damageable, _stats.AttackDamage).Execute();
            return true;
        }
    }
}
