using UnityEngine;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Resuelve el rebote de la pelota contra superficies planas, con restitución, fricción y giro.
    /// </summary>
    public static class BallBounce
    {
        /// <summary>
        /// Si la pelota toca el plano, la apoya sobre la superficie y la hace rebotar.
        /// Si no lo toca, devuelve el mismo estado.
        /// </summary>
        /// <param name="state">Estado de la pelota.</param>
        /// <param name="ball">Propiedades físicas de la pelota.</param>
        /// <param name="pointOnPlane">Un punto cualquiera de la superficie.</param>
        /// <param name="normal">Dirección perpendicular a la superficie, de largo 1, hacia el lado de la pelota.</param>
        /// <param name="surface">Propiedades de la superficie.</param>
        public static BallState AgainstPlane(
            BallState state, BallParameters ball, Vector3 pointOnPlane, Vector3 normal, SurfaceParameters surface)
        {
            float distance = Vector3.Dot(state.Position - pointOnPlane, normal);
            float penetration = ball.Radius - distance;

            if (penetration < 0f)
                return state;

            BallState bounced = Bounce(state, ball, normal, surface);
            Vector3 position = state.Position + penetration * normal;

            return new BallState(position, bounced.Velocity, bounced.AngularVelocity);
        }

        /// <summary>
        /// Calcula la velocidad y el giro después de un choque. No mueve la pelota.
        /// </summary>
        public static BallState Bounce(BallState state, BallParameters ball, Vector3 normal, SurfaceParameters surface)
        {
            Vector3 reflectedVelocity = Reflect(state.Velocity, normal, surface.Restitution);

            // Impulso = masa · cambio de velocidad. Cuanto más fuerte es el choque, más puede agarrar la superficie.
            float normalImpulse = ball.Mass * Vector3.Dot(reflectedVelocity - state.Velocity, normal);
            Vector3 centerToContact = -ball.Radius * normal;
            Vector3 frictionImpulse =
                FrictionImpulse(state, ball, normal, centerToContact, surface.Friction * normalImpulse);

            // El mismo impulso cambia el avance y, como actúa en el borde de la pelota, también el giro.
            Vector3 velocity = reflectedVelocity + frictionImpulse / ball.Mass;
            Vector3 angularVelocity =
                state.AngularVelocity + Vector3.Cross(centerToContact, frictionImpulse) / ball.MomentOfInertia;

            return new BallState(state.Position, velocity, angularVelocity);
        }

        /// <summary>
        /// Invierte la parte de la velocidad que choca contra la superficie y la reduce según la restitución.
        /// La parte que se desliza sobre la superficie no cambia.
        /// </summary>
        public static Vector3 Reflect(Vector3 velocity, Vector3 normal, float restitution)
        {
            float normalSpeed = Vector3.Dot(velocity, normal);

            // Positiva: la pelota ya se está alejando de la superficie.
            if (normalSpeed >= 0f)
                return velocity;

            Vector3 normalVelocity = normalSpeed * normal;
            Vector3 tangentVelocity = velocity - normalVelocity;

            return tangentVelocity - restitution * normalVelocity;
        }

        // Empuja en contra del deslizamiento del punto de contacto, sin superar lo que la superficie puede agarrar.
        private static Vector3 FrictionImpulse(
            BallState state, BallParameters ball, Vector3 normal, Vector3 centerToContact, float maxImpulse)
        {
            // Velocidad del punto de contacto: la del avance más la que le suma el giro.
            Vector3 contactVelocity = state.Velocity + Vector3.Cross(state.AngularVelocity, centerToContact);
            Vector3 slipVelocity = Vector3.ProjectOnPlane(contactVelocity, normal);

            // Impulso justo para que el punto de contacto deje de deslizar: la pelota "agarra".
            float inverseEffectiveMass = 1f / ball.Mass + ball.Radius * ball.Radius / ball.MomentOfInertia;
            float gripImpulse = slipVelocity.magnitude / inverseEffectiveMass;

            // Si hace falta más de lo que la superficie puede dar, la pelota "patina".
            return -Mathf.Min(gripImpulse, maxImpulse) * slipVelocity.normalized;
        }
    }
}
