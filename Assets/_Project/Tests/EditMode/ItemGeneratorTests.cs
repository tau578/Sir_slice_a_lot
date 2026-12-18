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
        public void ItemFitsTheFrame([Values(ItemKind.Blanket, ItemKind.Nugget, ItemKind.Island, ItemKind.Galaxy, ItemKind.Moon)] ItemKind kind)
        {
            float farthest = 0f;
            foreach (Vector3 p in ItemGenerator.Create(kind, 1).Positions) farthest = Mathf.Max(farthest, p.magnitude);
            Assert.That(farthest, Is.LessThanOrEqualTo(ItemGenerator.Radius + 1e-3f));
        }

        // The ship had gaps between the masts and the hull: the knife came out into one and the cut was over.
        [Test]
        public void SwipeAcrossTheNuggetMeetsNoGap([Values(1, 2, 3, 4, 5, 6)] int seed)
        {
            var random = new System.Random(seed);
            Solid nugget = ItemGenerator.Create(ItemKind.Nugget, seed);
            for (int side = 0; side < 4; side++)
            {
                Quaternion turn = Quaternion.Euler(random.Next(-90, 90), random.Next(360), 0f);
                var silhouette = new Silhouette(nugget, new Viewpoint(turn * Vector3.back * 8f, turn));
                for (int angle = 0; angle < 180; angle += 15)
                {
                    Vector2 along = new(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
                    int entries = 0;
                    bool wasInside = false;
                    for (float x = -0.4f; x < 0.4f; x += KnifeStroke.Step)
                    {
                        bool inside = silhouette.Contains(along * x);
                        if (inside && !wasInside) entries++;
                        wasInside = inside;
                    }
                    Assert.That(entries, Is.EqualTo(1), $"side {side}, angle {angle}");
                }
            }
        }

        [Test]
        public void SameSeedGivesSameItem([Values] ItemKind kind)
        {
            Assert.That(ItemGenerator.Create(kind, 5).Positions, Is.EqualTo(ItemGenerator.Create(kind, 5).Positions));
        }
    }
}
