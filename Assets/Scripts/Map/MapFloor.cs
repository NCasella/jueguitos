using UnityEngine;

namespace Map
{
    public class MapFloor : MonoBehaviour, IMapFloor
    {
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _image;

        public string DisplayName => _displayName;
        public Sprite Image => _image;
        public float Elevation => transform.position.y;
    }
}
