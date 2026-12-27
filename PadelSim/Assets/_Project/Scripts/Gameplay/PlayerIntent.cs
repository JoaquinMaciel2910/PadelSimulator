using UnityEngine;

namespace PadelSim.Gameplay
{
    /// <summary>
    /// Lo que un jugador quiere hacer en este momento. No importa si lo decide un joystick, el teclado o la IA.
    /// </summary>
    public readonly struct PlayerIntent
    {
        /// <summary>Hacia dónde quiere ir: X a lo ancho de la cancha e Y a lo largo. Su largo va de 0 a 1.</summary>
        public readonly Vector2 Move;

        public PlayerIntent(Vector2 move)
        {
            Move = Vector2.ClampMagnitude(move, 1f);
        }
    }
}
