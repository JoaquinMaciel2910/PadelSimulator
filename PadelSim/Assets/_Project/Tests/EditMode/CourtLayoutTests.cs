using NUnit.Framework;
using UnityEngine;

namespace PadelSim.Simulation.Tests
{
    public class CourtLayoutTests
    {
        // Tiro recto a 1,5 m de altura desde (x, z). Las dos últimas salen por el centro, donde todavía no hay reja.
        [TestCase(0f, 8f, 0f, 1f, true)]
        [TestCase(0f, -8f, 0f, -1f, true)]
        [TestCase(3f, 8f, 1f, 0f, true)]
        [TestCase(-3f, 8f, -1f, 0f, true)]
        [TestCase(3f, -8f, 1f, 0f, true)]
        [TestCase(-3f, -8f, -1f, 0f, true)]
        [TestCase(3f, 0f, 1f, 0f, false)]
        [TestCase(-3f, 0f, -1f, 0f, false)]
        public void Panels_HaveGlassOnlyAtBothEnds(float x, float z, float directionX, float directionZ, bool shouldBounce)
        {
            const float deltaTime = 1f / 200f;
            const int stepCount = 40;
            var direction = new Vector3(directionX, 0f, directionZ);
            var state = new BallState(new Vector3(x, 1.5f, z), direction * 20f, Vector3.zero);

            for (int i = 0; i < stepCount; i++)
                state = CourtSimulator.Step(state, BallParameters.Standard, CourtLayout.Panels, deltaTime);

            bool hasBounced = Vector3.Dot(state.Velocity, direction) < 0f;
            Assert.That(hasBounced, Is.EqualTo(shouldBounce));
        }
    }
}
