using UnityEngine;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Reja de la cancha. Desvía la pelota según el punto en el que pega, como si tocara distintas partes
    /// del alambre. No usa azar: el mismo golpe da siempre el mismo rebote.
    /// </summary>
    public sealed class CourtFence : CourtPanel
    {
        // Cada cuánto se repite el dibujo de la reja: el reglamento pide agujeros de 5 a 7,08 cm de diagonal.
        private const float CellSize = 0.06f;

        // Cuánto se inclina la normal, como máximo, en cada eje: 0,2 son unos 11 grados. Falta calibrarlo.
        private const float MaxTilt = 0.2f;

        public CourtFence(Vector3 center, Vector3 normal, float width, float height, SurfaceParameters surface)
            : base(center, normal, Vector3.up, width, height, surface)
        {
        }

        public override Vector3 GetBounceNormal(Vector3 point, Vector3 facingNormal)
        {
            Vector3 offset = point - Center;
            float widthTilt = MaxTilt * WireSlope(Vector3.Dot(offset, WidthAxis));
            float heightTilt = MaxTilt * WireSlope(Vector3.Dot(offset, HeightAxis));

            return (facingNormal + widthTilt * WidthAxis + heightTilt * HeightAxis).normalized;
        }

        // Onda que va de -1 a 1 y se repite en cada celda.
        private static float WireSlope(float distance)
        {
            return Mathf.Sin(2f * Mathf.PI * distance / CellSize);
        }
    }
}
