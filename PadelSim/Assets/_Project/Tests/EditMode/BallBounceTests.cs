using NUnit.Framework;
using UnityEngine;

namespace PadelSim.Simulation.Tests
{
    public class BallBounceTests
    {
        private const float Tolerance = 0.0001f;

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
            float reboundHeight = SimulateDropTest(dropHeight: 2.54f, BallBounce.GroundRestitution);
            TestContext.WriteLine($"Rebote desde 2,54 m: {reboundHeight:F3} m");

            Assert.That(reboundHeight, Is.InRange(1.35f, 1.45f));
        }

        // Las alturas se miden desde la parte de abajo de la pelota.
        private static float SimulateDropTest(float dropHeight, float restitution)
        {
            const float deltaTime = 1f / 240f;
            const int maxSteps = 10 * 240;
            BallParameters ball = BallParameters.Standard;
            var state = new BallState(Vector3.up * (dropHeight + ball.Radius), Vector3.zero, Vector3.zero);
            bool hasBounced = false;

            for (int i = 0; i < maxSteps; i++)
            {
                state = BallSimulator.Step(state, ball, deltaTime);
                state = BallBounce.AgainstPlane(state, ball, Vector3.zero, Vector3.up, restitution);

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
