using UnityEngine;

namespace Actors.AI
{
    public interface IVision
    {
        float Range { get; }

        bool CanSee(Transform target);
    }
}
