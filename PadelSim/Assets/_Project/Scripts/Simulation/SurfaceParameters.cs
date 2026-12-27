using System;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Propiedades de una superficie contra la que rebota la pelota.
    /// </summary>
    public sealed class SurfaceParameters
    {
        /// <summary>
        /// Piso de la cancha. La restitución está ajustada para que, con la resistencia del aire incluida,
        /// una caída de 2,54 m suba cerca de 1,40 m, el punto medio de la norma FIP.
        /// La fricción está validada a ojo en el laboratorio, no medida.
        /// </summary>
        public static readonly SurfaceParameters Ground = new SurfaceParameters(restitution: 0.77f, friction: 0.6f);

        /// <summary>
        /// Cristal. Usa la restitución de la prueba FIP, que se hace sobre una superficie dura.
        /// La fricción, menor que la del piso, está validada a ojo en el laboratorio, no medida.
        /// </summary>
        public static readonly SurfaceParameters Glass = new SurfaceParameters(restitution: 0.77f, friction: 0.3f);

        /// <summary>
        /// Red. Es blanda y absorbe casi todo el golpe. Valores validados a ojo, no medidos.
        /// </summary>
        public static readonly SurfaceParameters Net = new SurfaceParameters(restitution: 0.1f, friction: 0.3f);

        /// <summary>
        /// Reja. Devuelve la pelota más apagada que el cristal. Valores validados a ojo, no medidos.
        /// </summary>
        public static readonly SurfaceParameters Fence = new SurfaceParameters(restitution: 0.5f, friction: 0.4f);

        /// <summary>Fracción de la velocidad normal que conserva la pelota, entre 0 y 1.</summary>
        public float Restitution { get; }

        /// <summary>Coeficiente de fricción (μ), sin unidad. Con 0 la pelota desliza sin frenarse.</summary>
        public float Friction { get; }

        public SurfaceParameters(float restitution, float friction)
        {
            if (restitution < 0f || restitution > 1f)
                throw new ArgumentOutOfRangeException(nameof(restitution), "Debe estar entre 0 y 1.");

            if (friction < 0f)
                throw new ArgumentOutOfRangeException(nameof(friction), "No puede ser negativa.");

            Restitution = restitution;
            Friction = friction;
        }
    }
}
