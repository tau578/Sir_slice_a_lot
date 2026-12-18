using NUnit.Framework;
using SliceALot.Core;

namespace SliceALot.Tests
{
    public sealed class DialTests
    {
        [TestCase(2 / 3.0)]
        [TestCase(1 / 3.0)]
        [TestCase(1 / 6.0)]
        public void TheFairShareIsOnTheMark(double fair) => Assert.That(Dial.Angle(fair, fair), Is.EqualTo(0).Within(1e-9));

        [Test]
        public void TooLittleIsLeftAndTooMuchIsRight()
        {
            Assert.That(Dial.Angle(0.3, 1 / 3.0), Is.Negative);
            Assert.That(Dial.Angle(0.4, 1 / 3.0), Is.Positive);
        }

        [Test]
        public void OnePercentagePointIsVisible() => Assert.That(Dial.Angle(0.26, 0.25), Is.GreaterThan(5));

        [Test]
        public void ABiggerMistakeAlwaysShowsAsABiggerAngle()
        {
            double previous = 0;
            for (double share = 0.18; share <= 1; share += 0.01)
            {
                double angle = Dial.Angle(share, 1 / 6.0);
                Assert.That(angle, Is.GreaterThan(previous).And.LessThan(150));
                previous = angle;
            }
        }
    }
}
