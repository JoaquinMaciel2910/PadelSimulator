using UnityEngine;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Calcula el vuelo de la pelota. Por ahora, solo con gravedad.
    /// </summary>
    public static class BallSimulator
    {
        /// <summary>Aceleración de la gravedad, en m/s².</summary>
        public static readonly Vector3 Gravity = new Vector3(0f, -9.81f, 0f);

        /// <summary>
        /// Avanza la pelota un paso. La mueve con el promedio entre la velocidad inicial y la final,
        /// que es exacto cuando la aceleración es constante.
        /// </summary>
        /// <param name="state">Estado al comienzo del paso.</param>
        /// <param name="deltaTime">Duración del paso, en segundos.</param>
        public static BallState Step(BallState state, float deltaTime)
        {
            Vector3 velocity = state.Velocity + Gravity * deltaTime;
            Vector3 averageVelocity = (state.Velocity + velocity) * 0.5f;
            Vector3 position = state.Position + averageVelocity * deltaTime;

            return new BallState(position, velocity);
        }
    }
}
