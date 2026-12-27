namespace PadelSim.Simulation
{
    /// <summary>
    /// Conjunto de superficies con el que se arma una cancha.
    /// </summary>
    public sealed class CourtSurfaces
    {
        public static readonly CourtSurfaces Standard = new CourtSurfaces(
            SurfaceParameters.Ground, SurfaceParameters.Glass, SurfaceParameters.Net, SurfaceParameters.Fence);

        public SurfaceParameters Ground { get; }

        public SurfaceParameters Glass { get; }

        public SurfaceParameters Net { get; }

        public SurfaceParameters Fence { get; }

        public CourtSurfaces(
            SurfaceParameters ground, SurfaceParameters glass, SurfaceParameters net, SurfaceParameters fence)
        {
            Ground = ground;
            Glass = glass;
            Net = net;
            Fence = fence;
        }
    }
}
