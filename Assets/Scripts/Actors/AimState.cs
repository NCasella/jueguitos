using UnityEngine;

namespace Actors
{
    /// <summary>
    /// Estado de apuntado del jugador: si esta apuntando y a que angulo vertical. Es la unica
    /// fuente de verdad; el input lo escribe y los drivers de animacion e IK lo leen. Asi la pose
    /// del brazo y el IK de la mano no se acoplan a quien decide apuntar ni entre si.
    /// </summary>
    public class AimState : MonoBehaviour
    {
        [Tooltip("Cuanto puede subir o bajar la punteria, en grados desde el horizonte.")]
        [SerializeField] private float _pitchRange = 45f;

        [Tooltip("Que tan rapido sube o baja la punteria, en grados por segundo.")]
        [SerializeField] private float _pitchSpeed = 90f;

        public float PitchSpeed => _pitchSpeed;

        public bool IsAiming { get; private set; }

        /// <summary>Grados desde el horizonte. Positivo apunta hacia arriba.</summary>
        public float Pitch { get; private set; }

        public void SetAiming(bool aiming)
        {
            IsAiming = aiming;
            if (!aiming) Pitch = 0f;
        }

        public void AdjustPitch(float direction, float deltaTime)
        {
            if (!IsAiming) return;
            Pitch = Mathf.Clamp(Pitch + direction * _pitchSpeed * deltaTime, -_pitchRange, _pitchRange);
        }
    }
}
