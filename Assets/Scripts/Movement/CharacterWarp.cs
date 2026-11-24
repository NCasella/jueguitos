using UnityEngine;

namespace Movement
{
    [RequireComponent(typeof(CharacterController))]
    public class CharacterWarp : MonoBehaviour, IWarpable
    {
        public void WarpTo(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);
            Physics.SyncTransforms();
        }
    }
}
