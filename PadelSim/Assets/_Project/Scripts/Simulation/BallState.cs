using UnityEngine;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Estado de la pelota en un instante. Es inmutable: cada paso produce un estado nuevo.
    /// </summary>
    public readonly struct BallState
    {
        /// <summary>Posición del centro, en metros.</summary>
        public readonly Vector3 Position;

        /// <summary>Velocidad, en metros por segundo.</summary>
        public readonly Vector3 Velocity;

        public BallState(Vector3 position, Vector3 velocity)
        {
            Position = position;
            Velocity = velocity;
        }
    }
}
