using PadelSim.Simulation;
using UnityEngine;

namespace PadelSim.Gameplay
{
    /// <summary>
    /// Decide qué pasa al soltar un golpe y con qué velocidad sale la pelota.
    /// </summary>
    public static class Swing
    {
        /// <summary>Indica si le pega a la pelota o, si no, por qué le erra.</summary>
        /// <param name="playerPosition">Punto del piso sobre el que está parado el jugador.</param>
        /// <param name="ball">Estado de la pelota al soltar el golpe.</param>
        /// <param name="swing">Valores del golpe.</param>
        public static SwingResult Evaluate(Vector3 playerPosition, BallState ball, SwingParameters swing)
        {
            Vector3 toPlayer = playerPosition - ball.Position;
            toPlayer.y = 0f;

            bool isInReach = toPlayer.magnitude <= swing.Reach && ball.Position.y <= swing.MaxHitHeight;
            if (isInReach)
                return SwingResult.Hit;

            // Si la pelota se acerca, todavía no llegó. Sirve igual cuando vuelve desde el cristal del fondo.
            bool isApproaching = Vector3.Dot(ball.Velocity, toPlayer) > 0f;

            return isApproaching ? SwingResult.TooEarly : SwingResult.TooLate;
        }

        /// <summary>
        /// Velocidad con la que sale la pelota, derecho hacia el otro lado. Los tiros suaves salen más altos.
        /// Provisorio: en el paso 5c se calculará a partir del lugar al que se apunta.
        /// </summary>
        /// <param name="strength">Fuerza del golpe, de 0 a 1.</param>
        /// <param name="side">Mitad de la cancha desde la que pega.</param>
        /// <param name="swing">Valores del golpe.</param>
        public static Vector3 GetShotVelocity(float strength, CourtSide side, SwingParameters swing)
        {
            float speed = Mathf.Lerp(swing.SoftSpeed, swing.HardSpeed, strength);
            float angle = Mathf.Lerp(swing.SoftAngle, swing.HardAngle, strength) * Mathf.Deg2Rad;
            float forward = side == CourtSide.Near ? 1f : -1f;

            return new Vector3(0f, Mathf.Sin(angle), Mathf.Cos(angle) * forward) * speed;
        }
    }
}
