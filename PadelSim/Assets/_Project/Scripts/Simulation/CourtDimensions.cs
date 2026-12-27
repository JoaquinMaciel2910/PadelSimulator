using System;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Medidas de la cancha en metros, según las Reglas de Pádel FIP vigentes desde el 01/01/2026.
    /// El origen está en el piso, en el centro de la red: X va a lo ancho, Y hacia arriba y Z a lo largo.
    /// </summary>
    public static class CourtDimensions
    {
        // Medidas interiores.
        public const float Width = 10f;
        public const float Length = 20f;
        public const float HalfWidth = Width / 2f;
        public const float HalfLength = Length / 2f;

        // Líneas.
        public const float ServiceLineDistanceFromNet = 6.95f;
        public const float CenterLineOvershoot = 0.2f;
        public const float LineWidth = 0.05f;

        // Red.
        public const float NetCenterHeight = 0.88f;
        public const float NetEndHeight = 0.92f;

        // Fondo: cristal abajo y reja arriba.
        public const float BackGlassHeight = 3f;
        public const float BackTotalHeight = 4f;

        // Laterales, variante 2 del reglamento: cristal sin escalón en las puntas y reja en el resto.
        public const float SideGlassLength = 4f;
        public const float SideGlassHeight = 3f;
        public const float SideCenterHeight = 3f;
        public const float SideEndHeight = 4f;
        public const float SideEndLength = 2f;

        /// <summary>
        /// Altura de la red a una distancia lateral del centro. El reglamento solo fija el centro y los extremos;
        /// entre ellos se asume una recta.
        /// </summary>
        public static float NetHeightAt(float x)
        {
            float distanceRatio = MathF.Min(MathF.Abs(x) / HalfWidth, 1f);

            return NetCenterHeight + (NetEndHeight - NetCenterHeight) * distanceRatio;
        }

        /// <summary>
        /// Altura total del lateral, con cristal y reja, a una distancia de la red.
        /// </summary>
        public static float SideHeightAt(float z)
        {
            bool isAtEnd = MathF.Abs(z) >= HalfLength - SideEndLength;

            return isAtEnd ? SideEndHeight : SideCenterHeight;
        }
    }
}
