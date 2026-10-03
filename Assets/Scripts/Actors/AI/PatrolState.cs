using Movement;
using UnityEngine;

namespace Actors.AI
{
    public class PatrolState : IAIState
    {
        private readonly Steering _steering;
        private readonly PatrolRoute _route;
        private readonly IMovable _gait;
        private float _resumeAt;

        public PatrolState(Steering steering, PatrolRoute route, IMovable gait)
        {
            _steering = steering;
            _route = route;
            _gait = gait;
        }

        public void Tick()
        {
            if (!_route.HasWaypoints || Time.time < _resumeAt) return;

            var destination = _route.Destination;
            if (_steering.HasReached(destination, _route.ArriveRadius)) Arrive();
            else _steering.Seek(destination, _gait);
        }

        private void Arrive()
        {
            _resumeAt = Time.time + _route.StopDuration;
            _route.Advance();
        }
    }
}
