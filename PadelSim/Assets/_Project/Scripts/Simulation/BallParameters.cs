using System;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Propiedades físicas de la pelota. No cambian durante el vuelo.
    /// </summary>
    public sealed class BallParameters
    {
        /// <summary>
        /// Pelota de referencia: masa y radio en el punto medio de la norma FIP.
        /// El Cd es el de una pelota de tenis nueva; falta calibrarlo para pádel.
        /// </summary>
        public static readonly BallParameters Standard =
            new BallParameters(mass: 0.0577f, radius: 0.0328f, dragCoefficient: 0.55f);

        /// <summary>Masa, en kilogramos.</summary>
        public float Mass { get; }

        /// <summary>Radio, en metros.</summary>
        public float Radius { get; }

        /// <summary>Coeficiente de arrastre (Cd), sin unidad. Con 0 no hay resistencia del aire.</summary>
        public float DragCoefficient { get; }

        /// <summary>Área que la pelota enfrenta al aire, en m².</summary>
        public float CrossSectionArea => MathF.PI * Radius * Radius;

        public BallParameters(float mass, float radius, float dragCoefficient)
        {
            if (mass <= 0f)
                throw new ArgumentOutOfRangeException(nameof(mass), "Debe ser mayor que cero.");

            if (radius <= 0f)
                throw new ArgumentOutOfRangeException(nameof(radius), "Debe ser mayor que cero.");

            if (dragCoefficient < 0f)
                throw new ArgumentOutOfRangeException(nameof(dragCoefficient), "No puede ser negativo.");

            Mass = mass;
            Radius = radius;
            DragCoefficient = dragCoefficient;
        }
    }
}
