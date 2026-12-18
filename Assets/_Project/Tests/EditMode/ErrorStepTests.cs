using NUnit.Framework;
using SliceALot.Core;

namespace SliceALot.Tests
{
    public class ErrorStepTests
    {
        [TestCase(0.0, 0)]
        [TestCase(0.0099, 0)]
        [TestCase(0.01, 1)]
        [TestCase(0.05, 2)]
        [TestCase(0.0999, 2)]
        [TestCase(0.1, 3)]
        [TestCase(0.35, 5)]
        [TestCase(0.5, 7)]
        [TestCase(1.0, 7)]
        public void LowerLimitBelongsToItsStep(double error, int step) => Assert.That(ErrorStep.Of(error), Is.EqualTo(step));

        [Test]
        public void LastStepIsCounted() => Assert.That(ErrorStep.Of(1.0), Is.EqualTo(ErrorStep.Count - 1));
    }
}
