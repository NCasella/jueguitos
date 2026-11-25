using UnityEngine;

namespace Actors.AI
{
    public interface IAwareness
    {
        bool Track(Transform prey);
    }
}
