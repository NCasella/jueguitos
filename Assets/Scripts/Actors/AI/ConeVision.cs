using UnityEngine;

namespace Actors.AI
{
    public class ConeVision : MonoBehaviour, IVision
    {
        [SerializeField] private float _range = 14f;
        [SerializeField] private float _fieldOfView = 80f;
        [SerializeField] private float _eyeHeight = 1.6f;
        [SerializeField] private float _targetHeight = 1.2f;
        [SerializeField] private LayerMask _obstacles = ~0;

        public float Range => _range;
        public float FieldOfView => _fieldOfView;

        public bool CanSee(Transform target)
        {
            if (target == null) return false;

            var origin = Origin;
            var aim = target.position + Vector3.up * _targetHeight;
            var toTarget = aim - origin;

            return IsInRange(toTarget) && IsInCone(toTarget) && HasLineOfSight(origin, toTarget, target);
        }

        private Vector3 Origin => transform.position + Vector3.up * _eyeHeight;

        private bool IsInRange(Vector3 toTarget) => toTarget.sqrMagnitude <= _range * _range;

        private bool IsInCone(Vector3 toTarget)
        {
            var flatTarget = Flatten(toTarget);
            var flatForward = Flatten(transform.forward);
            if (flatTarget.sqrMagnitude <= Mathf.Epsilon) return true;

            return Vector3.Angle(flatForward, flatTarget) <= _fieldOfView * 0.5f;
        }

        private bool HasLineOfSight(Vector3 origin, Vector3 toTarget, Transform target)
        {
            var blocked = Physics.Raycast(origin, toTarget.normalized, out var hit, toTarget.magnitude,
                                          _obstacles, QueryTriggerInteraction.Ignore);

            return !blocked || hit.transform.IsChildOf(target);
        }

        private static Vector3 Flatten(Vector3 direction) => new(direction.x, 0f, direction.z);

        private void OnDrawGizmosSelected()
        {
            var origin = Origin;
            var half = _fieldOfView * 0.5f;
            var left = Quaternion.Euler(0f, -half, 0f) * transform.forward;
            var right = Quaternion.Euler(0f, half, 0f) * transform.forward;

            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(origin, left * _range);
            Gizmos.DrawRay(origin, right * _range);
            Gizmos.DrawRay(origin, transform.forward * _range);
        }
    }
}
