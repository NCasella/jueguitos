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

        public event Action OnLifeChanged;

        public int Life => _life;
        [SerializeField]private int _life;
        public int MaxLife => _actor.Stats.MaxLife;

        private void Awake() => _actor = GetComponentInParent<Actor>();

        public void ApplyDamage(int damage)
        {
            if (_isDead) return;

            ChangeLife(_life - damage);
            if (_life <= 0) Die();
            else ActionsManager.instance.ActionActorHurt(_actor);
        }

        public void ApplyLifeRecovery(int amount) => ChangeLife(Math.Min(_life + amount, MaxLife));

        public void Die()
        {
            if (_isDead) return;

            _isDead = true;
            ActionsManager.instance.ActionActorDied(_actor);
        }

        private void Start()
        {
            SetLife();
        }

        private void SetLife() => ChangeLife(MaxLife);

        private void ChangeLife(int life)
        {
            _life = life;
            OnLifeChanged?.Invoke();
        }
    }
}