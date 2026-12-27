using UnityEngine;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Calcula el vuelo de la pelota, con gravedad y resistencia del aire.
    /// </summary>
    public static class BallSimulator
    {
        /// <summary>Aceleración de la gravedad, en m/s².</summary>
        public static readonly Vector3 Gravity = new Vector3(0f, -9.81f, 0f);

        /// <summary>Densidad del aire, en kg/m³.</summary>
        public const float AirDensity = 1.2f;

        /// <summary>
        /// Avanza la pelota un paso. La mueve con el promedio entre la velocidad inicial y la final,
        /// que es exacto cuando la aceleración es constante.
        /// </summary>
        /// <param name="state">Estado al comienzo del paso.</param>
        /// <param name="ball">Propiedades físicas de la pelota.</param>
        /// <param name="deltaTime">Duración del paso, en segundos.</param>
        public static BallState Step(BallState state, BallParameters ball, float deltaTime)
        {
            Vector3 acceleration = Gravity + DragAcceleration(state.Velocity, ball);

            Vector3 velocity = state.Velocity + acceleration * deltaTime;
            Vector3 averageVelocity = (state.Velocity + velocity) * 0.5f;
            Vector3 position = state.Position + averageVelocity * deltaTime;

            return new BallState(position, velocity);
        }

        // F = ½ · ρ · Cd · A · v², en contra del movimiento, y a = F / m.
        // velocity.magnitude * velocity equivale a v² con la dirección de la velocidad.
        private static Vector3 DragAcceleration(Vector3 velocity, BallParameters ball)
        {
            float dragFactor = 0.5f * AirDensity * ball.DragCoefficient * ball.CrossSectionArea / ball.Mass;

            return -dragFactor * velocity.magnitude * velocity;
        }
    }
}
