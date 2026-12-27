using NUnit.Framework;
using UnityEngine;

namespace PadelSim.Simulation.Tests
{
    public class CourtSimulatorTests
    {
        private const float DeltaTime = 1f / 200f;
        private const float Tolerance = 0.0001f;

        private static readonly BallParameters Ball = BallParameters.Standard;

        private static readonly CourtPanel Floor = new CourtPanel(
            Vector3.zero, Vector3.up, Vector3.forward, width: 10f, height: 20f, SurfaceParameters.Ground);

        // Fondo en Z = 10, de 4 m de alto.
        private static readonly CourtPanel BackWall = new CourtPanel(
            new Vector3(0f, 2f, 10f), Vector3.back, Vector3.up, width: 10f, height: 4f, SurfaceParameters.Glass);

        // Lateral en X = 5, que ocupa de Z = 6 a Z = 10.
        private static readonly CourtPanel SideGlass = new CourtPanel(
            new Vector3(5f, 1.5f, 8f), Vector3.left, Vector3.up, width: 4f, height: 3f, SurfaceParameters.Glass);

        [TestCase(36f)]
        [TestCase(200f)]
        [TestCase(400f)]
        public void Step_AgainstGlass_NeverPassesThrough(float speedInKmPerHour)
        {
            const int startCount = 50;
            float speed = speedInKmPerHour / 3.6f;

            // Arranca desde distancias distintas para que el choque caiga en momentos distintos del paso.
            for (int i = 0; i < startCount; i++)
            {
                float startZ = 9f - i * 0.01f;
                var state = new BallState(new Vector3(0f, 2f, startZ), Vector3.forward * speed, Vector3.zero);

                for (int step = 0; step < 60; step++)
                {
                    state = CourtSimulator.Step(state, Ball, new[] { BackWall }, DeltaTime);
                    Assert.That(state.Position.z, Is.LessThanOrEqualTo(10f - Ball.Radius + Tolerance));
                }

                Assert.That(state.Velocity.z, Is.LessThan(0f), $"No rebotó saliendo desde Z = {startZ}");
            }
        }

        [Test]
        public void Step_WithLobAboveBackWall_LeavesTheCourt()
        {
            var state = new BallState(new Vector3(0f, 4.5f, 8f), new Vector3(0f, 1f, 10f), Vector3.zero);

            state = Simulate(state, 0.3f, BackWall);

            Assert.That(state.Position.z, Is.GreaterThan(10f));
            Assert.That(state.Velocity.z, Is.GreaterThan(0f));
        }

        [TestCase(5f, false)]
        [TestCase(7f, true)]
        public void Step_AgainstSideGlass_BouncesOnlyInsideItsEdges(float z, bool shouldBounce)
        {
            var state = new BallState(new Vector3(4f, 1.5f, z), Vector3.right * 20f, Vector3.zero);

            state = Simulate(state, 0.1f, SideGlass);

            Assert.That(state.Velocity.x < 0f, Is.EqualTo(shouldBounce));
        }

        [Test]
        public void Step_HittingFloorAndGlassInTheSameStep_BouncesOffBoth()
        {
            var state = new BallState(new Vector3(0f, 0.08f, 9.9f), new Vector3(0f, -20f, 30f), Vector3.zero);

            state = CourtSimulator.Step(state, Ball, new[] { Floor, BackWall }, DeltaTime);

            Assert.That(state.Position.y, Is.GreaterThanOrEqualTo(Ball.Radius - Tolerance));
            Assert.That(state.Position.z, Is.LessThanOrEqualTo(10f - Ball.Radius + Tolerance));
            Assert.That(state.Velocity.y, Is.GreaterThan(0f));
            Assert.That(state.Velocity.z, Is.LessThan(0f));
        }

        [Test]
        public void Step_RollingOnFloor_KeepsMovingWithoutSinking()
        {
            var state = new BallState(new Vector3(0f, Ball.Radius, 0f), Vector3.forward * 2f, Vector3.zero);

            state = Simulate(state, 1f, Floor);

            Assert.That(state.Position.z, Is.GreaterThan(1f));
            Assert.That(state.Position.y, Is.EqualTo(Ball.Radius).Within(0.001f));
        }

        private static BallState Simulate(BallState state, float duration, params CourtPanel[] panels)
        {
            int stepCount = Mathf.RoundToInt(duration / DeltaTime);
            for (int i = 0; i < stepCount; i++)
                state = CourtSimulator.Step(state, Ball, panels, DeltaTime);

            return state;
        }
    }
}
