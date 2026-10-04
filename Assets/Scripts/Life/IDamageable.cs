using System;

namespace Life
{
    public interface IDamageable
    {
        event Action OnLifeChanged;

        int Life { get; }
        int MaxLife { get; }
        void ApplyDamage(int damage);
        void ApplyLifeRecovery(int life);
        void Die();
    }
}