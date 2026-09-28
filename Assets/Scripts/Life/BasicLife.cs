using System;
using Actors;
using UnityEngine;

namespace Life
{
    public class BasicLife:MonoBehaviour, IDamageable
    {
        private Actor _actor;

        public int Life => _life;
        [SerializeField]private int _life;
        public int MaxLife => _actor.Stats.MaxLife;

        private void Awake() => _actor = GetComponentInParent<Actor>();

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