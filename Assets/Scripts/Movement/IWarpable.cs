using UnityEngine;

namespace Movement
{
    public interface IWarpable
    {
        void WarpTo(Vector3 position, Quaternion rotation);
    }
}
