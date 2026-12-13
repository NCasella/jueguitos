using UnityEngine;

namespace Map
{
    public interface IMapFloor
    {
        string DisplayName { get; }
        Sprite Image { get; }
        float Elevation { get; }
    }
}
