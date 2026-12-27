using System;
using UnityEngine;

namespace PadelSim.Gameplay
{
    /// <summary>
    /// Cuándo un golpe empieza a salir mal y cuánto lo empeora cada falla. Se edita desde el Inspector.
    /// </summary>
    [Serializable]
    public class AccuracyParameters
    {
        [Header("Cuándo hay error")]
        [SerializeField, Range(0f, 1f), Tooltip("Más cerca que esto, la pelota queda encima. En metros.")]
        private float _minComfortableDistance = 0.35f;

        [SerializeField, Range(0f, 2f), Tooltip("Más lejos que esto, le pega estirado. En metros.")]
        private float _maxComfortableDistance = 0.9f;

        [SerializeField, Range(0.1f, 2f), Tooltip("Cuánto detrás del cuerpo tiene que estar la pelota para el peor error. En metros.")]
        private float _worstLateDistance = 0.8f;

        [SerializeField, Range(0f, 0.95f), Tooltip("Fracción de la velocidad máxima hasta la que moverse no molesta.")]
        private float _steadySpeedRatio = 0.5f;

        [Header("Efecto del peor error")]
        [SerializeField, Range(0f, 20f), Tooltip("Sobrecarga: grados que se levanta el tiro.")]
        private float _overchargeLift = 7f;

        [SerializeField, Range(0f, 0.9f), Tooltip("Mala distancia: fracción de la fuerza que pierde.")]
        private float _distanceWeakness = 0.35f;

        [SerializeField, Range(0f, 45f), Tooltip("Tarde: grados que se desvía hacia el costado.")]
        private float _lateDeviation = 15f;

        [Header("Azar, en grados")]
        [SerializeField, Range(0f, 5f), Tooltip("Dispersión de un golpe perfecto.")]
        private float _baseSpread = 0.25f;

        [SerializeField, Range(0f, 15f), Tooltip("Dispersión que se suma al pegarle corriendo a fondo.")]
        private float _runningSpread = 3f;

        public float MinComfortableDistance => _minComfortableDistance;

        public float MaxComfortableDistance => _maxComfortableDistance;

        public float WorstLateDistance => _worstLateDistance;

        public float SteadySpeedRatio => _steadySpeedRatio;

        public float OverchargeLift => _overchargeLift;

        public float DistanceWeakness => _distanceWeakness;

        public float LateDeviation => _lateDeviation;

        public float BaseSpread => _baseSpread;

        public float RunningSpread => _runningSpread;
    }
}
