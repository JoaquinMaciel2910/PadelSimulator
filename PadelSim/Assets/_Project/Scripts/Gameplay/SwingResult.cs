namespace PadelSim.Gameplay
{
    /// <summary>
    /// Qué pasó al soltar el golpe.
    /// </summary>
    public enum SwingResult
    {
        /// <summary>Todavía no hubo ningún golpe.</summary>
        None,

        /// <summary>La pelota estaba al alcance.</summary>
        Hit,

        /// <summary>La pelota todavía no había llegado: le pegó al aire.</summary>
        TooEarly,

        /// <summary>La pelota ya se había ido.</summary>
        TooLate
    }
}
