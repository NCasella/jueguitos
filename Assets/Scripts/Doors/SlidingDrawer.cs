using System.Collections;
using Audio;
using UnityEngine;

namespace Doors
{
    public class SlidingDrawer : MonoBehaviour, IOpenable
    {
        [Tooltip("Hacia donde sale el cajon, en los ejes locales del cajon y en metros.")]
        [SerializeField] private Vector3 _openOffset = new(0f, 0f, 1.5f);
        [Tooltip("Espera antes de empezar a deslizar, por ejemplo para que primero se abra la puerta.")]
        [SerializeField, Min(0f)] private float _delay;
        [SerializeField, Min(0.01f)] private float _slideDuration = 2f;
        [SerializeField] private SoundEvent _openSound;

        private Vector3 _closedPosition;
        private Vector3 _openPosition;
        private Coroutine _slide;

        public bool IsOpen { get; private set; }

        public void Open()
        {
            if (IsOpen) return;

            IsOpen = true;
            _closedPosition = transform.position;
            _openPosition = _closedPosition + transform.TransformDirection(_openOffset);

            if (!isActiveAndEnabled)
            {
                transform.position = _openPosition;
                return;
            }

            _slide = StartCoroutine(Slide());
        }

        private IEnumerator Slide()
        {
            if (_delay > 0f) yield return new WaitForSeconds(_delay);

            AudioManager.instance.Play(_openSound, transform.position);

            for (var elapsed = 0f; elapsed < _slideDuration; elapsed += Time.deltaTime)
            {
                var progress = Mathf.SmoothStep(0f, 1f, elapsed / _slideDuration);
                transform.position = Vector3.Lerp(_closedPosition, _openPosition, progress);
                yield return null;
            }

            transform.position = _openPosition;
            _slide = null;
        }

        private void OnDisable()
        {
            if (_slide == null) return;

            StopCoroutine(_slide);
            _slide = null;
            transform.position = _openPosition;
        }

        private void OnDrawGizmosSelected()
        {
            var from = transform.position;
            var to = from + transform.TransformDirection(_openOffset);
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(from, to);
            Gizmos.DrawWireSphere(to, 0.05f);
        }
    }
}
