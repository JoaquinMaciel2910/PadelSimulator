using NUnit.Framework;
using UnityEngine;

namespace PadelSim.Simulation.Tests
{
    public class BallSimulatorTests
    {
        private const float FlightTime = 1f;
        private const float MaxErrorInMeters = 0.001f;
        private const int DefaultStepsPerSecond = 240;

        // Golpe hacia +Z desde 1 m de altura, con 3000 rpm de giro en los casos con efecto.
        private static readonly Vector3 ShotPosition = new Vector3(0f, 1f, 0f);
        private static readonly Vector3 ShotVelocity = new Vector3(0f, 3f, 18f);
        private const float ShotSpin = 3000f * 2f * Mathf.PI / 60f;

        [TestCase(60)]
        [TestCase(120)]
        [TestCase(240)]
        public void Step_WithGravityOnly_MatchesExactFormula(int stepsPerSecond)
        {
            BallParameters standard = BallParameters.Standard;
            var ballWithoutDrag = new BallParameters(standard.Mass, standard.Radius, dragCoefficient: 0f);
            var initial = new BallState(new Vector3(0f, 1f, 0f), new Vector3(20f, 4f, 0f), Vector3.zero);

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
            var initial = new BallState(Vector3.zero, Vector3.down * initialDownwardSpeed, Vector3.zero);

            BallState state = Simulate(initial, ball, longFallTime, DefaultStepsPerSecond);

            float speed = state.Velocity.magnitude;
            float expected = TerminalSpeed(ball);
            TestContext.WriteLine($"Desde {initialDownwardSpeed} m/s: termina a {speed:F2} m/s, límite exacto {expected:F2} m/s");

            Assert.That(speed, Is.EqualTo(expected).Within(toleranceInMetersPerSecond));
        }

        [Test]
        public void Step_WithTopspin_LandsShorterThanWithoutSpin()
        {
            float topspin = LandingPoint(Vector3.right * ShotSpin).z;
            float noSpin = LandingPoint(Vector3.zero).z;
            TestContext.WriteLine($"Liftado: pica a {topspin:F2} m; sin giro, a {noSpin:F2} m");

            Assert.That(topspin, Is.LessThan(noSpin));
        }

        [Test]
        public void Step_WithBackspin_LandsLongerThanWithoutSpin()
        {
            float backspin = LandingPoint(Vector3.left * ShotSpin).z;
            float noSpin = LandingPoint(Vector3.zero).z;
            TestContext.WriteLine($"Cortado: pica a {backspin:F2} m; sin giro, a {noSpin:F2} m");

            Assert.That(backspin, Is.GreaterThan(noSpin));
        }

        [Test]
        public void Step_WithoutSpin_OnlyAppliesGravityAndDrag()
        {
            const float deltaTime = 1f / DefaultStepsPerSecond;
            BallParameters ball = BallParameters.Standard;
            var initial = new BallState(ShotPosition, ShotVelocity, Vector3.zero);

            BallState state = BallSimulator.Step(initial, ball, deltaTime);

            float dragFactor =
                0.5f * BallSimulator.AirDensity * ball.DragCoefficient * ball.CrossSectionArea / ball.Mass;
            Vector3 drag = -dragFactor * ShotVelocity.magnitude * ShotVelocity;
            Vector3 expected = ShotVelocity + (BallSimulator.Gravity + drag) * deltaTime;
            Assert.That(Vector3.Distance(state.Velocity, expected), Is.LessThan(0.0001f));
        }

        // Girando sobre el eje vertical, +Y curva hacia +X (la derecha del golpe) y -Y hacia -X.
        [TestCase(1f)]
        [TestCase(-1f)]
        public void Step_WithSidespin_CurvesSideways(float spinDirection)
        {
            float sideways = LandingPoint(Vector3.up * (spinDirection * ShotSpin)).x;
            TestContext.WriteLine($"Giro lateral {spinDirection:+0;-0}: se desvía {sideways:F2} m");

            Assert.That(sideways * spinDirection, Is.GreaterThan(0.1f));
        }

        private static Vector3 LandingPoint(Vector3 angularVelocity)
        {
            const int maxSteps = 10 * DefaultStepsPerSecond;
            var state = new BallState(ShotPosition, ShotVelocity, angularVelocity);

            for (int i = 0; i < maxSteps; i++)
            {
                state = BallSimulator.Step(state, BallParameters.Standard, 1f / DefaultStepsPerSecond);
                if (state.Position.y <= 0f)
                    return state.Position;
            }

            Assert.Fail("La pelota no llegó al suelo.");
            return state.Position;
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
