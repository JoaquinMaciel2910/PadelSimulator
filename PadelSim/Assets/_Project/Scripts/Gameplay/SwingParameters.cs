using System;
using UnityEngine;

namespace PadelSim.Gameplay
{
    /// <summary>
    /// Valores de la carga, el alcance, la fuerza y la puntería de un golpe. Se editan desde el Inspector.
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

        [Header("Fuerza")]
        [SerializeField, Range(1f, 50f), Tooltip("Velocidad sin carga, en m/s.")]
        private float _softSpeed = 11f;

        [SerializeField, Range(1f, 50f), Tooltip("Velocidad con carga completa, en m/s.")]
        private float _hardSpeed = 26f;

        [Header("Puntería: distancias en metros")]
        [SerializeField, Range(1f, 9.5f), Tooltip("De la red al destino con el stick hacia atrás.")]
        private float _shortDepth = 3f;

        [SerializeField, Range(1f, 9.5f), Tooltip("De la red al destino con el stick centrado.")]
        private float _centerDepth = 7f;

        [SerializeField, Range(1f, 9.5f), Tooltip("De la red al destino con el stick hacia adelante.")]
        private float _longDepth = 9f;

        [SerializeField, Range(0f, 4.8f), Tooltip("Del centro al destino con el stick a un costado.")]
        private float _sideDistance = 3.8f;

        public float FullChargeTime => _fullChargeTime;

        public float FullOverchargeTime => _fullOverchargeTime;

        public float ChargingSpeedFactor => _chargingSpeedFactor;

        public float Reach => _reach;

        public float MaxHitHeight => _maxHitHeight;

        public float SoftSpeed => _softSpeed;

        public float HardSpeed => _hardSpeed;

        public float ShortDepth => _shortDepth;

        public float CenterDepth => _centerDepth;

        public float LongDepth => _longDepth;

        public float SideDistance => _sideDistance;
    }
}
