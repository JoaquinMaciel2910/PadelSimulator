namespace PadelSim.Gameplay
{
    /// <summary>
    /// Qué tan mal salió cada parte de un golpe. Cada valor va de 0, perfecto, a 1, lo peor posible.
    /// </summary>
    public readonly struct ContactErrors
    {
        /// <summary>Cargó de más.</summary>
        public readonly float Overcharge;

        /// <summary>Le pegó estirado, con la pelota lejos del cuerpo.</summary>
        public readonly float Stretch;

        /// <summary>Le pegó con la pelota demasiado encima.</summary>
        public readonly float Jam;

        /// <summary>Le pegó tarde, con la pelota detrás del cuerpo.</summary>
        public readonly float Late;

        /// <summary>Le pegó corriendo.</summary>
        public readonly float Running;

        /// <summary>De qué lado del cuerpo estaba la pelota: 1 hacia X positivo, -1 hacia X negativo.</summary>
        public readonly float BallSide;

        public ContactErrors(float overcharge, float stretch, float jam, float late, float running, float ballSide)
        {
            Overcharge = overcharge;
            Stretch = stretch;
            Jam = jam;
            Late = late;
            Running = running;
            BallSide = ballSide;
        }
    }
}
