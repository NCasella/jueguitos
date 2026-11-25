using UnityEngine;

namespace Actors.AI
{
    public class RelentlessAwareness : MonoBehaviour, IAwareness
    {
        public bool Track(Transform prey) => prey != null;
    }
}
