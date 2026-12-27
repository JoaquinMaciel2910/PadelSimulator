using UnityEngine;

namespace PadelSim.Gameplay
{
    /// <summary>
    /// Carga de un golpe en un instante. Es inmutable: cada paso produce una carga nueva.
    /// </summary>
    public readonly struct SwingCharge
    {
        /// <summary>Si el jugador está cargando.</summary>
        public readonly bool IsActive;

        /// <summary>Cuánto tiempo lleva cargando, en segundos.</summary>
        public readonly float Time;

        private SwingCharge(bool isActive, float time)
        {
            IsActive = isActive;
            Time = time;
        }

        /// <summary>Avanza la carga un paso.</summary>
        /// <param name="isCharging">Si el jugador mantiene apretado el golpe.</param>
        /// <param name="deltaTime">Duración del paso, en segundos.</param>
        /// <param name="wasReleased">Si acaba de soltar. La carga con la que pega es la de antes de este paso.</param>
        public SwingCharge Step(bool isCharging, float deltaTime, out bool wasReleased)
        {
            wasReleased = IsActive && !isCharging;

            return isCharging ? new SwingCharge(true, Time + deltaTime) : default;
        }

        /// <summary>Fuerza del golpe, de 0 a 1.</summary>
        public float GetStrength(SwingParameters swing)
        {
            return Mathf.Clamp01(Time / swing.FullChargeTime);
        }

        /// <summary>Cuánto se pasó de la carga completa, de 0 a 1. En el paso 5d se convertirá en imprecisión.</summary>
        public float GetOvercharge(SwingParameters swing)
        {
            return Mathf.Clamp01((Time - swing.FullChargeTime) / swing.FullOverchargeTime);
        }
    }
}
