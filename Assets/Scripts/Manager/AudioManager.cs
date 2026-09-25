using System.Collections.Generic;
using Audio;
using UnityEngine;

namespace Manager
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager instance;

        [SerializeField] private int _poolSize = 16;

        private readonly List<AudioSource> _pool = new();

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;

            for (int i = 0; i < _poolSize; i++)
            {
                GameObject go = new GameObject($"SfxSource_{i}");
                go.transform.parent = transform;
                AudioSource source = go.AddComponent<AudioSource>();
                source.playOnAwake = false;
                _pool.Add(source);
            }
        }

        public void Play(SoundEvent sound, Vector3 position)
        {
            if (sound == null) return;

            AudioClip clip = sound.PickClip();
            if (clip == null) return;

            AudioSource source = GetFreeSource();
            source.transform.position = position;
            source.spatialBlend = sound.SpatialBlend;
            source.pitch = sound.Pitch;
            source.PlayOneShot(clip, sound.Volume);
        }

        private AudioSource GetFreeSource()
        {
            foreach (AudioSource source in _pool)
                if (!source.isPlaying) return source;

            return _pool[0];
        }
    }
}
