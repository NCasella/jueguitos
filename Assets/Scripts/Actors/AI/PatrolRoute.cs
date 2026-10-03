using System;
using System.Linq;
using UnityEngine;

namespace Actors.AI
{
    public class PatrolRoute : MonoBehaviour
    {
        [SerializeField] private Transform[] _waypoints = Array.Empty<Transform>();
        [SerializeField] private float _arriveRadius = 1f;

        public float ArriveRadius => _arriveRadius;
        public bool HasWaypoints => _waypoints.Length > 0;
        public Vector3 Destination => _waypoints[_index].position;
        public float StopDuration => _waypoints[_index].TryGetComponent<PatrolStop>(out var stop) ? stop.Duration : 0f;

        private int _index;

        private void Awake() => _waypoints = _waypoints.Where(waypoint => waypoint != null).ToArray();

        public void Advance() => _index = (_index + 1) % _waypoints.Length;

        private void OnDrawGizmosSelected()
        {
            if (_waypoints == null) return;

            Gizmos.color = Color.cyan;
            for (var i = 0; i < _waypoints.Length; i++)
            {
                var current = _waypoints[i];
                if (current == null) continue;

                Gizmos.DrawWireSphere(current.position, _arriveRadius);
                if (current.TryGetComponent<PatrolStop>(out _)) Gizmos.DrawSphere(current.position, _arriveRadius * 0.5f);

                var next = _waypoints[(i + 1) % _waypoints.Length];
                if (next != null) Gizmos.DrawLine(current.position, next.position);
            }
        }
    }
}
