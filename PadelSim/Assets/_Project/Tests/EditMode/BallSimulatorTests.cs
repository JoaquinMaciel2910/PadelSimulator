using NUnit.Framework;
using UnityEngine;

namespace PadelSim.Simulation.Tests
{
    public class BallSimulatorTests
    {
        private const float FlightTime = 1f;
        private const float RoundingMargin = 0.001f;

        [TestCase(60)]
        [TestCase(120)]
        [TestCase(240)]
        public void Step_WithGravityOnly_StaysWithinExpectedError(int stepsPerSecond)
        {
            float deltaTime = 1f / stepsPerSecond;
            int stepCount = Mathf.RoundToInt(FlightTime * stepsPerSecond);
            var initial = new BallState(new Vector3(0f, 1f, 0f), new Vector3(20f, 4f, 0f));

            BallState state = initial;
            for (int i = 0; i < stepCount; i++)
                state = BallSimulator.Step(state, deltaTime);

            float error = Vector3.Distance(state.Position, ExactPosition(initial, FlightTime));
            TestContext.WriteLine($"{stepsPerSecond} pasos/s: error de {error * 100f:F2} cm");

            // Error teórico de Euler semi-implícito con aceleración constante: ½ · g · Δt · t
            float expectedError = 0.5f * BallSimulator.Gravity.magnitude * deltaTime * FlightTime;
            Assert.That(error, Is.LessThanOrEqualTo(expectedError + RoundingMargin));
        }

        // Fórmula exacta con aceleración constante: p = p₀ + v₀·t + ½·g·t²
        private static Vector3 ExactPosition(BallState initial, float time)
        {
            return initial.Position + initial.Velocity * time + 0.5f * time * time * BallSimulator.Gravity;
        }
    }
}
