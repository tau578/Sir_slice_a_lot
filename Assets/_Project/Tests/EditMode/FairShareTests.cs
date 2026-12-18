using NUnit.Framework;
using SliceALot.Core;

namespace SliceALot.Tests
{
    public class FairShareTests
    {
        [TestCase(new[] { 52.0, 48.0 }, new[] { 1.0, 1.0 }, 0.02, TestName = "Пример из брифа: 52 на 48")]
        [TestCase(new[] { 1.0, 1.0 }, new[] { 1.0, 1.0 }, 0.0, TestName = "Точно пополам")]
        [TestCase(new[] { 1.0, 2.0 }, new[] { 2.0, 1.0 }, 0.0, TestName = "Большой кусок тому, кому положено больше")]
        [TestCase(new[] { 50.0, 40.0, 10.0 }, new[] { 1.0, 1.0 }, 0.10, TestName = "Лишний кусок считается крошками")]
        [TestCase(new[] { 1.0 }, new[] { 1.0, 1.0 }, 0.5, TestName = "Кусков не хватило")]
        public void Error(double[] volumes, double[] targets, double expected) =>
            Assert.That(FairShare.Error(volumes, targets), Is.EqualTo(expected).Within(1e-9));
    }
}
