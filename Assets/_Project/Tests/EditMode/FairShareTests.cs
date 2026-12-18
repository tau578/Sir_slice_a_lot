using NUnit.Framework;
using SliceALot.Core;

namespace SliceALot.Tests
{
    public class FairShareTests
    {
        [TestCase(new[] { 52.0, 48.0 }, new[] { 1.0, 1.0 }, 0.02, TestName = "Example from the brief: 52 to 48")]
        [TestCase(new[] { 1.0, 1.0 }, new[] { 1.0, 1.0 }, 0.0, TestName = "Exactly in half")]
        [TestCase(new[] { 1.0, 2.0 }, new[] { 2.0, 1.0 }, 0.0, TestName = "The large piece goes to whoever is owed more")]
        [TestCase(new[] { 50.0, 40.0, 10.0 }, new[] { 1.0, 1.0 }, 0.10, TestName = "An extra piece counts as crumbs")]
        [TestCase(new[] { 1.0 }, new[] { 1.0, 1.0 }, 0.5, TestName = "Not enough pieces")]
        public void Error(double[] volumes, double[] targets, double expected) =>
            Assert.That(FairShare.Error(volumes, targets), Is.EqualTo(expected).Within(1e-9));
    }
}
