using System;
using UnityEngine;

namespace Strategy.Life
{
    public class BasicLife:MonoBehaviour, IDamageable
    {
        public int Life => _life;
        [SerializeField]private int _life;
        public int MaxLife => _maxLife;
        [SerializeField]private int _maxLife;

        public virtual void ApplyDamage(int damage)
        {
            _life -= damage;
            if(_life <= 0) Die();
        }

        public virtual void ApplyLifeRecovery(int amount)=> _life = Math.Min(_life+amount, MaxLife);

        public virtual void Die()=>Destroy(gameObject);

        private void Start()
        {
            SetLife();
        }

        protected void SetLife()=>_life = MaxLife;
    }
}