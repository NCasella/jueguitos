using UnityEngine;

namespace UI
{
    public class UnscaledPulse : MonoBehaviour
    {
        [SerializeField] private float _amplitude = 0.15f;
        [SerializeField] private float _cyclesPerSecond = 1.5f;

        private Vector3 _baseScale;

        private void Awake() => _baseScale = transform.localScale;

        private void OnDisable() => transform.localScale = _baseScale;

        private void Update()
        {
            float wave = Mathf.Sin(Time.unscaledTime * _cyclesPerSecond * 2f * Mathf.PI);
            transform.localScale = _baseScale * (1f + _amplitude * wave);
        }
    }
}
