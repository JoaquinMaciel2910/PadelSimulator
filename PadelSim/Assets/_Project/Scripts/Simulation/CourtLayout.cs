using System.Collections.Generic;
using UnityEngine;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Superficies de la cancha, armadas a partir de CourtDimensions. Todavía faltan las rejas.
    /// </summary>
    public static class CourtLayout
    {
        // El piso sigue más allá de la cancha para que las pelotas que salen también piquen.
        private const float FloorMargin = 10f;

        public static readonly IReadOnlyList<CourtPanel> Panels = CreatePanels();

        private static List<CourtPanel> CreatePanels()
        {
            var panels = new List<CourtPanel> { CreateFloor(), new CourtNet() };

            // Cada mitad de la cancha es el espejo de la otra.
            foreach (float zSide in new[] { -1f, 1f })
            {
                panels.Add(CreateBackGlass(zSide));
                panels.Add(CreateSideGlass(-1f, zSide));
                panels.Add(CreateSideGlass(1f, zSide));
            }

            return panels;
        }

        private static CourtPanel CreateFloor()
        {
            return new CourtPanel(
                Vector3.zero, Vector3.up, Vector3.forward,
                CourtDimensions.Width + 2f * FloorMargin, CourtDimensions.Length + 2f * FloorMargin,
                SurfaceParameters.Ground);
        }

        private static CourtPanel CreateBackGlass(float zSide)
        {
            var center = new Vector3(0f, CourtDimensions.BackGlassHeight / 2f, zSide * CourtDimensions.HalfLength);

            return new CourtPanel(
                center, Vector3.back * zSide, Vector3.up,
                CourtDimensions.Width, CourtDimensions.BackGlassHeight, SurfaceParameters.Glass);
        }

        private static CourtPanel CreateSideGlass(float xSide, float zSide)
        {
            float distanceFromNet = CourtDimensions.HalfLength - CourtDimensions.SideGlassLength / 2f;
            var center = new Vector3(
                xSide * CourtDimensions.HalfWidth, CourtDimensions.SideGlassHeight / 2f, zSide * distanceFromNet);

            return new CourtPanel(
                center, Vector3.left * xSide, Vector3.up,
                CourtDimensions.SideGlassLength, CourtDimensions.SideGlassHeight, SurfaceParameters.Glass);
        }
    }
}
