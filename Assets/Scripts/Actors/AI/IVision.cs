using UnityEngine;

namespace Actors.AI
{
    public interface IVision
    {
        bool CanSee(Transform target);
    }
}
