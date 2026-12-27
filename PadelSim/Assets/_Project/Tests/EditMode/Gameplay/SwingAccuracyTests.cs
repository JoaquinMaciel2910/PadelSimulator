using NUnit.Framework;
using PadelSim.Simulation;
using UnityEngine;

namespace PadelSim.Gameplay.Tests
{
    public class SwingAccuracyTests
    {
        private const float MaxPlayerSpeed = 5f;
        private const float Reach = 1.2f;
        private const float Tolerance = 0.001f;

        private static readonly AccuracyParameters Accuracy = new AccuracyParameters();
        private static readonly Vector3 PlayerPosition = new Vector3(0f, 0f, -6f);
        private static readonly Vector3 PerfectShot = new Vector3(0f, 2f, 20f);

        [Test]
        public void Measure_StandingAtAComfortableDistance_HasNoErrors()
        {
            ContactErrors errors = Measure(ballOffset: new Vector3(0.5f, 1f, 0.4f));

            Assert.That(errors.Stretch, Is.Zero);
            Assert.That(errors.Jam, Is.Zero);
            Assert.That(errors.Late, Is.Zero);
            Assert.That(errors.Running, Is.Zero);
        }

        [Test]
        public void Measure_DetectsEachCause()
        {
            Assert.That(Measure(new Vector3(1.15f, 1f, 0f)).Stretch, Is.GreaterThan(0.5f));
            Assert.That(Measure(new Vector3(0.05f, 1f, 0f)).Jam, Is.GreaterThan(0.5f));
            Assert.That(Measure(new Vector3(0.3f, 1f, -0.7f)).Late, Is.GreaterThan(0.5f));
            Assert.That(Measure(new Vector3(0.5f, 1f, 0f), playerSpeed: 4.5f).Running, Is.GreaterThan(0.5f));
        }

        // Tocar el stick para apuntar mueve un poco al jugador, y eso no tiene que contar como correr.
        [Test]
        public void Measure_MovingSlightlyToAim_IsNotRunning()
        {
            Assert.That(Measure(new Vector3(0.5f, 1f, 0f), playerSpeed: 1.5f).Running, Is.Zero);
        }

        // Para la mitad lejana, "detrás del cuerpo" es hacia Z positivo.
        [Test]
        public void Measure_FromTheFarSide_MirrorsWhatIsLate()
        {
            var player = new PlayerState(new Vector3(0f, 0f, 6f), Vector3.zero);
            var ball = new BallState(new Vector3(0.3f, 1f, 6.7f), Vector3.zero, Vector3.zero);

            ContactErrors errors = SwingAccuracy.Measure(
                player, MaxPlayerSpeed, CourtSide.Far, ball, overcharge: 0f, Reach, Accuracy);

            Assert.That(errors.Late, Is.GreaterThan(0.5f));
        }

        [Test]
        public void Apply_WithoutErrorsOrLuck_KeepsThePerfectShot()
        {
            Vector3 velocity = SwingAccuracy.Apply(PerfectShot, default, Vector2.zero, Accuracy);

            Assert.That(Vector3.Distance(velocity, PerfectShot), Is.LessThan(Tolerance));
        }

        [Test]
        public void Apply_Overcharged_LiftsTheShotWithoutChangingItsStrength()
        {
            Vector3 velocity = Apply(CreateErrors(overcharge: 1f));

            Assert.That(velocity.y, Is.GreaterThan(PerfectShot.y));
            Assert.That(velocity.magnitude, Is.EqualTo(PerfectShot.magnitude).Within(Tolerance));
        }

        [Test]
        public void Apply_WithBadDistance_WeakensTheShot()
        {
            Assert.That(Apply(CreateErrors(stretch: 1f)).magnitude, Is.LessThan(PerfectShot.magnitude));
            Assert.That(Apply(CreateErrors(jam: 1f)).magnitude, Is.LessThan(PerfectShot.magnitude));
        }

        // Tarde, la pelota se va hacia el lado del cuerpo en el que estaba, sin importar hacia dónde se ataque.
        [TestCase(1f, 1f)]
        [TestCase(-1f, 1f)]
        [TestCase(1f, -1f)]
        [TestCase(-1f, -1f)]
        public void Apply_Late_DeviatesTowardTheSideOfTheBall(float ballSide, float forward)
        {
            var shot = new Vector3(0f, 2f, 20f * forward);

            Vector3 velocity = SwingAccuracy.Apply(
                shot, CreateErrors(late: 1f, ballSide: ballSide), Vector2.zero, Accuracy);

            Assert.That(velocity.x * ballSide, Is.GreaterThan(1f));
            Assert.That(velocity.z * forward, Is.GreaterThan(0f));
        }

        [Test]
        public void Apply_Running_MakesLuckMatterMore()
        {
            var luck = new Vector2(1f, 0f);
            Vector3 steady = SwingAccuracy.Apply(PerfectShot, default, luck, Accuracy);
            Vector3 running = SwingAccuracy.Apply(PerfectShot, CreateErrors(running: 1f), luck, Accuracy);

            Assert.That(Mathf.Abs(running.x), Is.GreaterThan(Mathf.Abs(steady.x)));
        }

        private static ContactErrors Measure(Vector3 ballOffset, float playerSpeed = 0f)
        {
            var player = new PlayerState(PlayerPosition, Vector3.right * playerSpeed);
            var ball = new BallState(PlayerPosition + ballOffset, Vector3.back * 6f, Vector3.zero);

            return SwingAccuracy.Measure(
                player, MaxPlayerSpeed, CourtSide.Near, ball, overcharge: 0f, Reach, Accuracy);
        }

        private static Vector3 Apply(ContactErrors errors)
        {
            return SwingAccuracy.Apply(PerfectShot, errors, Vector2.zero, Accuracy);
        }

        private static ContactErrors CreateErrors(
            float overcharge = 0f, float stretch = 0f, float jam = 0f, float late = 0f, float running = 0f,
            float ballSide = 1f)
        {
            return new ContactErrors(overcharge, stretch, jam, late, running, ballSide);
        }
    }
}
