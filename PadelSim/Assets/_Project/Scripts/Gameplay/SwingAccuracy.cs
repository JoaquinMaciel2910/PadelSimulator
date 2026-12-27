using PadelSim.Simulation;
using UnityEngine;

namespace PadelSim.Gameplay
{
    /// <summary>
    /// Mide qué tan bien ejecutó el golpe el jugador y empeora el tiro según la causa.
    /// </summary>
    public static class SwingAccuracy
    {
        /// <summary>Mide las fallas del golpe en el momento de soltarlo.</summary>
        /// <param name="player">Estado del jugador.</param>
        /// <param name="maxPlayerSpeed">Velocidad máxima del jugador, en m/s.</param>
        /// <param name="side">Mitad de la cancha que ocupa.</param>
        /// <param name="ball">Estado de la pelota.</param>
        /// <param name="overcharge">Cuánto se pasó de carga, de 0 a 1.</param>
        /// <param name="reach">Distancia máxima a la que llega, en metros.</param>
        /// <param name="accuracy">Valores de precisión.</param>
        public static ContactErrors Measure(
            PlayerState player, float maxPlayerSpeed, CourtSide side, BallState ball, float overcharge, float reach,
            AccuracyParameters accuracy)
        {
            Vector3 toBall = ball.Position - player.Position;
            toBall.y = 0f;
            float distance = toBall.magnitude;
            float forward = side == CourtSide.Near ? 1f : -1f;
            float distanceBehind = -toBall.z * forward;

            // InverseLerp dice qué tan lejos está un valor entre dos extremos, de 0 a 1.
            return new ContactErrors(
                overcharge,
                stretch: Mathf.InverseLerp(accuracy.MaxComfortableDistance, reach, distance),
                jam: Mathf.InverseLerp(accuracy.MinComfortableDistance, 0f, distance),
                late: Mathf.InverseLerp(0f, accuracy.WorstLateDistance, distanceBehind),
                running: Mathf.InverseLerp(
                    accuracy.SteadySpeedRatio, 1f, player.Velocity.magnitude / maxPlayerSpeed),
                ballSide: toBall.x >= 0f ? 1f : -1f);
        }

        /// <summary>Empeora un tiro según sus fallas.</summary>
        /// <param name="velocity">Velocidad del tiro perfecto.</param>
        /// <param name="errors">Fallas del golpe.</param>
        /// <param name="luck">Azar del golpe, de -1 a 1 en cada eje. Con cero, solo cuentan las fallas.</param>
        /// <param name="accuracy">Valores de precisión.</param>
        public static Vector3 Apply(
            Vector3 velocity, ContactErrors errors, Vector2 luck, AccuracyParameters accuracy)
        {
            float speed = velocity.magnitude;
            float horizontalSpeed = new Vector2(velocity.x, velocity.z).magnitude;
            float heading = Mathf.Atan2(velocity.x, velocity.z) * Mathf.Rad2Deg;
            float elevation = Mathf.Atan2(velocity.y, horizontalSpeed) * Mathf.Rad2Deg;

            float spread = accuracy.BaseSpread + accuracy.RunningSpread * errors.Running;
            elevation += accuracy.OverchargeLift * errors.Overcharge + spread * luck.y;

            // Hacia el fondo, un rumbo mayor es más a la derecha en X; al volver, es al revés.
            float outward = errors.BallSide * (velocity.z >= 0f ? 1f : -1f);
            heading += accuracy.LateDeviation * errors.Late * outward + spread * luck.x;

            speed *= 1f - accuracy.DistanceWeakness * Mathf.Max(errors.Stretch, errors.Jam);

            return FromAngles(heading * Mathf.Deg2Rad, elevation * Mathf.Deg2Rad) * speed;
        }

        private static Vector3 FromAngles(float heading, float elevation)
        {
            float horizontal = Mathf.Cos(elevation);

            return new Vector3(Mathf.Sin(heading) * horizontal, Mathf.Sin(elevation), Mathf.Cos(heading) * horizontal);
        }
    }
}
