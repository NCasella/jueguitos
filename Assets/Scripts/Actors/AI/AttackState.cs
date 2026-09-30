using Commands;
using Life;
using UnityEngine;

namespace Actors.AI
{
    public class AttackState : IAIState
    {
        private readonly Steering _steering;
        private readonly Transform _prey;
        private readonly IDamageable _target;
        private readonly int _damage;
        private readonly float _cooldown;
        private float _nextStrike;

        public AttackState(Steering steering, Transform prey, IDamageable target, int damage, float cooldown)
        {
            _steering = steering;
            _prey = prey;
            _target = target;
            _damage = damage;
            _cooldown = cooldown;
        }

        public void Tick()
        {
            if (_target == null) return;

            _steering.Face(_prey.position);

            if (Time.time < _nextStrike) return;
            _nextStrike = Time.time + _cooldown;
            EventQueueManager.instance.AddCommand(new CmdApplyDamage(_target, _damage));
        }
    }
}
