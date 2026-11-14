using System.Collections.Generic;
using Inventory;
using UnityEngine;

namespace Combat.Throwing
{
    [RequireComponent(typeof(LineRenderer))]
    public class ThrowTrajectoryView : MonoBehaviour
    {
        [Tooltip("Opcional: marca que se apoya donde va a caer. No tiene que tener collider.")]
        [SerializeField] private Transform _landingMarker;
        [SerializeField, Min(2)] private int _maxSteps = 60;
        [SerializeField, Min(0.01f)] private float _timeStep = 0.05f;
        [SerializeField, Min(0f)] private float _markerLift = 0.02f;

        private readonly List<Vector3> _points = new();
        private readonly RaycastHit[] _hits = new RaycastHit[16];

        private LineRenderer _line;
        private IEquipment _hand;
        private IThrowTrajectory _trajectory;

        private bool IsAiming => _trajectory != null && _trajectory.IsAiming;

        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
            _line.useWorldSpace = true;
        }

        private void Start()
        {
            _hand = GetComponentInParent<IEquipment>();
            if (_hand == null)
            {
                Debug.LogError($"{nameof(ThrowTrajectoryView)} on '{name}' has no {nameof(IEquipment)} above it to follow.", this);
                Show(false);
                return;
            }

            _hand.OnChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_hand != null) _hand.OnChanged -= Refresh;
        }

        private void Refresh()
        {
            _trajectory = _hand.Held as IThrowTrajectory;
            Show(IsAiming);
        }

        private void Show(bool isAiming)
        {
            _line.enabled = isAiming;
            if (!isAiming && _landingMarker != null) _landingMarker.gameObject.SetActive(false);
            enabled = isAiming;
        }

        private void LateUpdate()
        {
            var landing = Simulate();

            _line.positionCount = _points.Count;
            for (var i = 0; i < _points.Count; i++) _line.SetPosition(i, _points[i]);

            if (_landingMarker == null) return;

            _landingMarker.gameObject.SetActive(landing.HasValue);
            if (!landing.HasValue) return;

            var hit = landing.Value;
            _landingMarker.SetPositionAndRotation(hit.point + hit.normal * _markerLift,
                                                  Quaternion.FromToRotation(Vector3.up, hit.normal));
        }

        private RaycastHit? Simulate()
        {
            _points.Clear();

            var position = _trajectory.LaunchOrigin;
            var velocity = _trajectory.LaunchVelocity;
            var gravity = Physics.gravity;
            _points.Add(position);

            for (var step = 0; step < _maxSteps; step++)
            {
                var next = position + velocity * _timeStep + 0.5f * _timeStep * _timeStep * gravity;
                velocity += gravity * _timeStep;

                if (TryHit(position, next, out var hit))
                {
                    _points.Add(hit.point);
                    return hit;
                }

                _points.Add(next);
                position = next;
            }

            return null;
        }

        private bool TryHit(Vector3 from, Vector3 to, out RaycastHit nearest)
        {
            var segment = to - from;
            var count = Physics.RaycastNonAlloc(from, segment.normalized, _hits, segment.magnitude, ~0,
                                                QueryTriggerInteraction.Ignore);

            nearest = default;
            var found = false;
            for (var i = 0; i < count; i++)
            {
                var hit = _hits[i];
                if (_trajectory.IsThrower(hit.collider) || (found && hit.distance >= nearest.distance)) continue;

                nearest = hit;
                found = true;
            }

            return found;
        }
    }
}
