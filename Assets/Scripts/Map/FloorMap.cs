using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Map
{
    public class FloorMap : MonoBehaviour, IFloorMap
    {
        private const float ElevationTolerance = 0.5f;

        [SerializeField] private Vector2 _footprintSize = new(60f, 50f);

        public Rect Footprint
        {
            get
            {
                var centre = new Vector2(transform.position.x, transform.position.z);
                return new Rect(centre - _footprintSize / 2f, _footprintSize);
            }
        }

        public IReadOnlyList<MapFloor> Floors =>
            GetComponentsInChildren<MapFloor>().OrderBy(floor => floor.Elevation).ToArray();

        IReadOnlyList<IMapFloor> IFloorMap.Floors => Floors;

        public IMapFloor FloorAt(float height) =>
            Floors.LastOrDefault(floor => floor.Elevation - ElevationTolerance <= height);

        public IMapFloor NearestFloor(float height) =>
            Floors.OrderBy(floor => Mathf.Abs(floor.Elevation - height)).FirstOrDefault();

        public Vector2 ToMapPoint(Vector3 position) =>
            Rect.PointToNormalized(Footprint, new Vector2(position.x, position.z));

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            DrawFootprintAt(transform.position.y);
            foreach (var floor in Floors) DrawFootprintAt(floor.Elevation);
        }

        private void DrawFootprintAt(float height)
        {
            var footprint = Footprint;
            var centre = new Vector3(footprint.center.x, height, footprint.center.y);
            Gizmos.DrawWireCube(centre, new Vector3(footprint.width, 0f, footprint.height));
        }
    }
}
