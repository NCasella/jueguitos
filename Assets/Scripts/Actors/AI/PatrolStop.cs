using UnityEngine;

namespace Actors.AI
{
    public class PatrolStop : MonoBehaviour
    {
        [Tooltip("Segundos que el actor se queda parado al llegar a este waypoint.")]
        [SerializeField, Min(0f)] private float _duration = 3f;

        public float Duration => _duration;
    }
}
