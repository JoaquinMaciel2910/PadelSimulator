using System;
using UnityEngine;

namespace PadelSim.Gameplay
{
    /// <summary>
    /// Capacidades físicas de un jugador. Se editan desde el Inspector.
    /// </summary>
    [Serializable]
    public class PlayerParameters
    {
        [SerializeField, Range(1f, 10f), Tooltip("Velocidad máxima, en m/s.")]
        private float _maxSpeed = 5f;

        [SerializeField, Range(1f, 60f), Tooltip("Cuánto acelera, en m/s².")]
        private float _acceleration = 14f;

        [SerializeField, Range(1f, 60f), Tooltip("Cuánto frena al soltar el stick, en m/s².")]
        private float _deceleration = 20f;

        [SerializeField, Range(0.1f, 1f), Tooltip("Espacio que ocupa alrededor de su centro, en metros.")]
        private float _radius = 0.35f;

        public float MaxSpeed => _maxSpeed;

        public float Acceleration => _acceleration;

        public float Deceleration => _deceleration;

        public float Radius => _radius;
    }
}
