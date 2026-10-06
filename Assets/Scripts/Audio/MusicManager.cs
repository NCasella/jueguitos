using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio
{
    public class MusicManager : MonoBehaviour
    {
        public static MusicManager instance;

        [SerializeField] private MusicTrack _playOnStart;
        [SerializeField] private float _fadeSeconds = 1.5f;
        [SerializeField] private AudioMixerGroup _output;

        private AudioSource _current;
        private AudioSource _next;
        private Coroutine _fade;

        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;

            _current = CreateSource();
            _next = CreateSource();
        }

        private void Start()
        {
            if (_playOnStart != null) Play(_playOnStart);
        }

        public void Play(MusicTrack track)
        {
            if (track == null || track.Clip == null) return;
            if (_current.clip == track.Clip && _current.isPlaying) return;

            _next.clip = track.Clip;
            _next.volume = 0f;
            _next.Play();

            StartFade(fadingOut: _current, fadingIn: _next, targetVolume: track.Volume);
            SwapChannels();
        }

        public void Stop()
        {
            if (!_current.isPlaying) return;

            StartFade(fadingOut: _current, fadingIn: null, targetVolume: 0f);
            SwapChannels();
        }

        private AudioSource CreateSource()
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 0f;
            source.volume = 0f;
            source.outputAudioMixerGroup = _output;
            return source;
        }

        private void SwapChannels() => (_current, _next) = (_next, _current);

        private void StartFade(AudioSource fadingOut, AudioSource fadingIn, float targetVolume)
        {
            if (_fade != null) StopCoroutine(_fade);
            _fade = StartCoroutine(Fade(fadingOut, fadingIn, targetVolume));
        }

        private IEnumerator Fade(AudioSource fadingOut, AudioSource fadingIn, float targetVolume)
        {
            float outStart = fadingOut != null ? fadingOut.volume : 0f;
            float inStart = fadingIn != null ? fadingIn.volume : 0f;
            float elapsed = 0f;

            while (elapsed < _fadeSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = _fadeSeconds <= 0f ? 1f : Mathf.Clamp01(elapsed / _fadeSeconds);
                if (fadingOut != null) fadingOut.volume = Mathf.Lerp(outStart, 0f, progress);
                if (fadingIn != null) fadingIn.volume = Mathf.Lerp(inStart, targetVolume, progress);
                yield return null;
            }

            if (fadingOut != null) { fadingOut.volume = 0f; fadingOut.Stop(); }
            if (fadingIn != null) fadingIn.volume = targetVolume;
            _fade = null;
        }
    }
}
