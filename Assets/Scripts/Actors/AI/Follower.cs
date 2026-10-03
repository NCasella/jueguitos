using Core;
using Flyweight;
using Life;
using Movement;
using UnityEngine;

namespace Actors.AI
{
    [RequireComponent(typeof(Walk))]
    [RequireComponent(typeof(Run))]
    [RequireComponent(typeof(Turn))]
    [RequireComponent(typeof(ConeVision))]
    [RequireComponent(typeof(PatrolRoute))]
    public class Follower : Actor, IHunter
    {
        [SerializeField] private Transform _prey;
        [SerializeField] private float _facingTolerance = 5f;

        [Tooltip("Segundos que sigue persiguiendo despues de perder de vista al jugador.")]
        [SerializeField] private float _memory = 4f;

        public Transform Prey => _prey;
        public bool IsHunting => Time.time - _lastSighting <= _memory;

        private EnemyStats _enemyStats;
        private IVision _vision;
        private Steering _steering;
        private IAIState _patrol;
        private IAIState _chase;
        private IAIState _attack;
        private float _lastSighting = float.NegativeInfinity;
        private bool _wasHunting;

        protected override void Awake()
        {
            base.Awake();
            _enemyStats = (EnemyStats)Stats;

            _vision = GetComponent<ConeVision>();
            _steering = new Steering(transform, GetComponent<Turn>(), _facingTolerance);

            var target = _prey != null ? _prey.GetComponent<IDamageable>() : null;

            _patrol = new PatrolState(_steering, GetComponent<PatrolRoute>(), GetComponent<Walk>());
            _chase = new ChaseState(_steering, _prey, GetComponent<Run>(), _enemyStats.AttackRange);
            _attack = new AttackState(_steering, _prey, target, _enemyStats.AttackDamage, _enemyStats.AttackCooldown);

            if (_prey == null) Debug.LogWarning($"[{name}] Sin presa asignada: solo va a patrullar.", this);
        }

        private void Start() => ActionsManager.instance.OnActorDied += OnActorDied;

        private void OnDestroy()
        {
            if (ActionsManager.instance != null) ActionsManager.instance.OnActorDied -= OnActorDied;
        }

        private void OnActorDied(Actor actor)
        {
            if (actor == this) Destroy(gameObject);
        }

        private void Update()
        {
            if (_vision.CanSee(_prey)) _lastSighting = Time.time;

            if (IsHunting != _wasHunting)
            {
                _wasHunting = IsHunting;
                ActionsManager.instance.ActionHuntingChanged(this, _wasHunting);
            }

            Current.Tick();
        }

        private void OnDisable()
        {
            if (!_wasHunting) return;

            _wasHunting = false;
            if (ActionsManager.instance != null) ActionsManager.instance.ActionHuntingChanged(this, false);
        }

        private IAIState Current
        {
            get
            {
                if (!IsHunting) return _patrol;
                return _steering.HasReached(_prey.position, _enemyStats.AttackRange) ? _attack : _chase;
            }
        }
    }
}
