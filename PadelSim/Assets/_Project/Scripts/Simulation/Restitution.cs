using System;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Coeficiente de restitución: fracción de la velocidad normal que la pelota conserva al rebotar.
    /// </summary>
    public static class Restitution
    {
        /// <summary>
        /// Calcula la restitución de una caída vertical, sin contar la resistencia del aire.
        /// </summary>
        /// <param name="dropHeight">Altura desde la que cae, en metros.</param>
        /// <param name="reboundHeight">Altura que alcanza después del rebote, en metros.</param>
        public static float FromDropTest(float dropHeight, float reboundHeight)
        {
            if (dropHeight <= 0f)
                throw new ArgumentOutOfRangeException(nameof(dropHeight), "Debe ser mayor que cero.");

            if (reboundHeight < 0f)
                throw new ArgumentOutOfRangeException(nameof(reboundHeight), "No puede ser negativa.");

            return MathF.Sqrt( reboundHeight/dropHeight)  ;
        }
    }
}
