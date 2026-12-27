using NUnit.Framework;
using PadelSim.Simulation;
using UnityEngine;

namespace PadelSim.Gameplay.Tests
{
    public class SwingTests
    {
        private const float DeltaTime = 1f / 50f;
        private const float Tolerance = 0.001f;

        private static readonly SwingParameters Parameters = new SwingParameters();
        private static readonly Vector3 PlayerPosition = new Vector3(0f, 0f, -6f);

        [TestCase(0.5f, 0.5f, 0f)]
        [TestCase(1f, 1f, 0f)]
        [TestCase(1.5f, 1f, 0.5f)]
        [TestCase(5f, 1f, 1f)]
        public void Charge_GrowsToFullStrengthAndThenOvercharges(float time, float strength, float overcharge)
        {
            SwingCharge charge = Hold(time);

            Assert.That(charge.GetStrength(Parameters), Is.EqualTo(strength).Within(Tolerance));
            Assert.That(charge.GetOvercharge(Parameters), Is.EqualTo(overcharge).Within(Tolerance));
        }

        [Test]
        public void Charge_WhenReleased_FiresOnlyOnceAndStartsOver()
        {
            SwingCharge released = Hold(0.5f).Step(isCharging: false, DeltaTime, out bool firstStep);
            released.Step(isCharging: false, DeltaTime, out bool secondStep);

            Assert.That(firstStep, Is.True);
            Assert.That(secondStep, Is.False);
            Assert.That(released.GetStrength(Parameters), Is.Zero);
        }

        // La pelota viene desde la red (Z = 0) hacia el jugador, que está en Z = -6.
        [TestCase(-2f, SwingResult.TooEarly)]
        [TestCase(-5f, SwingResult.Hit)]
        [TestCase(-6.5f, SwingResult.Hit)]
        [TestCase(-8f, SwingResult.TooLate)]
        public void Evaluate_DependsOnWhereTheBallIs(float ballZ, SwingResult expected)
        {
            BallState ball = CreateBall(new Vector3(0f, 1f, ballZ), Vector3.back * 10f);

            Assert.That(Swing.Evaluate(PlayerPosition, ball, Parameters), Is.EqualTo(expected));
        }

        [Test]
        public void Evaluate_WhenBallReturnsFromTheGlass_IsStillEarly()
        {
            BallState ball = CreateBall(new Vector3(0f, 1f, -9f), Vector3.forward * 5f);

            Assert.That(Swing.Evaluate(PlayerPosition, ball, Parameters), Is.EqualTo(SwingResult.TooEarly));
        }

        [Test]
        public void Evaluate_WhenBallIsTooHigh_IsNotAHit()
        {
            BallState ball = CreateBall(new Vector3(0f, 3.5f, -6f), Vector3.back * 10f);

            Assert.That(Swing.Evaluate(PlayerPosition, ball, Parameters), Is.Not.EqualTo(SwingResult.Hit));
        }

        [Test]
        public void GetSpeed_GrowsWithStrength()
        {
            Assert.That(Swing.GetSpeed(0f, Parameters), Is.EqualTo(Parameters.SoftSpeed).Within(Tolerance));
            Assert.That(Swing.GetSpeed(1f, Parameters), Is.EqualTo(Parameters.HardSpeed).Within(Tolerance));
        }

        // El destino siempre está del otro lado. Para la mitad lejana, "adelante" es hacia Z negativo.
        [TestCase(CourtSide.Near, 0f, 0f, 0f, 7f)]
        [TestCase(CourtSide.Near, 0f, 1f, 0f, 9f)]
        [TestCase(CourtSide.Near, 0f, -1f, 0f, 3f)]
        [TestCase(CourtSide.Near, -1f, 0f, -3.8f, 7f)]
        [TestCase(CourtSide.Near, 1f, 0f, 3.8f, 7f)]
        [TestCase(CourtSide.Far, 0f, -1f, 0f, -9f)]
        [TestCase(CourtSide.Far, 0f, 1f, 0f, -3f)]
        public void GetTarget_FollowsTheStick(CourtSide side, float aimX, float aimY, float targetX, float targetZ)
        {
            Vector3 target = Swing.GetTarget(new Vector2(aimX, aimY), side, Parameters);

            Assert.That(Vector3.Distance(target, new Vector3(targetX, 0f, targetZ)), Is.LessThan(Tolerance));
        }

        private static BallState CreateBall(Vector3 position, Vector3 velocity)
        {
            return new BallState(position, velocity, Vector3.zero);
        }

        private static SwingCharge Hold(float time)
        {
            SwingCharge charge = default;
            int stepCount = Mathf.RoundToInt(time / DeltaTime);
            for (int i = 0; i < stepCount; i++)
                charge = charge.Step(isCharging: true, DeltaTime, out _);

            return charge;
        }
    }
}
