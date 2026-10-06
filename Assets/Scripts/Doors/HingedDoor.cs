using System.Collections;
using Audio;
using UnityEngine;

namespace Doors
{
    public class HingedDoor : MonoBehaviour, IOpenable
    {
        [Tooltip("Punto de la bisagra, en coordenadas locales de la puerta.")]
        [SerializeField] private Vector3 _hinge;
        [SerializeField] private float _openAngle = 90f;
        [SerializeField, Min(0.01f)] private float _swingDuration = 1.2f;
        [SerializeField] private SoundEvent _openSound;

        private Vector3 _pivot;
        private float _swung;
        private Coroutine _swing;

        public bool IsOpen { get; private set; }

        public void Open()
        {
            if (IsOpen) return;

            IsOpen = true;
            _pivot = transform.TransformPoint(_hinge);

            if (!isActiveAndEnabled)
            {
                SwingTo(_openAngle);
                return;
            }

            AudioManager.instance.Play(_openSound, transform.position);
            _swing = StartCoroutine(Swing());
        }

        private IEnumerator Swing()
        {
            for (var elapsed = 0f; elapsed < _swingDuration; elapsed += Time.deltaTime)
            {
                SwingTo(_openAngle * Mathf.SmoothStep(0f, 1f, elapsed / _swingDuration));
                yield return null;
            }

            SwingTo(_openAngle);
            _swing = null;
        }

        private void OnDisable()
        {
            if (_swing == null) return;

            StopCoroutine(_swing);
            _swing = null;
            SwingTo(_openAngle);
        }

        private void SwingTo(float angle)
        {
            transform.RotateAround(_pivot, Vector3.up, angle - _swung);
            _swung = angle;
        }

        private void OnDrawGizmosSelected()
        {
            var pivot = transform.TransformPoint(_hinge);
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(pivot + Vector3.down, pivot + Vector3.up);
            Gizmos.DrawWireSphere(pivot, 0.05f);
        }
    }
}
