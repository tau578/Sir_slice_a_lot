using System;
using System.Collections.Generic;
using NUnit.Framework;
using SliceALot.Core;
using UnityEngine;

namespace SliceALot.Tests
{
    public class CarvingTests
    {
        const double MinimumShare = 0.02;
        static readonly Viewpoint Front = new(Vector3.back * 8f, Quaternion.identity);

        [Test]
        public void ThreeCutsThroughTheMiddleGiveSixEqualPieces()
        {
            var carving = new Carving(Ball.Create(5, 4.0 / 3 * Math.PI));
            foreach (float angle in new[] { 0f, 60f, 120f }) Assert.That(carving.Cut(Front, Line(angle, 0f), MinimumShare), Is.True);
            Assert.That(carving.Pieces, Has.Count.EqualTo(6));
            foreach (Solid piece in carving.Pieces)
                Assert.That(piece.Volume() / carving.Whole.Volume(), Is.EqualTo(1.0 / 6).Within(2e-3));
        }

        [Test]
        public void LinesThatDoNotMeetGiveAnExtraPiece()
        {
            var carving = new Carving(Ball.Create(5, 4.0 / 3 * Math.PI));
            foreach (float angle in new[] { 0f, 60f, 120f }) carving.Cut(Front, Line(angle, 0.03f), MinimumShare);
            Assert.That(carving.Pieces, Has.Count.EqualTo(7));
        }

        [Test]
        public void PieceAsideOfTheLineStaysTheSame()
        {
            var carving = new Carving(Ball.Create(5, 4.0 / 3 * Math.PI));
            carving.Cut(Front, Line(90f, 0f), MinimumShare);
            carving.Cut(Front, Line(90f, 0.06f), MinimumShare);
            Solid[] before = { carving.Pieces[0], carving.Pieces[1], carving.Pieces[2] };
            Assert.That(carving.Cut(Front, Line(90f, -0.06f), MinimumShare), Is.True);
            Assert.That(carving.Pieces, Has.Count.EqualTo(4));
            int kept = 0;
            foreach (Solid piece in carving.Pieces) kept += Array.IndexOf(before, piece) >= 0 ? 1 : 0;
            Assert.That(kept, Is.EqualTo(2));
        }

        [Test]
        public void GrazeAndRepeatedLineChangeNothing()
        {
            var carving = new Carving(Ball.Create(5, 4.0 / 3 * Math.PI));
            Assert.That(carving.Cut(Front, Line(0f, 0.118f), MinimumShare), Is.False);
            Assert.That(carving.Pieces, Is.EqualTo(new[] { carving.Whole }));
            Assert.That(carving.Cut(Front, Line(0f, 0f), MinimumShare), Is.True);
            Assert.That(carving.Cut(Front, Line(0f, 0f), MinimumShare), Is.False);
            Assert.That(carving.Pieces, Has.Count.EqualTo(2));
        }

        [Test]
        public void TwoCutsGiveFourPiecesOnlyIfTheyCross()
        {
            var crossing = new Carving(Ball.Create(5, 4.0 / 3 * Math.PI));
            crossing.Cut(Front, Line(0f, 0f), MinimumShare);
            crossing.Cut(Front, Line(90f, 0f), MinimumShare);
            Assert.That(crossing.CountPieces(MinimumShare), Is.EqualTo(4));

            var apart = new Carving(Ball.Create(5, 4.0 / 3 * Math.PI));
            Assert.That(apart.CountPieces(MinimumShare), Is.EqualTo(1));
            apart.Cut(Front, Line(0f, 0.04f), MinimumShare);
            apart.Cut(Front, Line(0f, -0.04f), MinimumShare);
            Assert.That(apart.CountPieces(MinimumShare), Is.EqualTo(3));
            apart.Cut(Front, Line(0f, 0f), MinimumShare);
            Assert.That(apart.CountPieces(MinimumShare), Is.EqualTo(4));
        }

        [Test]
        public void CrumbsDoNotCountAsPieces()
        {
            var carving = new Carving(Ball.Create(5, 4.0 / 3 * Math.PI));
            carving.Cut(Front, Line(0f, 0f), MinimumShare);
            // Takes 3% off the side: half of it from each piece, so each bit is under 2%.
            Assert.That(carving.Cut(Front, Line(90f, 0.1f), MinimumShare), Is.True);
            Assert.That(carving.Pieces, Has.Count.EqualTo(4));
            Assert.That(carving.CountPieces(MinimumShare), Is.EqualTo(2));
        }

        [Test]
        public void EveryItemSurvivesThreeCurvedCutsFromDifferentSides([Values] ItemKind kind)
        {
            var random = new System.Random(3);
            for (int seed = 0; seed < 4; seed++)
            {
                var carving = new Carving(ItemGenerator.Create(kind, seed));
                for (int cut = 0; cut < 3; cut++)
                {
                    Quaternion turn = Quaternion.Euler(random.Next(360), random.Next(360), random.Next(360));
                    var view = new Viewpoint(turn * Vector3.back * 8f, turn);
                    float bend = (float)random.NextDouble() * 0.1f - 0.05f;
                    var line = new List<Vector2>();
                    for (int i = 0; i <= 60; i++)
                    {
                        float x = i / 60f * 2f - 1f;
                        line.Add(new Vector2(x * 0.4f, bend * Mathf.Cos(x * 5f)));
                    }
                    Assert.That(carving.Cut(view, line, MinimumShare), Is.True, $"shape {seed}, cut {cut}");
                }
                double sum = 0;
                foreach (Solid piece in carving.Pieces)
                {
                    SolidSlicerTests.AssertWatertight(piece, seed);
                    sum += piece.Volume();
                }
                // Specks are thrown away, so a tiny part may be missing.
                Assert.That(sum / carving.Whole.Volume(), Is.EqualTo(1).Within(2e-3), $"shape {seed}");
                Assert.That(carving.Pieces.Count, Is.GreaterThanOrEqualTo(4), $"shape {seed}");
            }
        }

        // A straight line at an angle to the horizon, shifted sideways. The ball's edge is at 0.126.
        static Vector2[] Line(float degrees, float shift)
        {
            float angle = degrees * Mathf.Deg2Rad;
            var along = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 middle = new Vector2(-along.y, along.x) * shift;
            return new[] { middle - along * 0.5f, middle + along * 0.5f };
        }
    }
}
