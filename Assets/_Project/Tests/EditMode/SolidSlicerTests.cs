using System.Collections.Generic;
using NUnit.Framework;
using SliceALot.Core;
using UnityEngine;

namespace SliceALot.Tests
{
    public class SolidSlicerTests
    {
        static readonly CheeseShape Shape = CheeseShape.Default;

        [Test]
        public void HalvesOfSymmetricBallAreEqual()
        {
            var ball = new CheeseShape { subdivisions = 5, flattening = 1f, volume = 4.2f };
            Solid solid = CheeseGenerator.Create(1, ball);
            (List<Solid> front, List<Solid> back) = Cut(solid, Vector3.zero, Vector3.right);
            Assert.That(front, Has.Count.EqualTo(1));
            Assert.That(back, Has.Count.EqualTo(1));
            Assert.That(front[0].Volume() / solid.Volume(), Is.EqualTo(0.5).Within(1e-3));
        }

        [Test]
        public void BallCapVolumeMatchesFormula()
        {
            var ball = new CheeseShape { subdivisions = 6, flattening = 1f, volume = 4f / 3f * Mathf.PI };
            Solid solid = CheeseGenerator.Create(1, ball);
            (List<Solid> front, _) = Cut(solid, new Vector3(0, 0.5f, 0), Vector3.up);
            double h = 0.5, expected = System.Math.PI * h * h * (3 - h) / 3;
            Assert.That(front[0].Volume(), Is.EqualTo(expected).Within(expected * 0.005));
        }

        [Test]
        public void RandomCutsKeepVolumeAndStayWatertight()
        {
            var random = new System.Random(7);
            for (int seed = 0; seed < 40; seed++)
            {
                Solid solid = CheeseGenerator.Create(seed, Shape);
                Vector3 normal = RandomDirection(random);
                Vector3 point = RandomDirection(random) * ((float)random.NextDouble() * 0.3f);
                (List<Solid> front, List<Solid> back) = Cut(solid, point, normal);
                Assert.That(front, Is.Not.Empty);
                Assert.That(back, Is.Not.Empty);
                double sum = 0;
                foreach (Solid piece in Join(front, back))
                {
                    AssertWatertight(piece, seed);
                    sum += piece.Volume();
                }
                Assert.That(sum, Is.EqualTo(solid.Volume()).Within(1e-4), $"shape {seed}");
            }
        }

        [Test]
        public void PiecesCanBeCutAgain()
        {
            for (int seed = 0; seed < 10; seed++)
            {
                Solid solid = CheeseGenerator.Create(seed, Shape);
                var pieces = new List<Solid> { solid };
                foreach (Vector3 normal in new[] { Vector3.right, Vector3.forward, Vector3.up })
                {
                    var after = new List<Solid>();
                    foreach (Solid piece in pieces)
                    {
                        (List<Solid> front, List<Solid> back) = Cut(piece, Vector3.zero, normal);
                        List<Solid> cut = Join(front, back);
                        if (cut.Count == 0) after.Add(piece);
                        else after.AddRange(cut);
                    }
                    pieces = after;
                }
                double sum = 0;
                foreach (Solid piece in pieces)
                {
                    AssertWatertight(piece, seed);
                    sum += piece.Volume();
                }
                Assert.That(pieces.Count, Is.GreaterThanOrEqualTo(8));
                Assert.That(sum, Is.EqualTo(solid.Volume()).Within(1e-4), $"shape {seed}");
            }
        }

        [Test]
        public void ConcaveSolidFallsIntoThreePieces()
        {
            // A horseshoe: a cut across the legs gives the back and two separate legs.
            Solid solid = Extrude(new[]
            {
                new Vector2(0, 0), new Vector2(3, 0), new Vector2(3, 3), new Vector2(2, 3),
                new Vector2(2, 1), new Vector2(1, 1), new Vector2(1, 3), new Vector2(0, 3)
            });
            (List<Solid> front, List<Solid> back) = Cut(solid, new Vector3(0, 2, 0), Vector3.up);
            Assert.That(front, Has.Count.EqualTo(2));
            Assert.That(back, Has.Count.EqualTo(1));
            Assert.That(front[0].Volume(), Is.EqualTo(1).Within(1e-4));
            Assert.That(back[0].Volume(), Is.EqualTo(5).Within(1e-4));
        }

        [Test]
        public void PlaneOutsideCutsNothing()
        {
            (List<Solid> front, List<Solid> back) = Cut(CheeseGenerator.Create(3, Shape), Vector3.up * 10, Vector3.up);
            Assert.That(front, Is.Empty);
            Assert.That(back, Is.Empty);
        }

