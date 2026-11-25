using UnityEngine;

namespace Actors.AI
{
    [RequireComponent(typeof(ConeVision))]
    public class SightAwareness : MonoBehaviour, IAwareness
    {
        [Tooltip("Segundos que sigue persiguiendo despues de perder de vista al jugador.")]
        [SerializeField, Min(0f)] private float _memory = 4f;

        private IVision _vision;
        private float _lastSighting = float.NegativeInfinity;

        private void Awake() => _vision = GetComponent<IVision>();

        public bool Track(Transform prey)
        {
            if (_vision.CanSee(prey)) _lastSighting = Time.time;
            return Time.time - _lastSighting <= _memory;
        }
    }
}
