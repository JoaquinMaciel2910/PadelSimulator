using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PadelSim.Presentation
{
    /// <summary>
    /// Laboratorio de pelota: elige un tiro de una lista y lo lanza, con joystick o teclado.
    /// </summary>
    public class BallLauncher : MonoBehaviour
    {
        [SerializeField] private BallView _ball;
        [SerializeField] private ShotPreset[] _shots;
        [SerializeField] private PhysicsTuning _tuning;

        private InputAction _launchAction;
        private InputAction _nextAction;
        private InputAction _previousAction;
        private int _selectedIndex;

        private void Awake()
        {
            // En un joystick de PlayStation: buttonSouth es la X, y los shoulder son R1 y L1.
            _launchAction = CreateButton("Launch", "<Gamepad>/buttonSouth", "<Keyboard>/space");
            _nextAction = CreateButton("Next Shot", "<Gamepad>/rightShoulder", "<Keyboard>/rightArrow");
            _previousAction = CreateButton("Previous Shot", "<Gamepad>/leftShoulder", "<Keyboard>/leftArrow");

            bool hasShots = _shots != null && _shots.Length > 0 && !Array.Exists(_shots, shot => shot == null);
            if (_ball == null || _tuning == null || !hasShots)
            {
                Debug.LogError("BallLauncher necesita una pelota, un Physics Tuning y una lista de tiros sin lugares vacíos.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            _launchAction.Enable();
            _nextAction.Enable();
            _previousAction.Enable();
        }

        private void OnDisable()
        {
            _launchAction.Disable();
            _nextAction.Disable();
            _previousAction.Disable();
        }

        private void Update()
        {
            if (_nextAction.WasPressedThisFrame())
                SelectShot(_selectedIndex + 1);

            if (_previousAction.WasPressedThisFrame())
                SelectShot(_selectedIndex - 1);

            if (_launchAction.WasPressedThisFrame())
                _ball.Launch(_shots[_selectedIndex], _tuning);
        }

        // Interfaz mínima de prueba; la del juego se hará con el sistema de UI de Unity.
        private void OnGUI()
        {
            GUI.Label(new Rect(20f, 20f, 500f, 25f),
                $"Tiro {_selectedIndex + 1}/{_shots.Length}: {_shots[_selectedIndex].name}");
            GUI.Label(new Rect(20f, 45f, 500f, 25f),
                "Lanzar: X o Espacio.  Cambiar: L1 / R1 o flechas.");
        }

        // Al pasar el último vuelve al primero, y al revés.
        private void SelectShot(int index)
        {
            _selectedIndex = (index + _shots.Length) % _shots.Length;
        }

        private static InputAction CreateButton(string actionName, string gamepadPath, string keyboardPath)
        {
            var action = new InputAction(actionName, InputActionType.Button);
            action.AddBinding(gamepadPath);
            action.AddBinding(keyboardPath);

            return action;
        }
    }
}
