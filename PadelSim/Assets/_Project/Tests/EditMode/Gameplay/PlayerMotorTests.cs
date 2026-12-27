using NUnit.Framework;
using PadelSim.Simulation;
using UnityEngine;

namespace PadelSim.Gameplay.Tests
{
    public class PlayerMotorTests
    {
        private const float DeltaTime = 1f / 50f;
        private const float Tolerance = 0.001f;

        private static readonly PlayerParameters Player = new PlayerParameters();
        private static readonly PlayerState Standing = new PlayerState(new Vector3(0f, 0f, -5f), Vector3.zero);

        [Test]
        public void Step_WhenStarting_TakesTimeToReachMaxSpeed()
        {
            float speedAtStart = Move(Standing, Vector2.right, CourtSide.Near, duration: 0.1f).Velocity.magnitude;
            float speedLater = Move(Standing, Vector2.right, CourtSide.Near, duration: 0.6f).Velocity.magnitude;

            Assert.That(speedAtStart, Is.GreaterThan(0f).And.LessThan(Player.MaxSpeed));
            Assert.That(speedLater, Is.EqualTo(Player.MaxSpeed).Within(Tolerance));
        }

        [Test]
        public void Step_MovingDiagonally_IsNotFaster()
        {
            PlayerState state = Move(Standing, new Vector2(1f, 1f), CourtSide.Near, duration: 0.6f);

            Assert.That(state.Velocity.magnitude, Is.EqualTo(Player.MaxSpeed).Within(Tolerance));
        }

        [Test]
        public void Step_WhenReleasingStick_SlidesBrieflyAndStops()
        {
            PlayerState running = Move(Standing, Vector2.right, CourtSide.Near, duration: 0.5f);

            PlayerState stopped = Move(running, Vector2.zero, CourtSide.Near, duration: 0.5f);

            float brakingDistance = stopped.Position.x - running.Position.x;
            TestContext.WriteLine($"Frena en {brakingDistance:F2} m");
            Assert.That(stopped.Velocity, Is.EqualTo(Vector3.zero));
            Assert.That(brakingDistance, Is.GreaterThan(0f));
        }

        [TestCase(CourtSide.Near, 0f, 1f)]
        [TestCase(CourtSide.Near, 0f, -1f)]
        [TestCase(CourtSide.Near, 1f, 0f)]
        [TestCase(CourtSide.Near, -1f, 0f)]
        [TestCase(CourtSide.Far, 0f, 1f)]
        [TestCase(CourtSide.Far, 0f, -1f)]
        public void Step_RunningIntoALimit_StaysInOwnHalf(CourtSide side, float moveX, float moveY)
        {
            float sideSign = side == CourtSide.Near ? -1f : 1f;
            var start = new PlayerState(new Vector3(0f, 0f, 5f * sideSign), Vector3.zero);

            Vector3 position = Move(start, new Vector2(moveX, moveY), side, duration: 5f).Position;

            float distanceFromNet = position.z * sideSign;
            float maxX = CourtDimensions.HalfWidth - Player.Radius;
            float maxDistance = CourtDimensions.HalfLength - Player.Radius;
            Assert.That(distanceFromNet, Is.InRange(Player.Radius - Tolerance, maxDistance + Tolerance));
            Assert.That(Mathf.Abs(position.x), Is.LessThanOrEqualTo(maxX + Tolerance));
        }

        [Test]
        public void Step_PushingDiagonallyAgainstTheNet_SlidesAlongIt()
        {
            var atNet = new PlayerState(new Vector3(0f, 0f, -Player.Radius), Vector3.zero);

            PlayerState state = Move(atNet, new Vector2(1f, 1f), CourtSide.Near, duration: 0.5f);

            Assert.That(state.Position.x, Is.GreaterThan(0.5f));
        }

        [Test]
        public void Step_WithSpeedFactor_LimitsMaxSpeed()
        {
            PlayerState state = Standing;
            for (int i = 0; i < 50; i++)
            {
                state = PlayerMotor.Step(
                    state, new PlayerIntent(Vector2.right), Player, CourtSide.Near, DeltaTime, speedFactor: 0.5f);
            }

            Assert.That(state.Velocity.magnitude, Is.EqualTo(Player.MaxSpeed * 0.5f).Within(Tolerance));
        }

        private static PlayerState Move(PlayerState state, Vector2 direction, CourtSide side, float duration)
        {
            int stepCount = Mathf.RoundToInt(duration / DeltaTime);
            for (int i = 0; i < stepCount; i++)
                state = PlayerMotor.Step(state, new PlayerIntent(direction), Player, side, DeltaTime);

            return state;
        }
    }
}
