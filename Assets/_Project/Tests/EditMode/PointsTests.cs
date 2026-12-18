using NUnit.Framework;
using SliceALot.Core;

namespace SliceALot.Tests
{
    public class PointsTests
    {
        [TestCase(0, 1000)]
        [TestCase(0.033, 633)]
        [TestCase(0.05, 500)]
        [TestCase(0.1, 250)]
        [TestCase(0.5, 1)]
        [TestCase(-1e-9, 1000)]
        public void FivePercentagePointsHalveThePoints(double error, int points) => Assert.That(Points.Of(error), Is.EqualTo(points));
    }
}
