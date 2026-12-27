using PadelSim.Simulation;
using UnityEngine;

namespace PadelSim.Gameplay
{
    /// <summary>
    /// Calcula el movimiento de un jugador, con inercia y sin salir de su mitad de la cancha.
    /// </summary>
    public static class PlayerMotor
    {
        /// <summary>Avanza al jugador un paso.</summary>
        /// <param name="state">Estado al comienzo del paso.</param>
        /// <param name="intent">Lo que el jugador quiere hacer.</param>
        /// <param name="player">Capacidades físicas del jugador.</param>
        /// <param name="side">Mitad de la cancha que ocupa.</param>
        /// <param name="deltaTime">Duración del paso, en segundos.</param>
        /// <param name="speedFactor">Fracción de la velocidad máxima disponible: baja mientras carga un golpe.</param>
        public static PlayerState Step(
            PlayerState state, PlayerIntent intent, PlayerParameters player, CourtSide side, float deltaTime,
            float speedFactor = 1f)
        {
            var targetVelocity = new Vector3(intent.Move.x, 0f, intent.Move.y) * (player.MaxSpeed * speedFactor);

            // Se acerca a la velocidad deseada de a poco: esa demora es la inercia.
            bool isStopping = intent.Move == Vector2.zero;
            float maxChange = (isStopping ? player.Deceleration : player.Acceleration) * deltaTime;
            Vector3 velocity = Vector3.MoveTowards(state.Velocity, targetVelocity, maxChange);

            Vector3 averageVelocity = (state.Velocity + velocity) * 0.5f;
            Vector3 position = state.Position + averageVelocity * deltaTime;

            return KeepInsideCourt(position, velocity, player.Radius, side);
        }

        private static PlayerState KeepInsideCourt(Vector3 position, Vector3 velocity, float radius, CourtSide side)
        {
            float maxX = CourtDimensions.HalfWidth - radius;
            float nearestToNet = radius;
            float farthestFromNet = CourtDimensions.HalfLength - radius;

            float minZ = side == CourtSide.Near ? -farthestFromNet : nearestToNet;
            float maxZ = side == CourtSide.Near ? -nearestToNet : farthestFromNet;

            var allowed = new Vector3(
                Mathf.Clamp(position.x, -maxX, maxX), position.y, Mathf.Clamp(position.z, minZ, maxZ));

            // Al chocar contra un límite pierde la velocidad en esa dirección, pero puede deslizarse a lo largo.
            if (allowed.x != position.x)
                velocity.x = 0f;
            if (allowed.z != position.z)
                velocity.z = 0f;

            return new PlayerState(allowed, velocity);
        }
    }
}
