namespace Enemies
{
    public class IdleState : IEnemyState
    {
        private readonly Enemy _enemy;

        public IdleState(Enemy enemy) => _enemy = enemy;

        public void Enter() { }
        public void Exit() { }

        public IEnemyState Tick()
        {
            if (_enemy.HasTarget && _enemy.DistanceToTarget <= _enemy.Stats.DetectionRadius)
                return new ChaseState(_enemy);

            return this;
        }
    }
}
