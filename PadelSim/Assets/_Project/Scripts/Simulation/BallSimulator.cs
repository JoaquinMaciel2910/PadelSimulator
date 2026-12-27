using UnityEngine;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Calcula el vuelo de la pelota, con gravedad, resistencia del aire y efecto Magnus.
    /// </summary>
    public static class BallSimulator
    {
        /// <summary>Aceleración de la gravedad, en m/s².</summary>
        public static readonly Vector3 Gravity = new Vector3(0f, -9.81f, 0f);

        /// <summary>Densidad del aire, en kg/m³.</summary>
        public const float AirDensity = 1.2f;

        /// <summary>
        /// Avanza la pelota un paso. La mueve con el promedio entre la velocidad inicial y la final,
        /// que es exacto cuando la aceleración es constante. El giro no se frena en el aire.
        /// </summary>
        /// <param name="state">Estado al comienzo del paso.</param>
        /// <param name="ball">Propiedades físicas de la pelota.</param>
        /// <param name="deltaTime">Duración del paso, en segundos.</param>
        public static BallState Step(BallState state, BallParameters ball, float deltaTime)
        {
            Vector3 acceleration = Gravity
                + DragAcceleration(state.Velocity, ball)
                + MagnusAcceleration(state.Velocity, state.AngularVelocity, ball);

            Vector3 velocity = state.Velocity + acceleration * deltaTime;
            Vector3 averageVelocity = (state.Velocity + velocity) * 0.5f;
            Vector3 position = state.Position + averageVelocity * deltaTime;

            return new BallState(position, velocity, state.AngularVelocity);
        }

        // F = ½ · ρ · Cd · A · v², en contra del movimiento, y a = F / m.
        // velocity.magnitude * velocity equivale a v² con la dirección de la velocidad.
        private static Vector3 DragAcceleration(Vector3 velocity, BallParameters ball)
        {
            return -AirFactor(ball) * ball.DragCoefficient * velocity.magnitude * velocity;
        }

        // F = ½ · ρ · Cl · A · v², perpendicular al giro y al avance, y a = F / m.
        private static Vector3 MagnusAcceleration(Vector3 velocity, Vector3 angularVelocity, BallParameters ball)
        {
            Vector3 cross = Vector3.Cross(angularVelocity, velocity);

            // Sin giro, sin avance o con el eje de giro paralelo al avance no hay desvío.
            if (cross == Vector3.zero)
                return Vector3.zero;

            // |ω × v| / v es la parte del giro perpendicular al avance, la única que desvía la pelota.
            float speed = velocity.magnitude;
            float effectiveSpin = cross.magnitude / speed;
            float spinRatio = ball.Radius * effectiveSpin / speed;

            return AirFactor(ball) * LiftCoefficient(spinRatio) * speed * speed * cross.normalized;
        }

        // Ajuste provisorio de pelotas de tenis: crece con el giro y nunca supera 0,5. Falta calibrarlo para pádel.
        private static float LiftCoefficient(float spinRatio)
        {
            return spinRatio / (2f * spinRatio + 1f);
        }

        // Parte común de las dos fuerzas del aire: ½ · ρ · A / m.
        private static float AirFactor(BallParameters ball)
        {
            return 0.5f * AirDensity * ball.CrossSectionArea / ball.Mass;
        }
    }
}
