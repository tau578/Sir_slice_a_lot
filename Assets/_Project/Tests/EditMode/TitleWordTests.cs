using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SliceALot.Core;
using UnityEngine;

namespace SliceALot.Tests
{
    public class TitleWordTests
    {
        const string Russian = "ПОРОВНУ", English = "FAIR SHARE";
        const float Widest = 6.3f, Largest = 1.3f;
        static readonly Viewpoint Front = new(Vector3.back * 9f, new Quaternion(0f, 0f, 0f, 1f));

        [TestCase(Russian, 7)]
        [TestCase(English, 9)]
        public void EveryLetterIsAClosedPart(string text, int letters)
        {
            TitleWord word = TitleWord.Create(text, Widest, Largest);
            SolidSlicerTests.AssertWatertight(word.Solid, 0);
            Assert.That(word.Solid.SplitConnected(), Has.Count.EqualTo(letters));
            Bounds bounds = word.Solid.Bounds();
            Assert.That(bounds.size.x, Is.LessThanOrEqualTo(Widest * 1.02f));
            Assert.That(Mathf.Abs(bounds.center.x), Is.LessThan(0.1f));
        }

        [TestCase(Russian)]
        [TestCase(English)]
        public void SlantedLineDividesTheWordInTwo(string text)
        {
            TitleWord word = TitleWord.Create(text, Widest, Largest);
            var carving = new Carving(word.Solid);
            // Down and to the right: the beginning of the word is on the right hand of the knife.
            Assert.That(carving.Cut(Front, Line(-0.02f, 0.03f), 0.02), Is.True);
            double left = 0, all = 0;
            foreach (Solid piece in carving.Pieces)
            {
                SolidSlicerTests.AssertWatertight(piece, 0);
                double volume = piece.Volume();
                all += volume;
                if (carving.IsLeft(piece)) left += volume;
                float middle = piece.Centroid().x;
                if (Mathf.Abs(middle) > 1f) Assert.That(carving.IsLeft(piece), Is.EqualTo(middle > 0f));
            }
            Assert.That(all / word.Solid.Volume(), Is.EqualTo(1).Within(2e-3));
            Assert.That(left / all, Is.EqualTo(0.5).Within(0.15));
        }

        [Test]
        public void LineBetweenLettersDividesTheWordWithoutCuttingThem()
        {
            TitleWord word = TitleWord.Create(English, Widest, Largest);
            List<Solid> letters = word.Solid.SplitConnected();
            // The space between the two words.
            float gap = (letters[3].Bounds().max.x + letters[4].Bounds().min.x) * 0.5f / 9f;
            List<Solid> left = new(), right = new();
            SolidSlicer.Cut(word.Solid, Front, Line(gap, gap), left, right);
            Assert.That(right, Has.Count.EqualTo(4));
            Assert.That(left, Has.Count.EqualTo(5));
        }

        [Test]
        public void LineBesideTheWordCutsNothing()
        {
            List<Solid> left = new(), right = new();
            SolidSlicer.Cut(TitleWord.Create(Russian, Widest, Largest).Solid, Front, Line(0.6f, 0.6f), left, right);
            Assert.That(left.Concat(right), Is.Empty);
        }

        [Test]
        public void FleshIsInsideAndRindOutside()
        {
            TitleWord word = TitleWord.Create(Russian, Widest, Largest);
            int shallow = 0;
            foreach (Vector3 p in word.Solid.Positions)
            {
                float depth = word.Depth(p);
                // The deepest place is the middle of the thickest stroke.
                Assert.That(depth, Is.InRange(-0.03f, 0.25f));
                if (Mathf.Abs(depth) < 0.03f) shallow++;
            }
            // Only the walls of the eyes are deeper.
            Assert.That(shallow / (float)word.Solid.Positions.Count, Is.GreaterThan(0.6f));
        }

        [Test]
        public void OutlineHoldsTheWholeWord()
        {
            TitleWord word = TitleWord.Create(English, Widest, Largest);
            SolidSlicerTests.AssertWatertight(word.Outline, 0);
            Assert.That(word.Outline.Volume(), Is.GreaterThan(word.Solid.Volume()));
            var silhouette = new Silhouette(word.Outline, Front);
            foreach (Vector3 p in word.Solid.Positions) Assert.That(silhouette.Contains(Front.Project(p, out _)), Is.True);
        }

        static Vector2[] Line(float top, float bottom)
        {
            var line = new Vector2[41];
            for (int i = 0; i < line.Length; i++) line[i] = Vector2.Lerp(new Vector2(top, 0.2f), new Vector2(bottom, -0.2f), i / 40f);
            return line;
        }
    }
}
