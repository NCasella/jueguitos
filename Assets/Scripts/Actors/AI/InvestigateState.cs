using Movement;
using UnityEngine;

namespace Actors.AI
{
    public class InvestigateState : IAIState
    {
        private readonly Steering _steering;
        private readonly IMovable _gait;
        private readonly float _arriveRadius;
        private readonly float _lingerSeconds;
        private readonly float _giveUpSeconds;

        private Vector3 _spot;
        private float _giveUpAt;
        private float _leaveAt;

        public bool IsActive { get; private set; }

        public InvestigateState(Steering steering, IMovable gait, float arriveRadius, float lingerSeconds,
                                float giveUpSeconds)
        {
            _steering = steering;
            _gait = gait;
            _arriveRadius = arriveRadius;
            _lingerSeconds = lingerSeconds;
            _giveUpSeconds = giveUpSeconds;
        }

        public void Begin(Vector3 spot)
        {
            _spot = spot;
            _giveUpAt = Time.time + _giveUpSeconds;
            _leaveAt = float.PositiveInfinity;
            IsActive = true;
        }

        public void Cancel() => IsActive = false;

        public void Tick()
        {
            if (!IsActive) return;

            if (_steering.HasReached(_spot, _arriveRadius)) Linger();
            else if (Time.time >= _giveUpAt) Cancel();
            else _steering.Seek(_spot, _gait);
        }

        private void Linger()
        {
            if (float.IsPositiveInfinity(_leaveAt)) _leaveAt = Time.time + _lingerSeconds;
            if (Time.time >= _leaveAt) Cancel();
        }
    }
}
