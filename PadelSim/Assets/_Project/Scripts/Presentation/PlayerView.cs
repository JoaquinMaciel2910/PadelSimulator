using PadelSim.Gameplay;
using UnityEngine;

namespace PadelSim.Presentation
{
    /// <summary>
    /// Muestra un jugador en la escena. El movimiento lo calcula PlayerMotor.
    /// </summary>
    public class PlayerView : MonoBehaviour
    {
        [SerializeField] private HumanInput _input;
        [SerializeField] private CourtSide _side = CourtSide.Near;
        [SerializeField] private PlayerParameters _parameters = new PlayerParameters();

        private PlayerState _previousState;
        private PlayerState _currentState;
        private float _centerHeight;

        private void Start()
        {
            if (_input == null)
            {
                Debug.LogError("PlayerView necesita un HumanInput.", this);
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
            _previousState = _currentState;
            _currentState = PlayerMotor.Step(
                _currentState, _input.ReadIntent(), _parameters, _side, Time.fixedDeltaTime);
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
