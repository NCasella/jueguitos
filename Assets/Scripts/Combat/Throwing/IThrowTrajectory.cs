using System;
using UnityEngine;

namespace Combat.Throwing
{
    public interface IThrowTrajectory
    {
        event Action<bool> OnAimingChanged;

        bool IsAiming { get; }
        Vector3 LaunchOrigin { get; }
        Vector3 LaunchVelocity { get; }
        bool IsThrower(Collider collider);
    }
}
