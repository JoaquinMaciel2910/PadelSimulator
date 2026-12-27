using PadelSim.Simulation;
using UnityEngine;

namespace PadelSim.Gameplay
{
    /// <summary>
    /// Decide qué pasa al soltar un golpe: si le pega, con qué fuerza y hacia dónde.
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

        /// <summary>Rapidez con la que sale la pelota, en m/s, según la fuerza cargada.</summary>
        public static float GetSpeed(float strength, SwingParameters swing)
        {
            return Mathf.Lerp(swing.SoftSpeed, swing.HardSpeed, strength);
        }

        /// <summary>Punto del piso, en el campo rival, al que apunta el jugador.</summary>
        /// <param name="aim">Dirección elegida: X a lo ancho de la cancha e Y a lo largo. Su largo va de 0 a 1.</param>
        /// <param name="side">Mitad de la cancha desde la que pega.</param>
        /// <param name="swing">Valores del golpe.</param>
        public static Vector3 GetTarget(Vector2 aim, CourtSide side, SwingParameters swing)
        {
            float forward = side == CourtSide.Near ? 1f : -1f;

            // Positivo es alejarse de la propia mitad: un tiro más profundo.
            float depthAim = aim.y * forward;
            float extremeDepth = depthAim >= 0f ? swing.LongDepth : swing.ShortDepth;
            float depth = Mathf.Lerp(swing.CenterDepth, extremeDepth, Mathf.Abs(depthAim));

            return new Vector3(aim.x * swing.SideDistance, 0f, depth * forward);
        }
    }
}
