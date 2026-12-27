using NUnit.Framework;
using UnityEngine;

namespace PadelSim.Simulation.Tests
{
    public class CourtFenceTests
    {
        private const float DeltaTime = 1f / 200f;
        private const float PanelZ = 10f;

        private static readonly Vector3 PanelCenter = new Vector3(0f, 1.5f, PanelZ);

        private static readonly CourtPanel Fence = new CourtFence(
            PanelCenter, Vector3.back, width: 10f, height: 3f, SurfaceParameters.Fence);

        private static readonly CourtPanel Glass = new CourtPanel(
            PanelCenter, Vector3.back, Vector3.up, width: 10f, height: 3f, SurfaceParameters.Glass);

        [Test]
        public void Fence_ReturnsBallSlowerThanGlass()
        {
            float fenceSpeed = Hit(Fence, x: 0f, speed: 20f).Velocity.magnitude;
            float glassSpeed = Hit(Glass, x: 0f, speed: 20f).Velocity.magnitude;
            TestContext.WriteLine($"A 20 m/s: la reja la devuelve a {fenceSpeed:F1} m/s y el cristal a {glassSpeed:F1} m/s");

            Assert.That(fenceSpeed, Is.LessThan(glassSpeed));
        }

        [Test]
        public void Fence_WithSameHit_AlwaysBouncesTheSame()
        {
            Vector3 first = Hit(Fence, x: 0.37f, speed: 20f).Velocity;
            Vector3 second = Hit(Fence, x: 0.37f, speed: 20f).Velocity;

            Assert.That(second, Is.EqualTo(first));
        }

        // Los dos golpes están a 3 cm: media celda de la reja.
        [Test]
        public void Fence_WithNearbyHits_BouncesInDifferentDirections()
        {
            Vector3 left = Hit(Fence, x: -0.015f, speed: 20f).Velocity;
            Vector3 right = Hit(Fence, x: 0.015f, speed: 20f).Velocity;
            float angle = Vector3.Angle(left, right);
            TestContext.WriteLine($"Dos golpes a 3 cm salen con {angle:F0} grados de diferencia");

            Assert.That(angle, Is.GreaterThan(10f));
        }

        [TestCase(20f, 0f)]
        [TestCase(56f, 0f)]
        [TestCase(5f, 50f)]
        public void Fence_NeverLetsBallThrough(float speedTowardFence, float speedAlongFence)
        {
            for (int i = 0; i < 100; i++)
            {
                var velocity = new Vector3(speedAlongFence, 0f, speedTowardFence);
                var state = new BallState(new Vector3(-4f + i * 0.007f, 1.5f, 9.5f), velocity, Vector3.zero);

                state = Simulate(state, Fence, stepCount: 25);

                Assert.That(state.Position.z, Is.LessThan(PanelZ));
            }
        }

        private static BallState Hit(CourtPanel panel, float x, float speed)
        {
            var state = new BallState(new Vector3(x, 1.5f, 9.5f), Vector3.forward * speed, Vector3.zero);

            return Simulate(state, panel, stepCount: 10);
        }

        private static BallState Simulate(BallState state, CourtPanel panel, int stepCount)
        {
            var panels = new[] { panel };
            for (int i = 0; i < stepCount; i++)
                state = CourtSimulator.Step(state, BallParameters.Standard, panels, DeltaTime);

            return state;
        }
    }
}
