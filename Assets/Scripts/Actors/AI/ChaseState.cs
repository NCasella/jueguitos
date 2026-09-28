using Movement;
using UnityEngine;

namespace Actors.AI
{
    public class ChaseState : IAIState
    {
        private readonly Steering _steering;
        private readonly Transform _prey;
        private readonly IMovable _gait;
        private readonly float _stopDistance;

        public ChaseState(Steering steering, Transform prey, IMovable gait, float stopDistance)
        {
            _steering = steering;
            _prey = prey;
            _gait = gait;
            _stopDistance = stopDistance;
        }

        public void Tick()
        {
            if (_steering.HasReached(_prey.position, _stopDistance)) _steering.Face(_prey.position);
            else _steering.Seek(_prey.position, _gait);
        }
    }
}
