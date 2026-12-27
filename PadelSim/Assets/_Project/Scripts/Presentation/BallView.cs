using System.Collections.Generic;
using PadelSim.Simulation;
using UnityEngine;

namespace PadelSim.Presentation
{
    /// <summary>
    /// Muestra una pelota en la escena. El vuelo y los rebotes los calcula CourtSimulator.
    /// </summary>
    public class BallView : MonoBehaviour
    {
        private const float RpmToRadiansPerSecond = 2f * Mathf.PI / 60f;

        // FixedUpdate corre 50 veces por segundo por defecto; con 4 subpasos simulamos a 200.
        private const int SubstepsPerFixedUpdate = 4;

        [SerializeField, Tooltip("Si está activo, se lanza sola al iniciar, con los valores de abajo.")]
        private bool _launchOnStart = true;

        [SerializeField, Tooltip("Velocidad inicial, en m/s.")]
        private Vector3 _launchVelocity = new Vector3(0f, 3f, 18f);

        [SerializeField, Tooltip("Giro en rpm. Hacia +Z: X positivo es liftado, X negativo es cortado, Y es lateral.")]
        private Vector3 _spinRpm = Vector3.zero;

        private BallParameters _ball;
        private IReadOnlyList<CourtPanel> _panels;
        private BallState _previousState;
        private BallState _currentState;
        private bool _isLaunched;

        public BallState State => _currentState;

        public BallParameters Parameters => _ball;

        public bool IsInPlay => _isLaunched;

        private void Start()
        {
            if (_launchOnStart)
            {
                Launch(
                    transform.position, _launchVelocity, _spinRpm, BallParameters.Standard, CourtLayout.Panels);
            }
        }

        /// <summary>Lanza la pelota con los datos de un tiro y los valores físicos de prueba, aunque ya esté en vuelo.</summary>
        public void Launch(ShotPreset shot, PhysicsTuning tuning)
        {
            Launch(
                shot.StartPosition, shot.LaunchVelocity, shot.SpinRpm, tuning.CreateBall(), tuning.CreatePanels());
        }

        /// <summary>Cambia la velocidad y el giro de la pelota en vuelo, desde donde está.</summary>
        public void Strike(Vector3 velocity, Vector3 spinRpm)
        {
            _currentState = new BallState(_currentState.Position, velocity, spinRpm * RpmToRadiansPerSecond);
        }

        private void Launch(
            Vector3 position, Vector3 velocity, Vector3 spinRpm, BallParameters ball, IReadOnlyList<CourtPanel> panels)
        {
            _ball = ball;
            _panels = panels;
            _currentState = new BallState(position, velocity, spinRpm * RpmToRadiansPerSecond);
            _previousState = _currentState;
            _isLaunched = true;

            // Borra la estela del tiro anterior, para que no quede una línea hasta el nuevo punto de salida.
            transform.position = position;
            if (TryGetComponent(out TrailRenderer trail))
                trail.Clear();
        }

        private void FixedUpdate()
        {
            if (!_isLaunched)
                return;

            _previousState = _currentState;

            float deltaTime = Time.fixedDeltaTime / SubstepsPerFixedUpdate;
            for (int i = 0; i < SubstepsPerFixedUpdate; i++)
            {
                _currentState = CourtSimulator.Step(_currentState, _ball, _panels, deltaTime);
            }
        }

        private void Update()
        {
            if (!_isLaunched)
                return;

            // Dibuja un punto intermedio entre los dos últimos estados para que el movimiento sea fluido.
            float progress = (Time.time - Time.fixedTime) / Time.fixedDeltaTime;
            transform.position = Vector3.Lerp(_previousState.Position, _currentState.Position, progress);
        }
    }
}
