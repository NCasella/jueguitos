using Actors.AI;
using Life;
using Movement;
using UnityEngine;

namespace Actors
{
    [RequireComponent(typeof(Turn))]
    [RequireComponent(typeof(ConeVision))]
    public class AimAssist : MonoBehaviour
    {
        [SerializeField] private float _facingTolerance = 0.5f;
        [SerializeField] private float _muzzleAlignmentLimit = 20f;
        [SerializeField] private float _steadyTime = 0.2f;

        private Actor _actor;
        private AimState _aim;
        private IVision _vision;
        private Steering _steering;
        private Transform _muzzle;
        private Collider _target;
        private IDamageable _targetLife;
        private float _timeOnTarget;
        private bool _muzzleUsed;
        private bool _pitchLeftToPlayer;

        private bool HasLiveTarget =>
            _target != null && _target.enabled && _target.gameObject.activeInHierarchy && _targetLife.Life > 0;

        private void Awake()
        {
            _actor = GetComponentInParent<Actor>();
            _aim = _actor.GetComponentInChildren<AimState>(true);
            _vision = GetComponent<ConeVision>();
            _steering = new Steering(transform, GetComponent<Turn>(), _facingTolerance);
        }

        public void Begin(Transform muzzle)
        {
            Cancel();
            _muzzle = muzzle;

            var ownLife = _actor.Life;
            var smallestYaw = float.MaxValue;
            var candidates = Physics.OverlapSphere(transform.position, _vision.Range, Physics.AllLayers,
                                                   QueryTriggerInteraction.Ignore);

            foreach (var candidate in candidates)
            {
                var life = candidate.GetComponentInParent<IDamageable>();
                if (life == null || life == ownLife || life.Life <= 0) continue;
                if (life is not Component owner || !_vision.CanSee(owner.transform)) continue;

                var yaw = Mathf.Abs(_steering.YawTo(candidate.bounds.center));
                if (yaw >= smallestYaw) continue;

                smallestYaw = yaw;
                _target = candidate;
                _targetLife = life;
            }
        }

        public void Tick()
        {
            if (!HasLiveTarget)
            {
                Cancel();
                return;
            }

            var aimPoint = _target.bounds.center;
            var facePoint = FacePointFor(aimPoint);

            var turning = !_steering.IsFacing(facePoint);
            if (turning) _steering.Face(facePoint);

            var pitching = _muzzleUsed && !_pitchLeftToPlayer && PitchToward(aimPoint);

            if (turning || pitching)
            {
                _timeOnTarget = 0f;
                return;
            }

            _timeOnTarget += Time.deltaTime;
            if (_timeOnTarget >= _steadyTime) Cancel();
        }

        public void LeavePitchToPlayer() => _pitchLeftToPlayer = true;

        public void Cancel()
        {
            _muzzle = null;
            _target = null;
            _targetLife = null;
            _timeOnTarget = 0f;
            _pitchLeftToPlayer = false;
        }

        private bool PitchToward(Vector3 aimPoint)
        {
            if (_aim == null) return false;

            var pitchError = Elevation(aimPoint - _muzzle.position) - Elevation(_muzzle.forward);
            if (Mathf.Abs(pitchError) <= _facingTolerance) return false;

            var pitchBefore = _aim.Pitch;
            var stepFraction = Mathf.Clamp(pitchError / (_aim.PitchSpeed * Time.deltaTime), -1f, 1f);
            _aim.AdjustPitch(stepFraction, Time.deltaTime);

            return !Mathf.Approximately(_aim.Pitch, pitchBefore);
        }

        private static float Elevation(Vector3 direction) =>
            Mathf.Atan2(direction.y, Flatten(direction).magnitude) * Mathf.Rad2Deg;

        private Vector3 FacePointFor(Vector3 aimPoint)
        {
            var toTarget = Flatten(aimPoint - transform.position);
            _muzzleUsed = TryFindMuzzleReach(toTarget.magnitude, out var reach);
            if (!_muzzleUsed) return aimPoint;

            var bodyTurn = Vector3.SignedAngle(reach, toTarget, Vector3.up);
            var heading = Quaternion.AngleAxis(bodyTurn, Vector3.up) * transform.forward;
            return transform.position + heading * toTarget.magnitude;
        }

        private bool TryFindMuzzleReach(float distance, out Vector3 reach)
        {
            reach = default;
            if (_muzzle == null) return false;

            var direction = Flatten(_muzzle.forward);
            if (direction.sqrMagnitude <= Mathf.Epsilon) return false;

            direction.Normalize();
            if (Vector3.Angle(transform.forward, direction) > _muzzleAlignmentLimit) return false;

            var origin = Flatten(_muzzle.position - transform.position);
            var along = Vector3.Dot(origin, direction);
            var discriminant = along * along - origin.sqrMagnitude + distance * distance;
            if (discriminant < 0f) return false;

            var reachDistance = Mathf.Sqrt(discriminant) - along;
            if (reachDistance < 0f) return false;

            reach = origin + direction * reachDistance;
            return true;
        }

        private static Vector3 Flatten(Vector3 vector) => new(vector.x, 0f, vector.z);
    }
}
