using NUnit.Framework;
using UnityEngine;

namespace PadelSim.Simulation.Tests
{
    public class BallSimulatorTests
    {
        private const float FlightTime = 1f;
        private const float MaxErrorInMeters = 0.001f;

        [TestCase(60)]
        [TestCase(120)]
        [TestCase(240)]
        public void Step_WithGravityOnly_MatchesExactFormula(int stepsPerSecond)
        {
            BallParameters standard = BallParameters.Standard;
            var ballWithoutDrag = new BallParameters(standard.Mass, standard.Radius, dragCoefficient: 0f);
            var initial = new BallState(new Vector3(0f, 1f, 0f), new Vector3(20f, 4f, 0f));

            BallState state = Simulate(initial, ballWithoutDrag, FlightTime, stepsPerSecond);

            float error = Vector3.Distance(state.Position, ExactPosition(initial, FlightTime));
            TestContext.WriteLine($"{stepsPerSecond} pasos/s: error de {error * 100f:F2} cm");

            Assert.That(error, Is.LessThanOrEqualTo(MaxErrorInMeters));
        }

        // Soltada desde el reposo acelera hasta la velocidad límite; lanzada más rápido, se frena hasta ella.
        [TestCase(0f)]
        [TestCase(40f)]
        public void Step_WithDrag_ReachesTerminalVelocity(float initialDownwardSpeed)
        {
            const float longFallTime = 15f;
            const float toleranceInMetersPerSecond = 0.01f;
            BallParameters ball = BallParameters.Standard;
            var initial = new BallState(Vector3.zero, Vector3.down * initialDownwardSpeed);

            BallState state = Simulate(initial, ball, longFallTime, stepsPerSecond: 240);

            float speed = state.Velocity.magnitude;
            float expected = TerminalSpeed(ball);
            TestContext.WriteLine($"Desde {initialDownwardSpeed} m/s: termina a {speed:F2} m/s, límite exacto {expected:F2} m/s");

            Assert.That(speed, Is.EqualTo(expected).Within(toleranceInMetersPerSecond));
        }

        private static BallState Simulate(BallState initial, BallParameters ball, float duration, int stepsPerSecond)
        {
            float deltaTime = 1f / stepsPerSecond;
            int stepCount = Mathf.RoundToInt(duration * stepsPerSecond);

            BallState state = initial;
            for (int i = 0; i < stepCount; i++)
                state = BallSimulator.Step(state, ball, deltaTime);

            return state;
        }

        // Fórmula exacta con aceleración constante: p = p₀ + v₀·t + ½·g·t²
        private static Vector3 ExactPosition(BallState initial, float time)
        {
            return initial.Position + initial.Velocity * time + 0.5f * time * time * BallSimulator.Gravity;
        }

        // El peso y el arrastre se igualan: m·g = ½·ρ·Cd·A·v², y se despeja v.
        private static float TerminalSpeed(BallParameters ball)
        {
            float weight = ball.Mass * BallSimulator.Gravity.magnitude;
            float dragPerSpeedSquared =
                0.5f * BallSimulator.AirDensity * ball.DragCoefficient * ball.CrossSectionArea;

            return Mathf.Sqrt(weight / dragPerSpeedSquared);
        }
    }
}
