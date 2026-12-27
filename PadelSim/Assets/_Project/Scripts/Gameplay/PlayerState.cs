using UnityEngine;

namespace PadelSim.Gameplay
{
    /// <summary>
    /// Estado de un jugador en un instante. Es inmutable: cada paso produce un estado nuevo.
    /// </summary>
    public readonly struct PlayerState
    {
        /// <summary>Punto del piso sobre el que está parado, en metros.</summary>
        public readonly Vector3 Position;

        /// <summary>Velocidad sobre el piso, en metros por segundo.</summary>
        public readonly Vector3 Velocity;

        public PlayerState(Vector3 position, Vector3 velocity)
        {
            Position = position;
            Velocity = velocity;
        }
    }
}
