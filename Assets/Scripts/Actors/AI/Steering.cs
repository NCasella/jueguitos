using System;
using Commands;
using Movement;
using UnityEngine;

namespace Actors.AI
{
    public class Steering
    {
        private static readonly Func<Vector3> _forward = () => Vector3.forward;

        private readonly Transform _body;
        private readonly IMovable _turn;
        private readonly float _facingTolerance;

        public Steering(Transform body, IMovable turn, float facingTolerance)
        {
            _body = body;
            _turn = turn;
            _facingTolerance = facingTolerance;
        }

        public bool HasReached(Vector3 destination, float radius) =>
            Offset(destination).sqrMagnitude <= radius * radius;

        public float YawTo(Vector3 destination)
        {
            var offset = Offset(destination);
            return offset.sqrMagnitude <= Mathf.Epsilon ? 0f : Vector3.SignedAngle(_body.forward, offset, Vector3.up);
        }

        public bool IsFacing(Vector3 destination) => Mathf.Abs(YawTo(destination)) <= _facingTolerance;

        public void Face(Vector3 destination)
        {
            var yawError = YawTo(destination);
            if (Mathf.Abs(yawError) <= _facingTolerance) return;

            var fullStep = _turn.Speed * Time.deltaTime;
            var stepFraction = Mathf.Clamp(yawError / fullStep, -1f, 1f);

            EventQueueManager.instance.AddCommand(new CmdPlayerTurn(_turn, Vector3.up * stepFraction));
        }

        public void Seek(Vector3 destination, IMovable gait)
        {
            Face(destination);
            EventQueueManager.instance.AddCommand(new CmdPlayerMove(gait, _forward));
        }

        private Vector3 Offset(Vector3 destination)
        {
            var offset = destination - _body.position;
            offset.y = 0f;
            return offset;
        }
    }
}
