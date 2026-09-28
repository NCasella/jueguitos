using Life;
using UnityEngine;

namespace Enemies
{
    public interface ITargetProvider
    {
        bool HasTarget { get; }
        Vector3 Position { get; }
        IDamageable Damageable { get; }
    }
}
