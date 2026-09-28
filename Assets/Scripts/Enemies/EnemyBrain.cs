using UnityEngine;

namespace Enemies
{
    [RequireComponent(typeof(Enemy))]
    public class EnemyBrain : MonoBehaviour
    {
        private Enemy _enemy;
        private IEnemyState _state;

        private void Awake() => _enemy = GetComponent<Enemy>();

        private void Start() => TransitionTo(new IdleState(_enemy));

        private void Update()
        {
            var next = _state.Tick();
            if (next != _state) TransitionTo(next);
        }

        private void TransitionTo(IEnemyState next)
        {
            _state?.Exit();
            _state = next;
            _state.Enter();
        }
    }
}
