using System.Collections.Generic;
using UnityEngine;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Superficies de la cancha, armadas a partir de CourtDimensions.
    /// </summary>
    public static class CourtLayout
    {
        // El piso sigue más allá de la cancha para que las pelotas que salen también piquen.
        private const float FloorMargin = 10f;

        /// <summary>Cancha con las superficies estándar.</summary>
        public static readonly IReadOnlyList<CourtPanel> Panels = CreatePanels(CourtSurfaces.Standard);

        /// <summary>Arma la cancha con las superficies indicadas.</summary>
        public static IReadOnlyList<CourtPanel> CreatePanels(CourtSurfaces surfaces)
        {
            var panels = new List<CourtPanel> { CreateFloor(surfaces.Ground), new CourtNet(surfaces.Net) };

            // Cada mitad de la cancha es el espejo de la otra, a lo largo y a lo ancho.
            foreach (float zSide in new[] { -1f, 1f })
            {
                panels.Add(CreateBackGlass(zSide, surfaces.Glass));
                panels.Add(CreateBackFence(zSide, surfaces.Fence));

                foreach (float xSide in new[] { -1f, 1f })
                {
                    panels.Add(CreateSideGlass(xSide, zSide, surfaces.Glass));
                    panels.Add(CreateSideEndFence(xSide, zSide, surfaces.Fence));
                }
            }

            panels.Add(CreateSideCenterFence(-1f, surfaces.Fence));
            panels.Add(CreateSideCenterFence(1f, surfaces.Fence));

            return panels;
        }

        private static CourtPanel CreateFloor(SurfaceParameters surface)
        {
            return new CourtPanel(
                Vector3.zero, Vector3.up, Vector3.forward,
                CourtDimensions.Width + 2f * FloorMargin, CourtDimensions.Length + 2f * FloorMargin,
                surface);
        }

        private static CourtPanel CreateBackGlass(float zSide, SurfaceParameters surface)
        {
            var center = new Vector3(0f, CourtDimensions.BackGlassHeight / 2f, zSide * CourtDimensions.HalfLength);

            return new CourtPanel(
                center, Vector3.back * zSide, Vector3.up,
                CourtDimensions.Width, CourtDimensions.BackGlassHeight, surface);
        }

        // Reja sobre el cristal del fondo.
        private static CourtPanel CreateBackFence(float zSide, SurfaceParameters surface)
        {
            const float height = CourtDimensions.BackTotalHeight - CourtDimensions.BackGlassHeight;
            var center = new Vector3(
                0f, CourtDimensions.BackGlassHeight + height / 2f, zSide * CourtDimensions.HalfLength);

            return new CourtFence(center, Vector3.back * zSide, CourtDimensions.Width, height, surface);
        }

        // Reja sobre el cristal lateral, solo en la punta pegada al fondo.
        private static CourtPanel CreateSideEndFence(float xSide, float zSide, SurfaceParameters surface)
        {
            const float height = CourtDimensions.SideEndHeight - CourtDimensions.SideGlassHeight;
            float distanceFromNet = CourtDimensions.HalfLength - CourtDimensions.SideEndLength / 2f;
            var center = new Vector3(
                xSide * CourtDimensions.HalfWidth,
                CourtDimensions.SideGlassHeight + height / 2f,
                zSide * distanceFromNet);

            return new CourtFence(center, Vector3.left * xSide, CourtDimensions.SideEndLength, height, surface);
        }

        // Reja del centro del lateral, entre los dos cristales. Por ahora no tiene accesos.
        private static CourtPanel CreateSideCenterFence(float xSide, SurfaceParameters surface)
        {
            const float length = CourtDimensions.Length - 2f * CourtDimensions.SideGlassLength;
            var center = new Vector3(xSide * CourtDimensions.HalfWidth, CourtDimensions.SideCenterHeight / 2f, 0f);

            return new CourtFence(center, Vector3.left * xSide, length, CourtDimensions.SideCenterHeight, surface);
        }

        private static CourtPanel CreateSideGlass(float xSide, float zSide, SurfaceParameters surface)
        {
            float distanceFromNet = CourtDimensions.HalfLength - CourtDimensions.SideGlassLength / 2f;
            var center = new Vector3(
                xSide * CourtDimensions.HalfWidth, CourtDimensions.SideGlassHeight / 2f, zSide * distanceFromNet);

            return new CourtPanel(
                center, Vector3.left * xSide, Vector3.up,
                CourtDimensions.SideGlassLength, CourtDimensions.SideGlassHeight, surface);
        }
    }
}
