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
    [RequireComponent(typeof(PatrolRoute))]
    public class Follower : Actor, IHunter, INoiseListener
    {
        [SerializeField] private Transform _prey;
        [SerializeField] private float _facingTolerance = 5f;

        [Header("Investigar ruidos")]
        [SerializeField, Min(0.1f)] private float _investigateRadius = 1.5f;
        [Tooltip("Segundos que se queda en el lugar del ruido antes de volver a su ronda.")]
        [SerializeField, Min(0f)] private float _investigateLinger = 4f;
        [Tooltip("Segundos maximos para llegar al ruido; si algo lo bloquea, se rinde y vuelve a su ronda.")]
        [SerializeField, Min(0.1f)] private float _investigateGiveUp = 12f;

        public Transform Prey => _prey;
        public bool IsHunting { get; private set; }

        private EnemyStats _enemyStats;
        private IAwareness _awareness;
        private Steering _steering;
        private IAIState _patrol;
        private IAIState _chase;
        private IAIState _attack;
        private InvestigateState _investigate;

        protected override void Awake()
        {
            base.Awake();
            _enemyStats = (EnemyStats)Stats;

            _awareness = GetComponent<IAwareness>();
            if (_awareness == null)
            {
                Debug.LogError($"{nameof(Follower)} on '{name}' needs an {nameof(IAwareness)} component " +
                               $"(e.g. {nameof(SightAwareness)}).", this);
                enabled = false;
                return;
            }

            _steering = new Steering(transform, GetComponent<Turn>(), _facingTolerance);

            var target = _prey != null ? _prey.GetComponent<IDamageable>() : null;

            _patrol = new PatrolState(_steering, GetComponent<PatrolRoute>(), GetComponent<Walk>());
            _chase = new ChaseState(_steering, _prey, GetComponent<Run>(), _enemyStats.AttackRange);
            _attack = new AttackState(_steering, _prey, target, _enemyStats.AttackDamage, _enemyStats.AttackCooldown);
            _investigate = new InvestigateState(_steering, GetComponent<Walk>(), _investigateRadius,
                                                _investigateLinger, _investigateGiveUp);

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
            var hunting = _awareness.Track(_prey);

            if (hunting != IsHunting)
            {
                IsHunting = hunting;
                if (IsHunting) _investigate.Cancel();
                ActionsManager.instance.ActionHuntingChanged(this, IsHunting);
            }

            Current.Tick();
        }

        public void Hear(Vector3 source)
        {
            if (!IsHunting) _investigate.Begin(source);
        }

        private void OnEnable() => Noise.Register(this, transform);

        private void OnDisable()
        {
            Noise.Unregister(this);
            if (!IsHunting) return;

            IsHunting = false;
            if (ActionsManager.instance != null) ActionsManager.instance.ActionHuntingChanged(this, false);
        }

        private IAIState Current
        {
            get
            {
                if (!IsHunting) return _investigate.IsActive ? _investigate : _patrol;
                return _steering.HasReached(_prey.position, _enemyStats.AttackRange) ? _attack : _chase;
            }
        }
    }
}
