using PadelSim.Simulation;
using UnityEngine;

namespace PadelSim.Presentation
{
    /// <summary>
    /// Muestra en la escena una pelota lanzada al iniciar. El vuelo lo calcula BallSimulator y el rebote, BallBounce.
    /// </summary>
    public class BallView : MonoBehaviour
    {
        private const float RpmToRadiansPerSecond = 2f * Mathf.PI / 60f;

        // FixedUpdate corre 50 veces por segundo por defecto; con 4 subpasos simulamos a 200.
        private const int SubstepsPerFixedUpdate = 4;

        [SerializeField, Tooltip("Velocidad inicial, en m/s.")]
        private Vector3 _launchVelocity = new Vector3(0f, 3f, 18f);

        [SerializeField, Tooltip("Giro en rpm. Hacia +Z: X positivo es liftado, X negativo es cortado, Y es lateral.")]
        private Vector3 _spinRpm = Vector3.zero;

        private BallParameters _ball;
        private BallState _previousState;
        private BallState _currentState;

        private void Start()
        {
            _ball = BallParameters.Standard;
            _currentState = new BallState(transform.position, _launchVelocity, _spinRpm * RpmToRadiansPerSecond);
            _previousState = _currentState;
        }

        private void FixedUpdate()
        {
            _previousState = _currentState;

            float deltaTime = Time.fixedDeltaTime / SubstepsPerFixedUpdate;
            for (int i = 0; i < SubstepsPerFixedUpdate; i++)
            {
                _currentState = BallSimulator.Step(_currentState, _ball, deltaTime);

                // Por ahora la única superficie es el piso, un plano sin límites en y = 0.
                _currentState = BallBounce.AgainstPlane(
                    _currentState, _ball, Vector3.zero, Vector3.up, BallBounce.GroundRestitution);
            }
        }

        private void Update()
        {
            // Dibuja un punto intermedio entre los dos últimos estados para que el movimiento sea fluido.
            float progress = (Time.time - Time.fixedTime) / Time.fixedDeltaTime;
            transform.position = Vector3.Lerp(_previousState.Position, _currentState.Position, progress);
        }
    }
}
