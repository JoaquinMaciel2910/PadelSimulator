using NUnit.Framework;
using UnityEngine;

namespace PadelSim.Simulation.Tests
{
    public class CourtNetTests
    {
        private const float DeltaTime = 1f / 200f;

        // A 0,90 m la pelota pasa por el centro (0,88 m) pero no cerca del poste (0,916 m).
        [TestCase(0f, 0.80f, false)]
        [TestCase(0f, 1.00f, true)]
        [TestCase(0f, 0.90f, true)]
        [TestCase(4.5f, 0.90f, false)]
        public void Net_StopsOnlyBallsBelowItsHeight(float x, float height, bool shouldPass)
        {
            var state = new BallState(new Vector3(x, height, -0.5f), Vector3.forward * 20f, Vector3.zero);

            state = Simulate(state, 0.1f);

            Assert.That(state.Position.z > 0f, Is.EqualTo(shouldPass));
        }

        [TestCase(-1f)]
        [TestCase(1f)]
        public void Net_HitAt200KmPerHour_KeepsBallOnItsSide(float side)
        {
            const float speed = 200f / 3.6f;
            var state = new BallState(new Vector3(0f, 0.6f, side * 3f), Vector3.back * (side * speed), Vector3.zero);

            state = Simulate(state, 1f);

            float distanceFromNet = state.Position.z * side;
            TestContext.WriteLine($"Un segundo después está a {distanceFromNet:F2} m de la red");
            Assert.That(distanceFromNet, Is.GreaterThan(0f));
        }

        private static BallState Simulate(BallState state, float duration)
        {
            int stepCount = Mathf.RoundToInt(duration / DeltaTime);
            for (int i = 0; i < stepCount; i++)
                state = CourtSimulator.Step(state, BallParameters.Standard, CourtLayout.Panels, DeltaTime);

            return state;
        }
    }
}
