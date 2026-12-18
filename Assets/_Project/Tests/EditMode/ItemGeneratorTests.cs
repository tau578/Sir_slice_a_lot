using NUnit.Framework;
using SliceALot.Core;
using UnityEngine;

namespace SliceALot.Tests
{
    public class ItemGeneratorTests
    {
        [Test]
        public void ItemIsOneClosedSolid([Values] ItemKind kind)
        {
            for (int seed = 0; seed < 6; seed++)
            {
                Solid solid = ItemGenerator.Create(kind, seed);
                SolidSlicerTests.AssertWatertight(solid, seed);
                Assert.That(solid.SplitConnected(), Has.Count.EqualTo(1), $"shape {seed}");
                Assert.That(solid.Volume(), Is.GreaterThan(0.5), $"shape {seed}");
                Assert.That(solid.TriangleCount, Is.LessThan(60000), $"shape {seed}");
            }
        }

        [Test]
        public void ItemFitsTheFrame([Values(ItemKind.Blanket, ItemKind.Ship, ItemKind.Island, ItemKind.Galaxy, ItemKind.Moon)] ItemKind kind)
        {
            float farthest = 0f;
            foreach (Vector3 p in ItemGenerator.Create(kind, 1).Positions) farthest = Mathf.Max(farthest, p.magnitude);
            Assert.That(farthest, Is.LessThanOrEqualTo(ItemGenerator.Radius + 1e-3f));
        }

        [Test]
        public void SameSeedGivesSameItem([Values] ItemKind kind)
        {
            Assert.That(ItemGenerator.Create(kind, 5).Positions, Is.EqualTo(ItemGenerator.Create(kind, 5).Positions));
        }
    }
}
