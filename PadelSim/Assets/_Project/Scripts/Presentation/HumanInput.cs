using PadelSim.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PadelSim.Presentation
{
    /// <summary>
    /// Traduce el joystick o el teclado a lo que el jugador quiere hacer.
    /// </summary>
    public class HumanInput : MonoBehaviour
    {
        [SerializeField, Tooltip("Acción Player/Move de InputSystem_Actions.")]
        private InputActionReference _moveAction;

        [SerializeField, Tooltip("Acción Player/Attack de InputSystem_Actions.")]
        private InputActionReference _swingAction;

        private void OnEnable()
        {
            if (_moveAction == null || _swingAction == null)
            {
                Debug.LogError("HumanInput necesita las acciones de movimiento y de golpe.", this);
                enabled = false;
                return;
            }

            _moveAction.action.Enable();
            _swingAction.action.Enable();
        }

        public PlayerIntent ReadIntent()
        {
            if (!enabled)
                return default;

            return new PlayerIntent(_moveAction.action.ReadValue<Vector2>(), _swingAction.action.IsPressed());
        }
    }
}
