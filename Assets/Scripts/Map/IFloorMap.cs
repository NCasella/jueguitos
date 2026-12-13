using System.Collections.Generic;
using UnityEngine;

namespace Map
{
    public interface IFloorMap
    {
        IReadOnlyList<IMapFloor> Floors { get; }
        IMapFloor FloorAt(float height);
        IMapFloor NearestFloor(float height);
        Vector2 ToMapPoint(Vector3 position);
    }
}
