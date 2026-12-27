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

        private void OnEnable()
        {
            if (_moveAction == null)
            {
                Debug.LogError("HumanInput necesita la acción de movimiento.", this);
                enabled = false;
                return;
            }

            _moveAction.action.Enable();
        }

        public PlayerIntent ReadIntent()
        {
            return enabled ? new PlayerIntent(_moveAction.action.ReadValue<Vector2>()) : default;
        }
    }
}
