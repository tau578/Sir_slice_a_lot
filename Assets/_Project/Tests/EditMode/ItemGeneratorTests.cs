using System.Linq;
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
        public void ItemFitsTheFrame([Values(ItemKind.Blanket, ItemKind.RoundOne, ItemKind.Nugget, ItemKind.Island, ItemKind.Moon)] ItemKind kind)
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

        // His cuts go from head to foot: the lines that make four equal parts lie at about -0.06, 0 and 0.06. Nearer to the edge
        // a line may pass the cheek and the arm with air between them.
        [Test]
        public void SwipeDownTheRoundOneMeetsNoGap([Values(1, 2, 3, 4, 5, 6)] int seed)
        {
            var silhouette = new Silhouette(ItemGenerator.Create(ItemKind.RoundOne, seed), new Viewpoint(Vector3.back * 8f, Quaternion.identity));
            for (float x = -0.08f; x <= 0.08f; x += 0.01f)
            {
                int entries = 0;
                bool wasInside = false;
                for (float y = 0.4f; y > -0.4f; y -= KnifeStroke.Step)
                {
                    bool inside = silhouette.Contains(new Vector2(x, y));
                    if (inside && !wasInside) entries++;
                    wasInside = inside;
                }
                Assert.That(entries, Is.EqualTo(1), $"line at {x}");
            }
        }

        [Test]
        public void EyesOfTheRoundOneLieOnHisSurface([Values(1, 2, 3)] int seed)
        {
            Solid solid = RoundOne.Create(seed);
            (Vector3 centre, float radius)[] eyes = RoundOne.Eyes(seed);
            Assert.That(eyes.Length, Is.EqualTo(2));
            Assert.That(eyes[0].centre.x, Is.LessThan(eyes[1].centre.x));
            foreach ((Vector3 centre, float radius) in eyes)
            {
                Vector3 front = centre + Vector3.back * radius;
                Assert.That(solid.Positions.Min(p => (p - front).magnitude), Is.LessThan(0.1f));
            }
        }

        [Test]
        public void RoundOneHasAFaceTowardsThePlayer([Values(1, 2, 3)] int seed)
        {
            var found = new System.Collections.Generic.HashSet<RoundOne.Part>();
            var parts = RoundOne.Parts(seed);
            foreach (Vector3 p in ItemGenerator.Create(ItemKind.RoundOne, seed).Positions)
            {
                (RoundOne.Part part, RoundOne.Part next, float mix) = parts(p);
                found.Add(part);
                Assert.That(next, Is.Not.EqualTo(part));
                Assert.That(mix, Is.InRange(0f, 0.5f));
                if (part is RoundOne.Part.Eye or RoundOne.Part.Lips or RoundOne.Part.Tooth or RoundOne.Part.Button) Assert.That(p.z, Is.LessThan(0f));
            }
            Assert.That(found, Is.EquivalentTo(System.Enum.GetValues(typeof(RoundOne.Part))));
        }

        [Test]
        public void ButtonsOfTheRoundOneHaveTwoHolesEach([Values(1, 2, 3)] int seed)
        {
            Solid solid = RoundOne.Create(seed);
            var holes = RoundOne.ButtonHoles(seed);
            Assert.That(holes, Has.Count.EqualTo(8));
            foreach ((Vector3 place, Vector3 outward, float radius) in holes)
            {
                Assert.That(outward.z, Is.LessThan(-0.5f));
                Assert.That(radius, Is.GreaterThan(0f));
                Assert.That(solid.Positions.Min(p => (p - place).magnitude), Is.LessThan(0.07f));
            }
        }

        // Four customers, three cuts: cuts that do not cross have to be enough from any side, and a lock of hair must not fall off as a crumb.
        [Test]
        public void ThreeCutsOfTheRoundOneGiveFourPieces([Values(1, 2, 3, 4, 5, 6)] int seed, [Values(0, 20, 45, 90, 135, 170)] int roll)
        {
            var viewpoint = new Viewpoint(Vector3.back * 8f, Quaternion.Euler(0f, 0f, roll));
            var carving = new Carving(ItemGenerator.Create(ItemKind.RoundOne, seed));
            foreach (float x in new[] { -0.07f, 0.001f, 0.07f })
                Assert.That(carving.Cut(viewpoint, new[] { new Vector2(x, -1f), new Vector2(x, 1f) }, 0.02), Is.True);
            Assert.That(carving.Pieces, Has.Count.EqualTo(4));
            Assert.That(carving.CountPieces(0.02), Is.EqualTo(4));
        }

        // The first Moon could turn a bare side to the player.
        [Test]
        public void EverySideOfTheMoonHasDeepCraters([Values(1, 2, 3, 4, 5, 6)] int seed)
        {
            Solid moon = ItemGenerator.Create(ItemKind.Moon, seed);
            float radius = moon.Positions.Max(p => p.magnitude);
            foreach (Vector3 side in new[] { Vector3.back, Vector3.forward, Vector3.left, Vector3.right, Vector3.up, Vector3.down })
            {
                float[] heights = moon.Positions.Where(p => Vector3.Dot(p.normalized, side) > 0.6f).Select(p => p.magnitude / radius).ToArray();
                Assert.That(heights.Count(h => h < 0.9f) / (float)heights.Length, Is.GreaterThan(0.1f), $"craters, {side}");
                // The rims are the highest, the ground between the craters is at 0.94.
                Assert.That(heights.Count(h => h > 0.92f) / (float)heights.Length, Is.GreaterThan(0.2f), $"ground, {side}");
            }
        }

        [Test]
        public void SameSeedGivesSameItem([Values] ItemKind kind)
        {
            Assert.That(ItemGenerator.Create(kind, 5).Positions, Is.EqualTo(ItemGenerator.Create(kind, 5).Positions));
        }
    }
}
