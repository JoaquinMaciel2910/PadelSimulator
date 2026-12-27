using System;
using UnityEngine;

namespace PadelSim.Gameplay
{
    /// <summary>
    /// Valores de la carga, el alcance y la fuerza de un golpe. Se editan desde el Inspector.
    /// </summary>
    [Serializable]
    public class SwingParameters
    {
        [Header("Carga")]
        [SerializeField, Range(0.2f, 3f), Tooltip("Segundos para llegar a la fuerza máxima.")]
        private float _fullChargeTime = 1f;

        [SerializeField, Range(0.2f, 3f), Tooltip("Segundos de más hasta la sobrecarga total.")]
        private float _fullOverchargeTime = 1f;

        [SerializeField, Range(0f, 1f), Tooltip("Fracción de la velocidad que conserva al moverse cargando.")]
        private float _chargingSpeedFactor = 0.9f;

        [Header("Alcance")]
        [SerializeField, Range(0.3f, 2.5f), Tooltip("Distancia a la que llega, sobre el piso, en metros.")]
        private float _reach = 1.2f;

        [SerializeField, Range(1f, 4f), Tooltip("Altura máxima a la que le puede pegar, en metros.")]
        private float _maxHitHeight = 2.8f;

        [Header("Tiro sin carga")]
        [SerializeField, Range(1f, 50f), Tooltip("Velocidad, en m/s.")]
        private float _softSpeed = 11f;

        [SerializeField, Range(0f, 60f), Tooltip("Inclinación hacia arriba, en grados.")]
        private float _softAngle = 32f;

        [Header("Tiro con carga completa")]
        [SerializeField, Range(1f, 50f), Tooltip("Velocidad, en m/s.")]
        private float _hardSpeed = 26f;

        [SerializeField, Range(0f, 60f), Tooltip("Inclinación hacia arriba, en grados.")]
        private float _hardAngle = 4f;

        public float FullChargeTime => _fullChargeTime;

        public float FullOverchargeTime => _fullOverchargeTime;

        public float ChargingSpeedFactor => _chargingSpeedFactor;

        public float Reach => _reach;

        public float MaxHitHeight => _maxHitHeight;

        public float SoftSpeed => _softSpeed;

        public float SoftAngle => _softAngle;

        public float HardSpeed => _hardSpeed;

        public float HardAngle => _hardAngle;
    }
}
