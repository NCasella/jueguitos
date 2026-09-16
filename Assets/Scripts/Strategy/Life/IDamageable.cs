namespace Strategy.Life
{
    public interface IDamageable
    {
        int Life { get; }
        int MaxLife { get; }
        void ApplyDamage(int damage);
        void ApplyLifeRecovery(int life);
        void Die();
    }
}