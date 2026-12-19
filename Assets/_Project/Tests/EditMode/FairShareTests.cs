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

        [TestCase(new[] { 1.0, 3.0, 2.0 }, new[] { 3.0, 2.0, 1.0 }, new[] { 1, 2, 0 }, TestName = "Everyone gets a piece by seniority")]
        [TestCase(new[] { 5.0, 1.0, 4.0 }, new[] { 1.0, 2.0 }, new[] { 2, 0 }, TestName = "The smallest piece is left over")]
        [TestCase(new[] { 1.0, 2.0 }, new[] { 1.0, 1.0, 1.0 }, new[] { 1, 0, -1 }, TestName = "The last one leaves empty-handed")]
        public void Assign(double[] volumes, double[] targets, int[] expected) =>
            Assert.That(FairShare.Assign(volumes, targets), Is.EqualTo(expected));

        [TestCase(new[] { 1.0, 1.0 }, 1.0, TestName = "Accuracy: exactly in half")]
        [TestCase(new[] { 52.0, 48.0 }, 0.96, TestName = "Accuracy: 52 to 48")]
        [TestCase(new[] { 60.0, 40.0 }, 0.8, TestName = "Accuracy: 60 to 40")]
        [TestCase(new[] { 24.9, 42.2, 32.9 }, 0.8227, TestName = "Accuracy: three heads of playtest 2")]
        public void AccuracyCountsMissingAndExtra(double[] volumes, double expected)
        {
            double error = FairShare.Error(volumes, System.Array.ConvertAll(volumes, _ => 1.0));
            Assert.That(FairShare.Accuracy(error), Is.EqualTo(expected).Within(1e-4));
        }

        [TestCase(0.5, 0)]
        [TestCase(0.8, 0)]
        [TestCase(-1e-9, 1)]
        public void AccuracyStaysBetweenZeroAndOne(double error, double expected) => Assert.That(FairShare.Accuracy(error), Is.EqualTo(expected));

        [TestCase(new[] { 2, 0, 1 }, new[] { 1.0, 1.0, 1.0 }, new[] { 0, 1, 2 }, TestName = "Equal shares go from left to right")]
        [TestCase(new[] { 2, 0, 1 }, new[] { 3.0, 1.0, 1.0 }, new[] { 2, 0, 1 }, TestName = "Whoever is owed more keeps the piece")]
        [TestCase(new[] { 1, 0, -1 }, new[] { 1.0, 1.0, 1.0 }, new[] { 0, 1, -1 }, TestName = "The empty-handed stays empty-handed")]
        public void SortEqualShares(int[] given, double[] targets, int[] expected)
        {
            FairShare.SortEqualShares(given, targets);
            Assert.That(given, Is.EqualTo(expected));
        }
    }
}
