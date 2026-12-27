using UnityEngine;

namespace PadelSim.Presentation
{
    /// <summary>
    /// Datos de un tiro de prueba, guardados como archivo. El nombre del archivo es el nombre del tiro.
    /// </summary>
    [CreateAssetMenu(menuName = "Padel/Shot Preset", fileName = "New Shot")]
    public class ShotPreset : ScriptableObject
    {
        [SerializeField, Tooltip("Desde dónde sale, en metros. La red está en Z = 0.")]
        private Vector3 _startPosition = new Vector3(0f, 1f, -8f);

        [SerializeField, Tooltip("Velocidad inicial, en m/s.")]
        private Vector3 _launchVelocity = new Vector3(0f, 4f, 16f);

        [SerializeField, Tooltip("Giro en rpm. Hacia +Z: X positivo es liftado, X negativo es cortado, Y es lateral.")]
        private Vector3 _spinRpm = Vector3.zero;

        public Vector3 StartPosition => _startPosition;

        public Vector3 LaunchVelocity => _launchVelocity;

        public Vector3 SpinRpm => _spinRpm;
    }
}
