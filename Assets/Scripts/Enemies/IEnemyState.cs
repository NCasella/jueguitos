namespace Enemies
{
    public interface IEnemyState
    {
        void Enter();
        IEnemyState Tick();
        void Exit();
    }
}
