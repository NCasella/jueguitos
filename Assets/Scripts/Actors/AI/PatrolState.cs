using Movement;

namespace Actors.AI
{
    public class PatrolState : IAIState
    {
        private readonly Steering _steering;
        private readonly PatrolRoute _route;
        private readonly IMovable _gait;

        public PatrolState(Steering steering, PatrolRoute route, IMovable gait)
        {
            _steering = steering;
            _route = route;
            _gait = gait;
        }

        public void Tick()
        {
            if (!_route.HasWaypoints) return;

            var destination = _route.Destination;
            if (_steering.HasReached(destination, _route.ArriveRadius)) _route.Advance();
            else _steering.Seek(destination, _gait);
        }
    }
}
