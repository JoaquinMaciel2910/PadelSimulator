using System;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Propiedades físicas de la pelota. No cambian durante el vuelo.
    /// </summary>
    public sealed class BallParameters
    {
        // Depende de cómo se reparte la masa: 0,4 en una esfera maciza y 0,67 en una cáscara fina.
        // 0,55 es el valor habitual para una pelota de tenis.
        private const float InertiaFactor = 0.55f;

        /// <summary>
        /// Pelota de referencia: masa y radio en el punto medio de la norma FIP.
        /// El Cd es el de una pelota de tenis nueva, validado a ojo para pádel en el laboratorio.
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

        /// <summary>Momento de inercia, en kg·m²: cuánto cuesta cambiar el giro.</summary>
        public float MomentOfInertia => InertiaFactor * Mass * Radius * Radius;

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
