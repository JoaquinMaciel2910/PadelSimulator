using NUnit.Framework;
using UnityEngine;

namespace PadelSim.Simulation.Tests
{
    public class CourtLayoutTests
    {
        // Tiro recto desde (x, y, z) hacia el fondo o el lateral más cercano.
        // Cristales de las dos puntas.
        [TestCase(0f, 1.5f, 8f, 0f, 1f, true)]
        [TestCase(0f, 1.5f, -8f, 0f, -1f, true)]
        [TestCase(3f, 1.5f, 8f, 1f, 0f, true)]
        [TestCase(-3f, 1.5f, 8f, -1f, 0f, true)]
        [TestCase(3f, 1.5f, -8f, 1f, 0f, true)]
        [TestCase(-3f, 1.5f, -8f, -1f, 0f, true)]
        // Rejas: centro del lateral, sobre el fondo y sobre las puntas del lateral.
        [TestCase(3f, 1.5f, 0f, 1f, 0f, true)]
        [TestCase(-3f, 1.5f, 0f, -1f, 0f, true)]
        [TestCase(0f, 3.5f, 8f, 0f, 1f, true)]
        [TestCase(3f, 3.5f, 9f, 1f, 0f, true)]
        // Por arriba de todo: a 3,5 m en el centro del lateral y a 4,5 m en el fondo.
        [TestCase(3f, 3.5f, 0f, 1f, 0f, false)]
        [TestCase(0f, 4.5f, 8f, 0f, 1f, false)]
        public void Panels_EncloseTheCourtUpToTheirHeight(
            float x, float y, float z, float directionX, float directionZ, bool shouldBounce)
        {
            const float deltaTime = 1f / 200f;
            const int stepCount = 40;
            var direction = new Vector3(directionX, 0f, directionZ);
            var state = new BallState(new Vector3(x, y, z), direction * 20f, Vector3.zero);

            for (int i = 0; i < stepCount; i++)
                state = CourtSimulator.Step(state, BallParameters.Standard, CourtLayout.Panels, deltaTime);

            bool hasBounced = Vector3.Dot(state.Velocity, direction) < 0f;
            Assert.That(hasBounced, Is.EqualTo(shouldBounce));
        }

        [Test]
        public void CreatePanels_WithLivelierGround_BouncesHigher()
        {
            Assert.That(ReboundSpeed(groundRestitution: 0.8f), Is.GreaterThan(ReboundSpeed(groundRestitution: 0.5f)));
        }

        private static float ReboundSpeed(float groundRestitution)
        {
            var ground = new SurfaceParameters(groundRestitution, friction: 0.6f);
            var surfaces = new CourtSurfaces(
                ground, SurfaceParameters.Glass, SurfaceParameters.Net, SurfaceParameters.Fence);
            var state = new BallState(new Vector3(0f, 0.05f, 5f), Vector3.down * 8f, Vector3.zero);

            state = CourtSimulator.Step(
                state, BallParameters.Standard, CourtLayout.CreatePanels(surfaces), deltaTime: 1f / 200f);

            return state.Velocity.y;
        }
    }
}
