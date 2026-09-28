namespace Enemies
{
    public class ChaseState : IEnemyState
    {
        private readonly Enemy _enemy;

        public ChaseState(Enemy enemy) => _enemy = enemy;

        public void Enter() { }
        public void Exit() { }

        public IEnemyState Tick()
        {
            if (_enemy.DistanceToTarget > _enemy.Stats.DetectionRadius) return new IdleState(_enemy);
            if (_enemy.DistanceToTarget <= _enemy.Stats.AttackRange) return new AttackState(_enemy);

            _enemy.MoveTowardsTarget();
            return this;
        }
    }
}
