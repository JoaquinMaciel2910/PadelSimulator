using PadelSim.Gameplay;
using UnityEngine;

namespace PadelSim.Presentation
{
    /// <summary>
    /// Muestra un jugador en la escena. El movimiento lo calcula PlayerMotor y el golpe, Swing.
    /// </summary>
    public class PlayerView : MonoBehaviour
    {
        [SerializeField] private HumanInput _input;
        [SerializeField] private BallView _ball;
        [SerializeField] private CourtSide _side = CourtSide.Near;
        [SerializeField] private PlayerParameters _parameters = new PlayerParameters();
        [SerializeField] private SwingParameters _swing = new SwingParameters();

        private PlayerState _previousState;
        private PlayerState _currentState;
        private SwingCharge _charge;
        private float _centerHeight;

        /// <summary>Fuerza cargada hasta ahora, de 0 a 1.</summary>
        public float Strength => _charge.GetStrength(_swing);

        /// <summary>Cuánto se pasó de la carga completa, de 0 a 1.</summary>
        public float Overcharge => _charge.GetOvercharge(_swing);

        public SwingResult LastResult { get; private set; }

        private void Start()
        {
            if (_input == null || _ball == null)
            {
                Debug.LogError("PlayerView necesita un HumanInput y una pelota.", this);
                enabled = false;
                return;
            }

            // La simulación usa el punto del piso; la cápsula se dibuja desde su centro.
            Vector3 position = transform.position;
            _centerHeight = position.y;
            _currentState = new PlayerState(new Vector3(position.x, 0f, position.z), Vector3.zero);
            _previousState = _currentState;
        }

        private void FixedUpdate()
        {
            PlayerIntent intent = _input.ReadIntent();
            float speedFactor = intent.IsCharging ? _swing.ChargingSpeedFactor : 1f;

            _previousState = _currentState;
            _currentState = PlayerMotor.Step(
                _currentState, intent, _parameters, _side, Time.fixedDeltaTime, speedFactor);

            float strength = Strength;
            _charge = _charge.Step(intent.IsCharging, Time.fixedDeltaTime, out bool wasReleased);
            if (wasReleased)
                ReleaseSwing(strength);
        }

        private void ReleaseSwing(float strength)
        {
            if (!_ball.IsInPlay)
                return;

            LastResult = Swing.Evaluate(_currentState.Position, _ball.State, _swing);
            if (LastResult == SwingResult.Hit)
                _ball.Strike(Swing.GetShotVelocity(strength, _side, _swing), Vector3.zero);
        }

        private void Update()
        {
            // Igual que con la pelota: dibuja un punto intermedio entre los dos últimos estados.
            float progress = (Time.time - Time.fixedTime) / Time.fixedDeltaTime;
            Vector3 position = Vector3.Lerp(_previousState.Position, _currentState.Position, progress);
            transform.position = position + Vector3.up * _centerHeight;
        }
    }
}
