using System;
using NUnit.Framework;

namespace PadelSim.Simulation.Tests
{
    public class RestitutionTests
    {
        private const float FipDropHeight = 2.54f;
        private const float Tolerance = 0.001f;

        // La norma FIP exige un rebote de entre 1,35 m y 1,45 m.
        [TestCase(1.35f, 0.729f)]
        [TestCase(1.45f, 0.756f)]
        public void FromDropTest_WithFipHeights_ReturnsExpectedRestitution(float reboundHeight, float expected)
        {
            float restitution = Restitution.FromDropTest(FipDropHeight, reboundHeight);

            Assert.That(restitution, Is.EqualTo(expected).Within(Tolerance));
        }

        [Test]
        public void FromDropTest_WithZeroDropHeight_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Restitution.FromDropTest(0f, 1f));
        }
    }
}
