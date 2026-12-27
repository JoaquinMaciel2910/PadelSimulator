using NUnit.Framework;
using PadelSim.Simulation;
using UnityEngine;

namespace PadelSim.Gameplay.Tests
{
    public class ShotSolverTests
    {
        private const float DeltaTime = 1f / 200f;
        private const float MaxAimError = 0.2f;

        private static readonly BallParameters Ball = BallParameters.Standard;
        private static readonly Vector3 FromBack = new Vector3(0f, 1f, -6.5f);

        // Destinos profundos, al medio y a los costados, con fuerzas razonables.
        [TestCase(0f, 7f, 14f)]
        [TestCase(0f, 7f, 20f)]
        [TestCase(0f, 9f, 16f)]
        [TestCase(-3.8f, 7f, 18f)]
        [TestCase(3.8f, 7f, 18f)]
        [TestCase(0f, 3f, 11f)]
        public void Solve_WithReasonableStrength_LandsOnTarget(float targetX, float targetZ, float speed)
        {
            var target = new Vector3(targetX, 0f, targetZ);

            Vector3 landing = Land(FromBack, ShotSolver.Solve(FromBack, target, speed, Ball));

            Assert.That(HorizontalDistance(landing, target), Is.LessThan(MaxAimError));
        }

        [Test]
        public void Solve_FromTheFarSide_LandsOnTheNearSide()
        {
            var from = new Vector3(1f, 1f, 6.5f);
            var target = new Vector3(-2f, 0f, -7f);

            Vector3 landing = Land(from, ShotSolver.Solve(from, target, 18f, Ball));

            Assert.That(HorizontalDistance(landing, target), Is.LessThan(MaxAimError));
        }

        // Corta y con toda la fuerza, pegándole bajo: no hay forma de que pique ahí, así que va a la red.
        [Test]
        public void Solve_TooStrongForAShortTarget_KeepsStrengthAndHitsTheNet()
        {
            const float speed = 26f;
            Vector3 velocity = ShotSolver.Solve(FromBack, new Vector3(0f, 0f, 3f), speed, Ball);

            Vector3 landing = Land(FromBack, velocity);

            Assert.That(velocity.magnitude, Is.EqualTo(speed).Within(0.001f));
            Assert.That(landing.z, Is.LessThan(0f));
        }

        // Pegándole alto y cerca de la red, el mismo destino con la misma fuerza sí se puede.
        [Test]
        public void Solve_FromAHighContact_CanHitHardAndShort()
        {
            var from = new Vector3(0f, 2.6f, -1.5f);
            var target = new Vector3(0f, 0f, 3f);

            Vector3 landing = Land(from, ShotSolver.Solve(from, target, 26f, Ball));

            Assert.That(HorizontalDistance(landing, target), Is.LessThan(MaxAimError));
        }

        [Test]
        public void Solve_TooSoftToReach_KeepsStrengthAndLandsShort()
        {
            const float speed = 8f;
            var target = new Vector3(0f, 0f, 9f);
            Vector3 velocity = ShotSolver.Solve(FromBack, target, speed, Ball);

            Vector3 landing = Land(FromBack, velocity);

            Assert.That(velocity.magnitude, Is.EqualTo(speed).Within(0.001f));
            Assert.That(landing.z, Is.LessThan(target.z - 1f));
        }

        // Primer pique en la cancha real, con red y paredes.
        private static Vector3 Land(Vector3 from, Vector3 velocity)
        {
            const int maxSteps = 1000;
            var state = new BallState(from, velocity, Vector3.zero);

            for (int i = 0; i < maxSteps; i++)
            {
                BallState next = CourtSimulator.Step(state, Ball, CourtLayout.Panels, DeltaTime);
                bool hasBouncedOnFloor = state.Velocity.y < 0f && next.Velocity.y > 0f && next.Position.y < 0.3f;
                if (hasBouncedOnFloor)
                    return next.Position;

                state = next;
            }

            Assert.Fail("La pelota no picó.");
            return state.Position;
        }

        private static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            Vector3 difference = a - b;
            difference.y = 0f;

            return difference.magnitude;
        }
    }
}
