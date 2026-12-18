using System.Collections.Generic;
using NUnit.Framework;
using SliceALot.Core;
using UnityEngine;

namespace SliceALot.Tests
{
    public class KnifeStrokeTests
    {
        const float Radius = 0.15f;

        static bool InDisc(Vector2 p) => p.magnitude <= Radius;

        static KnifeStroke From(float x, float y) => new(new Vector2(x, y), 0.1f, InDisc);

        [Test]
        public void FastSwipeAcrossCutsEvenWithoutPointInside()
        {
            KnifeStroke stroke = From(-0.3f, 0);
            Assert.That(stroke.MoveTo(new Vector2(0.3f, 0), out List<Vector2> cut), Is.True);
            Assert.That(InDisc(cut[0]), Is.False);
            Assert.That(InDisc(cut[^1]), Is.False);
            Assert.That(cut[0].x, Is.LessThan(0));
            Assert.That(cut[^1].x, Is.GreaterThan(0));
        }

        [Test]
        public void NoCutWhileKnifeIsInside()
        {
            KnifeStroke stroke = From(-0.3f, 0);
            Assert.That(stroke.MoveTo(Vector2.zero, out _), Is.False);
            Assert.That(stroke.MoveTo(new Vector2(0, 0.3f), out _), Is.True);
        }

        [Test]
        public void StrokeStartedInsideMustEnterAgain()
        {
            KnifeStroke stroke = From(0, 0);
            Assert.That(stroke.MoveTo(new Vector2(0.3f, 0), out _), Is.False);
            Assert.That(stroke.MoveTo(new Vector2(-0.3f, 0), out _), Is.True);
        }

        [Test]
        public void StrokePastTheCheeseCutsNothing()
        {
            Assert.That(From(-0.3f, 0.2f).MoveTo(new Vector2(0.3f, 0.2f), out _), Is.False);
        }

        [Test]
        public void CurveKeepsItsShape()
        {
            // An arc with a radius of 0.3: smoothing must not flatten it noticeably.
            KnifeStroke stroke = From(-0.3f, 0);
            List<Vector2> cut = null;
            for (int i = 1; i <= 60 && cut == null; i++)
            {
                float angle = Mathf.PI * (1f - i / 60f);
                stroke.MoveTo(new Vector2(0.3f * Mathf.Cos(angle), 0.3f * Mathf.Sin(angle) - 0.25f), out cut);
            }
            Assert.That(cut, Is.Not.Null);
            foreach (Vector2 p in cut)
                Assert.That((p + new Vector2(0, 0.25f)).magnitude, Is.EqualTo(0.3f).Within(0.003f));
        }

        [Test]
        public void TailOutsideIsShortAndCountsWhatItLost()
        {
            KnifeStroke stroke = From(-2f, 0.3f);
            stroke.MoveTo(new Vector2(0, 0.3f), out _);
            List<Vector2> trail = stroke.Trail();
            float length = trail[^1].x - trail[0].x;
            Assert.That(length, Is.EqualTo(0.1f).Within(2 * KnifeStroke.Step));
            Assert.That(length + stroke.TrimmedLength, Is.EqualTo(2f).Within(2 * KnifeStroke.Step));
        }

        [Test]
        public void LoopsAreRemoved()
        {
            var line = new List<Vector2> { new(0, 0), new(2, 0), new(2, 1), new(1, 1), new(1, -1) };
            KnifeStroke.RemoveLoops(line);
            Assert.That(line, Is.EqualTo(new List<Vector2> { new(0, 0), new(1, 0), new(1, -1) }));
        }

        [Test]
        public void SilhouetteMatchesTheBall()
        {
            var ball = new CheeseShape { subdivisions = 5, flattening = 1f, volume = 4f / 3f * Mathf.PI };
            Solid solid = CheeseGenerator.Create(1, ball);
            var silhouette = new Silhouette(solid, new Viewpoint(Vector3.back * 8f, Quaternion.identity));
            // The tangent from a point at distance 8 to a ball of radius 1.
            float edge = 1f / Mathf.Sqrt(63f);
            for (int i = 0; i < 360; i++)
            {
                var direction = new Vector2(Mathf.Cos(i * Mathf.Deg2Rad), Mathf.Sin(i * Mathf.Deg2Rad));
                Assert.That(silhouette.Contains(direction * (edge * 0.99f)), Is.True, $"{i}°");
                Assert.That(silhouette.Contains(direction * (edge * 1.01f)), Is.False, $"{i}°");
                Assert.That(silhouette.Contains(direction * (edge * i / 365f)), Is.True, $"{i}°");
            }
        }
    }
}
