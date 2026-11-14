using Inventory;
using UnityEngine;

namespace Combat.Throwing
{
    public interface IThrowTrajectory : IHeldObject
    {
        Vector3 LaunchOrigin { get; }
        Vector3 LaunchVelocity { get; }
        bool IsThrower(Collider collider);
    }
}