        [Test]
        public void CapWithHoleCoversRingOnly()
        {
            var points = new[]
            {
                new Vector2(0, 0), new Vector2(4, 0), new Vector2(4, 4), new Vector2(0, 4),
                new Vector2(1, 1), new Vector2(1, 3), new Vector2(3, 3), new Vector2(3, 1)
            };
            List<int> triangles = PolygonTriangulator.Triangulate(points,
                new List<List<int>> { new() { 0, 1, 2, 3 }, new() { 4, 5, 6, 7 } });
            double area = 0;
            for (int i = 0; i < triangles.Count; i += 3)
            {
                double part = PolygonTriangulator.SignedArea(points, triangles.GetRange(i, 3));
                Assert.That(part, Is.GreaterThanOrEqualTo(0));
                area += part;
            }
            Assert.That(area, Is.EqualTo(12).Within(1e-6));
        }

        [Test]
        public void ParabolaCutsExactVolume()
        {
            // The eye is far away, so the rays are almost parallel. Under the arc y = 0.5 − x² in a 2×2×2 cube
            // there remains 2 · ∫(1.5 − x²)dx = 2 · (3 − 2/3).
            Solid cube = Subdivide(Extrude(new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) }), 5);
            for (int i = 0; i < cube.Positions.Count; i++)
            {
                Vector3 p = cube.Positions[i];
                cube.Positions[i] = new Vector3(p.x, p.y, p.z * 2f - 1f);
            }
            const float distance = 400f;
            var viewpoint = new Viewpoint(Vector3.back * distance, Quaternion.identity);
            var line = new Vector2[61];
            for (int i = 0; i < line.Length; i++)
            {
                float x = -1.5f + i * 0.05f;
                line[i] = new Vector2(x, 0.5f - x * x) / distance;
            }
            (List<Solid> above, List<Solid> below) = Cut(cube, viewpoint, line);
            Assert.That(below, Has.Count.EqualTo(1));
            AssertWatertight(below[0], 0);
            double expected = 2 * (3 - 2.0 / 3), sum = below[0].Volume();
            Assert.That(below[0].Volume(), Is.EqualTo(expected).Within(expected * 0.01));
            foreach (Solid piece in above)
            {
                AssertWatertight(piece, 0);
                sum += piece.Volume();
            }
            Assert.That(sum, Is.EqualTo(8).Within(1e-3));
        }

        [Test]
        public void RandomCurvesKeepVolumeAndStayWatertight()
        {
            var random = new System.Random(11);
            for (int seed = 0; seed < 40; seed++)
            {
                Solid solid = CheeseGenerator.Create(seed, Shape);
                Vector3 forward = RandomDirection(random);
                var viewpoint = new Viewpoint(forward * -8f, Quaternion.LookRotation(forward));
                float bend = (float)random.NextDouble() * 0.16f - 0.08f, waves = 4f + (float)random.NextDouble() * 12f;
                var line = new Vector2[80];
                for (int i = 0; i < line.Length; i++)
                {
                    float x = -0.4f + 0.8f * i / (line.Length - 1);
                    line[i] = new Vector2(x, bend * Mathf.Sin(x * waves + seed));
                }
                (List<Solid> left, List<Solid> right) = Cut(solid, viewpoint, line);
                Assert.That(left, Is.Not.Empty, $"shape {seed}");
                Assert.That(right, Is.Not.Empty, $"shape {seed}");
                double sum = 0;
                foreach (Solid piece in Join(left, right))
                {
                    AssertWatertight(piece, seed);
                    Assert.That(piece.Volume(), Is.GreaterThan(0), $"shape {seed}");
                    Assert.That(piece.TriangleCount, Is.LessThan(solid.TriangleCount + 4000), $"the cut is too finely divided, shape {seed}");
                    sum += piece.Volume();
                }
                Assert.That(sum, Is.EqualTo(solid.Volume()).Within(1e-4), $"shape {seed}");
            }
        }

        [Test]
        public void CurvedPieceCanBeCutAcross()
        {
            var front = new Viewpoint(Vector3.back * 8f, Quaternion.identity);
            var side = new Viewpoint(Vector3.left * 8f, Quaternion.LookRotation(Vector3.right));
            var arc = new Vector2[60];
            for (int i = 0; i < arc.Length; i++)
            {
                float x = -0.4f + 0.8f * i / (arc.Length - 1);
                arc[i] = new Vector2(x, 0.06f - 2f * x * x);
            }
            for (int seed = 0; seed < 10; seed++)
            {
                Solid solid = CheeseGenerator.Create(seed, Shape);
                double sum = 0;
                (List<Solid> left, List<Solid> right) = Cut(solid, front, arc);
                foreach (Solid half in Join(left, right))
                {
                    (List<Solid> a, List<Solid> b) = Cut(half, side, arc);
                    List<Solid> parts = Join(a, b);
                    if (parts.Count == 0) parts.Add(half);
                    foreach (Solid part in parts)
                    {
                        AssertWatertight(part, seed);
                        sum += part.Volume();
                    }
                }
                Assert.That(sum, Is.EqualTo(solid.Volume()).Within(1e-4), $"shape {seed}");
            }
        }

        [Test]
        public void LineThatStopsInsideCutsNothing()
        {
            var viewpoint = new Viewpoint(Vector3.back * 8f, Quaternion.identity);
            (List<Solid> left, List<Solid> right) = Cut(CheeseGenerator.Create(3, Shape), viewpoint, new Vector2(-1, 0), Vector2.zero);
            Assert.That(left, Is.Empty);
            Assert.That(right, Is.Empty);
        }

        [Test]
        public void SameSeedGivesSameCheese()
        {
            Assert.That(CheeseGenerator.Create(5, Shape).Positions, Is.EqualTo(CheeseGenerator.Create(5, Shape).Positions));
        }

        // Each edge of a closed solid appears exactly once in each direction.
        internal static void AssertWatertight(Solid solid, int seed)
        {
            var edges = new HashSet<(int, int)>();
            bool doubled = false, open = false;
            for (int i = 0; i < solid.Triangles.Count; i += 3)
                for (int k = 0; k < 3; k++)
                    doubled |= !edges.Add((solid.Triangles[i + k], solid.Triangles[i + (k + 1) % 3]));
            foreach ((int a, int b) in edges) open |= !edges.Contains((b, a));
            Assert.That(doubled, Is.False, $"doubled edge, shape {seed}");
            Assert.That(open, Is.False, $"hole, shape {seed}");
        }

        static (List<Solid>, List<Solid>) Cut(Solid solid, Vector3 point, Vector3 normal)
        {
            // A straight line across the whole view is a plane through the eye; the normal's side is to its left.
            Vector3 forward = Vector3.Cross(normal, Mathf.Abs(normal.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            var viewpoint = new Viewpoint(point - forward * 20f, Quaternion.LookRotation(forward, normal));
            return Cut(solid, viewpoint, new Vector2(-1, 0), new Vector2(1, 0));
        }

        static (List<Solid>, List<Solid>) Cut(Solid solid, Viewpoint viewpoint, params Vector2[] line)
        {
            List<Solid> left = new(), right = new();
            SolidSlicer.Cut(solid, viewpoint, line, left, right);
            return (left, right);
        }

        static List<Solid> Join(List<Solid> a, List<Solid> b)
        {
            var all = new List<Solid>(a);
            all.AddRange(b);
            return all;
        }

        // Splits each triangle into four: a curve fits accurately only on a fine mesh.
        static Solid Subdivide(Solid source, int levels)
        {
            for (int level = 0; level < levels; level++)
            {
                var finer = new Solid();
                foreach (Vector3 p in source.Positions) finer.AddVertex(p, Vector3.up);
                var middles = new Dictionary<(int, int), int>();
                Solid coarse = source;
                int Middle(int a, int b)
                {
                    (int, int) key = a < b ? (a, b) : (b, a);
                    if (!middles.TryGetValue(key, out int index))
                        middles.Add(key, index = finer.AddVertex((coarse.Positions[a] + coarse.Positions[b]) * 0.5f, Vector3.up));
                    return index;
                }
                for (int i = 0; i < coarse.Triangles.Count; i += 3)
                {
                    int a = coarse.Triangles[i], b = coarse.Triangles[i + 1], c = coarse.Triangles[i + 2];
                    int ab = Middle(a, b), bc = Middle(b, c), ca = Middle(c, a);
                    finer.AddTriangle(a, ab, ca, Solid.Rind);
                    finer.AddTriangle(b, bc, ab, Solid.Rind);
                    finer.AddTriangle(c, ca, bc, Solid.Rind);
                    finer.AddTriangle(ab, bc, ca, Solid.Rind);
                }
                source = finer;
            }
            return source;
        }

        static Vector3 RandomDirection(System.Random random)
        {
            double z = random.NextDouble() * 2 - 1, angle = random.NextDouble() * System.Math.PI * 2, r = System.Math.Sqrt(1 - z * z);
            return new Vector3((float)(r * System.Math.Cos(angle)), (float)(r * System.Math.Sin(angle)), (float)z);
        }

        static Solid Extrude(Vector2[] outline)
        {
            var solid = new Solid();
            var loop = new List<int>();
            int n = outline.Length;
            for (int i = 0; i < n; i++) loop.Add(i);
            foreach (Vector2 p in outline) solid.AddVertex(new Vector3(p.x, p.y, 1), Vector3.forward);
            foreach (Vector2 p in outline) solid.AddVertex(new Vector3(p.x, p.y, 0), Vector3.back);
            List<int> cap = PolygonTriangulator.Triangulate(outline, new List<List<int>> { loop });
            for (int i = 0; i < cap.Count; i += 3)
            {
                solid.AddTriangle(cap[i], cap[i + 1], cap[i + 2], Solid.Rind);
                solid.AddTriangle(cap[i] + n, cap[i + 2] + n, cap[i + 1] + n, Solid.Rind);
            }
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                solid.AddTriangle(i, i + n, j + n, Solid.Rind);
                solid.AddTriangle(i, j + n, j, Solid.Rind);
            }
            return solid;
        }
    }
}
