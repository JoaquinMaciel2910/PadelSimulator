using System;
using UnityEngine;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Resuelve el rebote de la pelota contra superficies planas. Todavía no considera fricción ni giro.
    /// </summary>
    public static class BallBounce
    {
        /// <summary>
        /// Restitución contra el piso. Ajustada para que, con la resistencia del aire incluida,
        /// una caída de 2,54 m suba cerca de 1,40 m, el punto medio de la norma FIP.
        /// </summary>
        public const float GroundRestitution = 0.77f;

        /// <summary>
        /// Si la pelota toca el plano, la apoya sobre la superficie y la hace rebotar.
        /// Si no lo toca, devuelve el mismo estado.
        /// </summary>
        /// <param name="state">Estado de la pelota.</param>
        /// <param name="ball">Propiedades físicas de la pelota.</param>
        /// <param name="pointOnPlane">Un punto cualquiera de la superficie.</param>
        /// <param name="normal">Dirección perpendicular a la superficie, de largo 1, hacia el lado de la pelota.</param>
        /// <param name="restitution">Fracción de la velocidad normal que conserva, entre 0 y 1.</param>
        public static BallState AgainstPlane(
            BallState state, BallParameters ball, Vector3 pointOnPlane, Vector3 normal, float restitution)
        {
            float distance = Vector3.Dot(state.Position - pointOnPlane, normal);
            float penetration = ball.Radius - distance;

            if (penetration < 0f)
                return state;

            Vector3 position = state.Position + penetration * normal;
            Vector3 velocity = Reflect(state.Velocity, normal, restitution);

            return new BallState(position, velocity, state.AngularVelocity);
        }

        /// <summary>
        /// Invierte la parte de la velocidad que choca contra la superficie y la reduce según la restitución.
        /// La parte que se desliza sobre la superficie no cambia.
        /// </summary>
        public static Vector3 Reflect(Vector3 velocity, Vector3 normal, float restitution)
        {
            if (restitution < 0f || restitution > 1f)
                throw new ArgumentOutOfRangeException(nameof(restitution), "Debe estar entre 0 y 1.");

            float normalSpeed = Vector3.Dot(velocity, normal);

            // Positiva: la pelota ya se está alejando de la superficie.
            if (normalSpeed >= 0f)
                return velocity;

            Vector3 normalVelocity = normalSpeed * normal;
            Vector3 tangentVelocity = velocity - normalVelocity;

            return tangentVelocity - restitution * normalVelocity;
        }
    }
}
