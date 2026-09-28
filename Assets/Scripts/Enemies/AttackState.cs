namespace Enemies
{
    public class AttackState : IEnemyState
    {
        private readonly Enemy _enemy;

        public AttackState(Enemy enemy) => _enemy = enemy;

        public void Enter() { }
        public void Exit() { }

        public IEnemyState Tick()
        {
            if (_enemy.DistanceToTarget > _enemy.Stats.AttackRange) return new ChaseState(_enemy);

            _enemy.TryAttack();
            return this;
        }
    }
}
