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

        public void Face(Vector3 destination)
        {
            var offset = Offset(destination);
            if (offset.sqrMagnitude <= Mathf.Epsilon) return;

            var yawError = Vector3.SignedAngle(_body.forward, offset, Vector3.up);
            if (Mathf.Abs(yawError) <= _facingTolerance) return;

            EventQueueManager.instance.AddCommand(new CmdPlayerTurn(_turn, Vector3.up * Mathf.Sign(yawError)));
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
