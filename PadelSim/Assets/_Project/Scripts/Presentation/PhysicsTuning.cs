using System.Collections.Generic;
using PadelSim.Simulation;
using UnityEngine;

namespace PadelSim.Presentation
{
    /// <summary>
    /// Valores físicos para probar en el laboratorio. Se pueden cambiar durante Play y se aplican al próximo tiro.
    /// Cuando un valor convence, se pasa a SurfaceParameters o BallParameters, que son los que usa el juego.
    /// </summary>
    [CreateAssetMenu(menuName = "Padel/Physics Tuning", fileName = "Physics Tuning")]
    public class PhysicsTuning : ScriptableObject
    {
        private const float MaxFriction = 1.5f;

        [Header("Piso")]
        [SerializeField, Range(0f, 1f)] private float _groundRestitution = SurfaceParameters.Ground.Restitution;
        [SerializeField, Range(0f, MaxFriction)] private float _groundFriction = SurfaceParameters.Ground.Friction;

        [Header("Cristal")]
        [SerializeField, Range(0f, 1f)] private float _glassRestitution = SurfaceParameters.Glass.Restitution;
        [SerializeField, Range(0f, MaxFriction)] private float _glassFriction = SurfaceParameters.Glass.Friction;

        [Header("Red")]
        [SerializeField, Range(0f, 1f)] private float _netRestitution = SurfaceParameters.Net.Restitution;
        [SerializeField, Range(0f, MaxFriction)] private float _netFriction = SurfaceParameters.Net.Friction;

        [Header("Reja")]
        [SerializeField, Range(0f, 1f)] private float _fenceRestitution = SurfaceParameters.Fence.Restitution;
        [SerializeField, Range(0f, MaxFriction)] private float _fenceFriction = SurfaceParameters.Fence.Friction;

        [Header("Pelota")]
        [SerializeField, Range(0f, 1f), Tooltip("Coeficiente de arrastre (Cd): cuánto la frena el aire.")]
        private float _dragCoefficient = BallParameters.Standard.DragCoefficient;

        public BallParameters CreateBall()
        {
            BallParameters standard = BallParameters.Standard;

            return new BallParameters(standard.Mass, standard.Radius, _dragCoefficient);
        }

        public IReadOnlyList<CourtPanel> CreatePanels()
        {
            var surfaces = new CourtSurfaces(
                new SurfaceParameters(_groundRestitution, _groundFriction),
                new SurfaceParameters(_glassRestitution, _glassFriction),
                new SurfaceParameters(_netRestitution, _netFriction),
                new SurfaceParameters(_fenceRestitution, _fenceFriction));

            return CourtLayout.CreatePanels(surfaces);
        }
    }
}
