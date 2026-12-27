using NUnit.Framework;

namespace PadelSim.Simulation.Tests
{
    public class CourtDimensionsTests
    {
        private const float Tolerance = 0.0001f;

        [TestCase(0f, 0.88f)]
        [TestCase(2.5f, 0.90f)]
        [TestCase(5f, 0.92f)]
        [TestCase(-5f, 0.92f)]
        public void NetHeightAt_RisesFromCenterToBothEnds(float x, float expectedHeight)
        {
            Assert.That(CourtDimensions.NetHeightAt(x), Is.EqualTo(expectedHeight).Within(Tolerance));
        }

        // La reja lateral mide 3 m en el centro y sube a 4 m en los últimos 2 m de cada punta.
        [TestCase(0f, 3f)]
        [TestCase(7.9f, 3f)]
        [TestCase(8.1f, 4f)]
        [TestCase(-8.1f, 4f)]
        public void SideHeightAt_IsHigherOnlyAtBothEnds(float z, float expectedHeight)
        {
            Assert.That(CourtDimensions.SideHeightAt(z), Is.EqualTo(expectedHeight).Within(Tolerance));
        }
    }
}
