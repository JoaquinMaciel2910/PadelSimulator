using NUnit.Framework;
using UnityEngine;

namespace PadelSim.Simulation.Tests
{
    public class BallBounceTests
    {
        private const float Tolerance = 0.0001f;
        private const float HeavySpin = 3000f * 2f * Mathf.PI / 60f;

        // Avanzando hacia +Z, un giro hacia +X es liftado y uno hacia -X, cortado.
        private static readonly Vector3 Topspin = Vector3.right * HeavySpin;
        private static readonly Vector3 Backspin = Vector3.left * HeavySpin;

        [Test]
        public void Reflect_AgainstGround_InvertsOnlyVerticalVelocity()
        {
            Vector3 velocity = BallBounce.Reflect(new Vector3(3f, -8f, 10f), Vector3.up, restitution: 0.5f);

            Assert.That(Vector3.Distance(velocity, new Vector3(3f, 4f, 10f)), Is.LessThan(Tolerance));
        }

        [Test]
        public void Reflect_AgainstBackWall_InvertsOnlyForwardVelocity()
        {
            Vector3 velocity = BallBounce.Reflect(new Vector3(3f, 2f, 10f), Vector3.back, restitution: 0.5f);

            Assert.That(Vector3.Distance(velocity, new Vector3(3f, 2f, -5f)), Is.LessThan(Tolerance));
        }

        [Test]
        public void Reflect_WhenMovingAway_KeepsVelocity()
        {
            var movingUp = new Vector3(3f, 4f, 10f);

            Vector3 velocity = BallBounce.Reflect(movingUp, Vector3.up, restitution: 0.5f);

            Assert.That(velocity, Is.EqualTo(movingUp));
        }

        // Prueba FIP: soltada desde 2,54 m, la pelota debe subir entre 1,35 m y 1,45 m.
        [Test]
        public void AgainstPlane_InFipDropTest_ReboundsWithinRange()
        {
            float reboundHeight = SimulateDropTest(dropHeight: 2.54f, SurfaceParameters.Ground);
            TestContext.WriteLine($"Rebote desde 2,54 m: {reboundHeight:F3} m");

            Assert.That(reboundHeight, Is.InRange(1.35f, 1.45f));
        }

        [Test]
        public void AgainstPlane_WithTopspin_LeavesFasterThanWithoutSpin()
        {
            var arrival = new Vector3(0f, -6f, 10f);
            float topspin = BounceOnGround(arrival, Topspin).Velocity.z;
            float noSpin = BounceOnGround(arrival, Vector3.zero).Velocity.z;
            TestContext.WriteLine($"Llega a 10 m/s. Liftada sale a {topspin:F2} m/s; sin giro, a {noSpin:F2} m/s");

            Assert.That(topspin, Is.GreaterThan(noSpin));
        }

        [Test]
        public void AgainstPlane_WithBackspin_LeavesSlowerThanWithoutSpin()
        {
            var arrival = new Vector3(0f, -6f, 10f);
            float backspin = BounceOnGround(arrival, Backspin).Velocity.z;
            float noSpin = BounceOnGround(arrival, Vector3.zero).Velocity.z;
            TestContext.WriteLine($"Llega a 10 m/s. Cortada sale a {backspin:F2} m/s; sin giro, a {noSpin:F2} m/s");

            Assert.That(backspin, Is.LessThan(noSpin));
        }

        [Test]
        public void AgainstPlane_WithSlowBackspinDropShot_MovesBackward()
        {
            float forwardSpeed = BounceOnGround(new Vector3(0f, -5f, 3f), Backspin).Velocity.z;
            TestContext.WriteLine($"Dejada: llega a 3 m/s y sale a {forwardSpeed:F2} m/s");

            Assert.That(forwardSpeed, Is.LessThan(0f));
        }

        [TestCase(3000f)]
        [TestCase(0f)]
        [TestCase(-3000f)]
        public void AgainstPlane_WithFriction_NeverAddsEnergy(float spinRpm)
        {
            var velocity = new Vector3(2f, -6f, 10f);
            Vector3 spin = Vector3.right * (spinRpm * 2f * Mathf.PI / 60f);
            float before = KineticEnergy(velocity, spin);

            BallState state = BounceOnGround(velocity, spin);

            float after = KineticEnergy(state.Velocity, state.AngularVelocity);
            TestContext.WriteLine($"{spinRpm} rpm: energía de {before:F2} J a {after:F2} J");
            Assert.That(after, Is.LessThanOrEqualTo(before));
        }

        private static BallState BounceOnGround(Vector3 velocity, Vector3 angularVelocity)
        {
            BallParameters ball = BallParameters.Standard;
            var state = new BallState(Vector3.up * ball.Radius, velocity, angularVelocity);

            return BallBounce.AgainstPlane(state, ball, Vector3.zero, Vector3.up, SurfaceParameters.Ground);
        }

        // Energía del avance más energía del giro: ½·m·v² + ½·I·ω²
        private static float KineticEnergy(Vector3 velocity, Vector3 angularVelocity)
        {
            BallParameters ball = BallParameters.Standard;

            return 0.5f * ball.Mass * velocity.sqrMagnitude
                + 0.5f * ball.MomentOfInertia * angularVelocity.sqrMagnitude;
        }

        // Las alturas se miden desde la parte de abajo de la pelota.
        private static float SimulateDropTest(float dropHeight, SurfaceParameters surface)
        {
            const float deltaTime = 1f / 240f;
            const int maxSteps = 10 * 240;
            BallParameters ball = BallParameters.Standard;
            var state = new BallState(Vector3.up * (dropHeight + ball.Radius), Vector3.zero, Vector3.zero);
            bool hasBounced = false;

            for (int i = 0; i < maxSteps; i++)
            {
                state = BallSimulator.Step(state, ball, deltaTime);
                state = BallBounce.AgainstPlane(state, ball, Vector3.zero, Vector3.up, surface);

                bool isMovingUp = state.Velocity.y > 0f;
                if (hasBounced && !isMovingUp)
                    return state.Position.y - ball.Radius;

                hasBounced |= isMovingUp;
            }

            Assert.Fail("La pelota no completó el rebote.");
            return 0f;
        }
    }
}
