using System;
using Actors;
using Core;
using UnityEngine;

namespace Life
{
    public class BasicLife:MonoBehaviour, IDamageable
    {
        private Actor _actor;
        private bool _isDead;

        public int Life => _life;
        [SerializeField]private int _life;
        public int MaxLife => _actor.Stats.MaxLife;

        private void Awake() => _actor = GetComponentInParent<Actor>();

        public virtual void ApplyDamage(int damage)
        {
            if (_isDead) return;

            _life -= damage;
            if (_life <= 0) Die();
            else ActionsManager.instance.ActionActorHurt(_actor);
        }

        public virtual void ApplyLifeRecovery(int amount)=> _life = Math.Min(_life+amount, MaxLife);

        public virtual void Die()
        {
            if (_isDead) return;

            _isDead = true;
            ActionsManager.instance.ActionActorDied(_actor);
        }

        private void Start()
        {
            SetLife();
        }

        protected void SetLife()=>_life = MaxLife;
    }
}