using UnityEngine;

namespace Audio
{
    [CreateAssetMenu(fileName = "SoundEvent", menuName = "Audio/Sound Event")]
    public class SoundEvent : ScriptableObject
    {
        [SerializeField] private AudioClip[] _clips;
        [SerializeField, Range(0f, 1f)] private float volume = 1f;
        [SerializeField] private Vector2 pitchRange = new(1f, 1f);
        [SerializeField, Range(0f, 1f)] private float spatialBlend = 1f;

        public float Volume => volume;
        public float SpatialBlend => spatialBlend;
        public float Pitch => Random.Range(pitchRange.x, pitchRange.y);

        public AudioClip PickClip() =>
            _clips == null || _clips.Length == 0 ? null : _clips[Random.Range(0, _clips.Length)];
    }
}
