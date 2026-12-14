using Map;
using UnityEngine;

namespace UI
{
    public class MapFloorLabels : MonoBehaviour
    {
        [SerializeField] private MapFloor _floor;

        public IMapFloor Floor => _floor;
    }
}
