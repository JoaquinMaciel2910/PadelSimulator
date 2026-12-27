using UnityEngine;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Red de la cancha. Es un panel cuyo borde superior sube del centro hacia los extremos.
    /// Todavía no simula el roce de la pelota con la banda.
    /// </summary>
    public sealed class CourtNet : CourtPanel
    {
        public CourtNet(SurfaceParameters surface)
            : base(
                new Vector3(0f, CourtDimensions.NetEndHeight / 2f, 0f), Vector3.forward, Vector3.up,
                CourtDimensions.Width, CourtDimensions.NetEndHeight, surface)
        {
        }

        protected override bool IsWithinEdges(Vector3 point)
        {
            return base.IsWithinEdges(point) && point.y <= CourtDimensions.NetHeightAt(point.x);
        }
    }
}
