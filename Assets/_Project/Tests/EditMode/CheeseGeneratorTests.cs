using System.Collections.Generic;
using NUnit.Framework;
using SliceALot.Core;
using UnityEngine;

namespace SliceALot.Tests
{
    public class CheeseGeneratorTests
    {
        [Test]
        public void CheesesAreClosedInOnePieceAndOfTheSameVolume([Values] bool even)
        {
            CheeseShape shape = even ? CheeseShape.Even : CheeseShape.Default;
            for (int seed = 0; seed < 40; seed++)
            {
                Solid solid = CheeseGenerator.Create(seed, shape);
                SolidSlicerTests.AssertWatertight(solid, seed);
                Assert.That(solid.SplitConnected(), Has.Count.EqualTo(1), $"shape {seed}");
                Assert.That(solid.Volume(), Is.EqualTo(shape.volume).Within(shape.volume * 1e-3), $"shape {seed}");
                foreach (Vector3 p in solid.Positions)
                    Assert.That(p.magnitude, Is.LessThan(2f), $"shape {seed} does not fit the frame");
            }
        }

        [Test]
        public void EveryNumberGivesItsOwnCheese()
        {
            var sizes = new HashSet<Vector3>();
            for (int seed = 0; seed < 30; seed++) sizes.Add(CheeseGenerator.Create(seed, CheeseShape.Default).Bounds().size);
            Assert.That(sizes, Has.Count.EqualTo(30));
        }

        [Test]
        public void RindIsAtDepthZeroAndNoPointOfTheSurfaceIsOutside()
        {
            Solid solid = CheeseGenerator.Create(4, CheeseShape.Default);
            int rind = 0;
            foreach (Vector3 p in solid.Positions)
            {
                float depth = solid.Body.Depth(p);
                Assert.That(depth, Is.GreaterThan(-0.03f));
                if (depth < 0.03f) rind++;
            }
            // The rest are the sliced sides and the walls of the eyes.
            Assert.That(rind / (float)solid.Positions.Count, Is.InRange(0.3f, 0.95f));
        }

        [Test]
        public void PiecesKnowWhatTheyAreCutFrom()
        {
            var carving = new Carving(CheeseGenerator.Create(4, CheeseShape.Default));
            var front = new Viewpoint(Vector3.back * 8f, Quaternion.identity);
            Assert.That(carving.Cut(front, new[] { new Vector2(0.01f, -0.5f), new Vector2(0.01f, 0.5f) }, 0.02), Is.True);
            foreach (Solid piece in carving.Pieces) Assert.That(piece.Body, Is.SameAs(carving.Whole.Body));
        }

        // The cut is over as soon as the knife comes out: a gap in the silhouette would end it halfway. This is what happened with the ship.
        [Test]
        public void SwipeDoesNotStopHalfwayInAGap()
        {
            const float crumb = 0.08f;
            var random = new System.Random(5);
            for (int seed = 0; seed < 16; seed++)
            {
                Solid solid = CheeseGenerator.Create(seed, CheeseShape.Default);
                Quaternion turn = Quaternion.Euler(random.Next(-90, 90), random.Next(360), 0f);
                var view = new Viewpoint(turn * Vector3.back * 8f, turn);
                var silhouette = new Silhouette(solid, view);
                for (int angle = 0; angle < 180; angle += 20)
                {
                    Vector2 along = new(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
                    Vector2 middle = new Vector2(-along.y, along.x) * ((float)random.NextDouble() * 0.2f - 0.1f);
                    var exits = new List<float>();
                    float last = float.NegativeInfinity;
                    bool wasInside = false;
                    for (float x = -0.45f; x < 0.45f; x += KnifeStroke.Step)
                    {
                        bool inside = silhouette.Contains(middle + along * x);
                        if (wasInside && !inside) exits.Add(x);
                        if (inside) last = x;
                        wasInside = inside;
                    }
                    foreach (float exit in exits)
                    {
                        if (last - exit < crumb) continue;
                        bool cut = new Carving(solid).Cut(view, new[] { middle - along * 0.5f, middle + along * exit }, 0.02);
                        Assert.That(cut, Is.False, $"shape {seed}, angle {angle}");
                    }
                }
            }
        }
    }
}
