using System;
using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// The knife trail in view coordinates. A cut is ready when the knife has entered the silhouette
    /// from outside and left it on the other side. While the knife is outside, only a short tail remains.
    /// </summary>
    public sealed class KnifeStroke
    {
        /// <summary>Distance between trail points.</summary>
        public const float Step = 0.003f;

        // Smoothing hides a shaky hand and the corners between frames of a fast swipe.
        const int SmoothingPasses = 40;
        // Every third point is enough for the cut: the cheese mesh is coarser anyway.
        const int CutStride = 3;

        readonly Func<Vector2, bool> _inside;
        readonly int _tailCount;
        readonly List<Vector2> _points = new();
        bool _wasInside;
        // First point inside the silhouette; below zero until the knife has entered from outside.
        int _entry = -1;

        public KnifeStroke(Vector2 start, float tailLength, Func<Vector2, bool> inside)
        {
            _inside = inside;
            _tailCount = Mathf.Max(2, Mathf.CeilToInt(tailLength / Step));
            _points.Add(start);
            _wasInside = inside(start);
        }

        /// <summary>Length of the tail that has already gone: it keeps the dashes in place.</summary>
        public float TrimmedLength { get; private set; }

        /// <summary>The smoothed trail: the same one on the screen and for the cut.</summary>
        public List<Vector2> Trail()
        {
            var points = new List<Vector2>(_points);
            for (int pass = 0; pass < SmoothingPasses; pass++)
            {
                Vector2 previous = points[0];
                for (int i = 1; i + 1 < points.Count; i++)
                {
                    Vector2 current = points[i];
                    points[i] = (previous + 2f * current + points[i + 1]) * 0.25f;
                    previous = current;
                }
            }
            return points;
        }

        /// <summary>
        /// Moves the knife to a point in equal steps. Once the whole silhouette has been crossed, stops and
        /// returns the cutting line; both its ends are outside. Call again to keep moving.
        /// </summary>
        public bool MoveTo(Vector2 target, out List<Vector2> cut)
        {
            cut = null;
            while (true)
            {
                Vector2 last = _points[^1], way = target - last;
                float distance = way.magnitude;
                if (distance < Step) return false;

                Vector2 point = last + way * (Step / distance);
                bool inside = _inside(point);
                _points.Add(point);
                if (inside && !_wasInside) _entry = _points.Count - 1;
                bool crossed = !inside && _wasInside && _entry >= 0;
                _wasInside = inside;
                if (crossed)
                {
                    cut = CutLine();
                    _entry = -1;
                }
                Trim();
                if (crossed) return true;
            }
        }

        List<Vector2> CutLine()
        {
            List<Vector2> trail = Trail();
            // The end points are taken without smoothing: they are certain to be outside.
            var line = new List<Vector2> { _points[_entry - 1] };
            for (int i = _entry; i + 1 < trail.Count; i += CutStride) line.Add(trail[i]);
            line.Add(_points[^1]);
            RemoveLoops(line);
            return line;
        }

        void Trim()
        {
            int extra = _points.Count - _tailCount;
            if (_entry >= 0 || extra <= 0) return;
            _points.RemoveRange(0, extra);
            TrimmedLength += extra * Step;
        }

        /// <summary>A line that crosses itself would cut out a plug. Loops are dropped.</summary>
        public static void RemoveLoops(List<Vector2> line)
        {
            for (int i = 0; i + 3 < line.Count; i++)
                for (int j = line.Count - 2; j >= i + 2; j--)
                {
                    Vector2 a = line[i], b = line[i + 1], c = line[j], d = line[j + 1];
                    double sc = Plane2D.Side(a, b, c), sd = Plane2D.Side(a, b, d);
                    if (sc > 0 == sd > 0 || Plane2D.Side(c, d, a) > 0 == Plane2D.Side(c, d, b) > 0) continue;
                    Vector2 crossing = Vector2.Lerp(c, d, (float)(sc / (sc - sd)));
                    line.RemoveRange(i + 1, j - i);
                    line.Insert(i + 1, crossing);
                    break;
                }
        }
    }
}
