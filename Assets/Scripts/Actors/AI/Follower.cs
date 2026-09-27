using Strategy.Movement;
using UnityEngine;

namespace Actors.AI
{
    [RequireComponent(typeof(Walk))]
    [RequireComponent(typeof(Run))]
    [RequireComponent(typeof(Turn))]
    [RequireComponent(typeof(ConeVision))]
    [RequireComponent(typeof(PatrolRoute))]
    public class Follower : MonoBehaviour
    {
        [SerializeField] private Transform _prey;
        [SerializeField] private float _stopDistance = 1.6f;
        [SerializeField] private float _facingTolerance = 5f;

        [Tooltip("Segundos que sigue persiguiendo despues de perder de vista al jugador.")]
        [SerializeField] private float _memory = 4f;

        public Transform Prey => _prey;
        public bool IsHunting => Time.time - _lastSighting <= _memory;

        private IVision _vision;
        private IAIState _patrol;
        private IAIState _chase;
        private float _lastSighting = float.NegativeInfinity;

        private void Awake()
        {
            _vision = GetComponent<ConeVision>();

            var steering = new Steering(transform, GetComponent<Turn>(), _facingTolerance);
            _patrol = new PatrolState(steering, GetComponent<PatrolRoute>(), GetComponent<Walk>());
            _chase = new ChaseState(steering, _prey, GetComponent<Run>(), _stopDistance);

            if (_prey == null) Debug.LogWarning($"[{name}] Sin presa asignada: solo va a patrullar.", this);
        }

        private void Update()
        {
            if (_vision.CanSee(_prey)) _lastSighting = Time.time;

            Current.Tick();
        }

        private IAIState Current => IsHunting ? _chase : _patrol;
    }
}
