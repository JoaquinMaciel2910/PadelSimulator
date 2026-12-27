using UnityEngine;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Rectángulo plano contra el que puede rebotar la pelota, desde cualquiera de sus dos caras.
    /// </summary>
    public class CourtPanel
    {
        public Vector3 Center { get; }

        /// <summary>Dirección perpendicular al panel. En la cancha apunta hacia adentro.</summary>
        public Vector3 Normal { get; }

        /// <summary>Dirección en la que se mide el ancho.</summary>
        public Vector3 WidthAxis { get; }

        /// <summary>Dirección en la que se mide el alto.</summary>
        public Vector3 HeightAxis { get; }

        public float Width { get; }

        public float Height { get; }

        public SurfaceParameters Surface { get; }

        /// <param name="center">Centro del rectángulo, en metros.</param>
        /// <param name="normal">Dirección perpendicular al rectángulo.</param>
        /// <param name="heightAxis">Dirección en la que se mide el alto, perpendicular a la normal.</param>
        /// <param name="width">Ancho, en metros.</param>
        /// <param name="height">Alto, en metros.</param>
        /// <param name="surface">Propiedades de la superficie.</param>
        public CourtPanel(
            Vector3 center, Vector3 normal, Vector3 heightAxis, float width, float height, SurfaceParameters surface)
        {
            Center = center;
            Normal = normal.normalized;
            HeightAxis = heightAxis.normalized;
            WidthAxis = Vector3.Cross(HeightAxis, Normal);
            Width = width;
            Height = height;
            Surface = surface;
        }

        /// <summary>
        /// Busca si una pelota que va en línea recta de un punto a otro toca el panel.
        /// </summary>
        /// <param name="from">Centro de la pelota al empezar.</param>
        /// <param name="to">Centro de la pelota al terminar.</param>
        /// <param name="ballRadius">Radio de la pelota, en metros.</param>
        /// <param name="contact">Datos del choque, si lo hay.</param>
        public bool TryGetContact(Vector3 from, Vector3 to, float ballRadius, out PanelContact contact)
        {
            contact = default;

            // La normal del choque apunta hacia la cara de la que viene la pelota.
            float signedDistance = Vector3.Dot(from - Center, Normal);
            Vector3 facingNormal = signedDistance >= 0f ? Normal : -Normal;

            float startDistance = Mathf.Abs(signedDistance);
            float endDistance = Vector3.Dot(to - Center, facingNormal);

            bool isMovingAway = endDistance >= startDistance;
            bool staysClear = endDistance >= ballRadius;
            if (isMovingAway || staysClear)
                return false;

            // Fracción del recorrido en la que la distancia al panel es igual al radio.
            float fraction = Mathf.Clamp01((startDistance - ballRadius) / (startDistance - endDistance));
            if (!IsWithinEdges(Vector3.Lerp(from, to, fraction)))
                return false;

            contact = new PanelContact(this, fraction, facingNormal);
            return true;
        }

        /// <summary>
        /// Indica si un punto queda frente al panel, sin pasarse de sus bordes.
        /// Simplificación: el borde es un corte recto y se compara con el centro de la pelota.
        /// </summary>
        protected virtual bool IsWithinEdges(Vector3 point)
        {
            Vector3 offset = point - Center;

            return Mathf.Abs(Vector3.Dot(offset, WidthAxis)) <= Width / 2f
                && Mathf.Abs(Vector3.Dot(offset, HeightAxis)) <= Height / 2f;
        }

        /// <summary>
        /// Normal que se usa para el rebote en un punto. En una superficie lisa es la misma en todos lados.
        /// </summary>
        /// <param name="point">Centro de la pelota al chocar.</param>
        /// <param name="facingNormal">Normal del panel, hacia el lado de la pelota.</param>
        public virtual Vector3 GetBounceNormal(Vector3 point, Vector3 facingNormal)
        {
            return facingNormal;
        }

        /// <summary>Apoya el centro de la pelota a un radio de distancia, del lado que indica la normal.</summary>
        public Vector3 PlaceOnSurface(Vector3 position, Vector3 facingNormal, float ballRadius)
        {
            float distance = Vector3.Dot(position - Center, facingNormal);

            return position + (ballRadius - distance) * facingNormal;
        }
    }

    /// <summary>
    /// Choque de la pelota contra un panel durante un paso.
    /// </summary>
    public readonly struct PanelContact
    {
        public readonly CourtPanel Panel;

        /// <summary>En qué parte del recorrido ocurre: 0 es el inicio y 1, el final.</summary>
        public readonly float Fraction;

        /// <summary>Normal del panel, hacia el lado de la pelota.</summary>
        public readonly Vector3 Normal;

        public PanelContact(CourtPanel panel, float fraction, Vector3 normal)
        {
            Panel = panel;
            Fraction = fraction;
            Normal = normal;
        }
    }
}
