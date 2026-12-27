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

        /// <summary>
        /// Velocidad angular, en radianes por segundo. La dirección es el eje de giro y el largo, la rapidez.
        /// Si la pelota avanza hacia +Z, un giro en +X es liftado y uno en -X, cortado.
        /// </summary>
        public readonly Vector3 AngularVelocity;

        public BallState(Vector3 position, Vector3 velocity, Vector3 angularVelocity)
        {
            Position = position;
            Velocity = velocity;
            AngularVelocity = angularVelocity;
        }
    }
}
