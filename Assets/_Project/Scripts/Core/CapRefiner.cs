using System;
using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// Places points inside the cut on an even grid so that it can bend along with the line.
    /// The triangles are kept Delaunay. The rim of the cut does not change: it is shared with the rind.
    /// </summary>
    sealed class CapRefiner
    {
        const int WalkLimit = 200;

        readonly List<Vector2> _points;
        readonly List<int> _triangles;
        readonly Dictionary<int, int> _next;
        // Directed edge → start of its triangle in the list.
        readonly Dictionary<long, int> _owner = new();
        readonly Stack<(int a, int b)> _queue = new();
        int _last;

        CapRefiner(List<Vector2> points, List<int> triangles, Dictionary<int, int> next)
        {
            _points = points;
            _triangles = triangles;
            _next = next;
        }

        /// <param name="points">New points are appended here.</param>
        /// <param name="triangles">Changed in place.</param>
        /// <param name="next">The rim: which point follows which.</param>
        public static void Refine(List<Vector2> points, List<int> triangles, Dictionary<int, int> next, float spacing)
        {
            var refiner = new CapRefiner(points, triangles, next);
            for (int i = 0; i < triangles.Count; i += 3)
                refiner.Set(i, triangles[i], triangles[i + 1], triangles[i + 2]);
            refiner.Flip();
            refiner.AddGrid(spacing);
        }

        void AddGrid(float spacing)
        {
            float low = float.PositiveInfinity, high = float.NegativeInfinity;
            foreach (Vector2 p in _points)
            {
                low = Mathf.Min(low, p.y);
                high = Mathf.Max(high, p.y);
            }

            // Points only between the rims of the cut.
            var grid = new List<Vector2>();
            var borders = new List<float>();
            bool shifted = false;
            for (float y = low + spacing * 0.5f; y < high; y += spacing * 0.866f, shifted = !shifted)
            {
                borders.Clear();
                foreach (KeyValuePair<int, int> edge in _next)
                {
                    Vector2 a = _points[edge.Key], b = _points[edge.Value];
                    if (a.y > y != b.y > y) borders.Add(a.x + (b.x - a.x) * (y - a.y) / (b.y - a.y));
                }
                borders.Sort();
                for (int i = 0; i + 1 < borders.Count; i += 2)
                {
                    float offset = shifted ? spacing * 0.5f : 0f;
                    for (float x = Mathf.Ceil((borders[i] - offset) / spacing) * spacing + offset; x < borders[i + 1]; x += spacing)
                        grid.Add(new Vector2(x, y));
                }
            }

            // The order is random but always the same. Added row by row, each point would rebuild
            // the fan up to the far rim, and the cut would stall noticeably.
            var random = new System.Random(1);
            for (int i = grid.Count - 1; i >= 0; i--)
            {
                int j = random.Next(i + 1);
                (grid[i], grid[j]) = (grid[j], grid[i]);
                Insert(grid[i], spacing * 0.5f);
            }
        }

        void Insert(Vector2 p, float clearance)
        {
            int i = Locate(p);
            if (i < 0) return;
            _last = i;
            int a = _triangles[i], b = _triangles[i + 1], c = _triangles[i + 2];
            float near = Mathf.Min((_points[a] - p).sqrMagnitude, Mathf.Min((_points[b] - p).sqrMagnitude, (_points[c] - p).sqrMagnitude));
            if (near < clearance * clearance) return;

            int added = _points.Count;
            _points.Add(p);
            int more = _triangles.Count;
            for (int k = 0; k < 6; k++) _triangles.Add(0);
            Set(i, a, b, added);
            Set(more, b, c, added);
            Set(more + 3, c, a, added);
            Flip();
        }

        /// <summary>The triangle containing the point, or -1. Walks to neighbours from the last one found.</summary>
        int Locate(Vector2 p)
        {
            int current = _last;
            for (int step = 0; step < WalkLimit; step++)
            {
                int exit = Outside(current, p);
                if (exit < 0) return current;
                int a = _triangles[current + exit], b = _triangles[current + (exit + 1) % 3];
                // Hit the rim: the cut is concave, so there is no straight way there.
                if (!_owner.TryGetValue(Key(b, a), out current)) break;
            }
            for (int i = 0; i < _triangles.Count; i += 3)
                if (Outside(i, p) < 0) return i;
            return -1;
        }

        /// <summary>
        /// The edge the point lies beyond, or -1 if it is inside. A point exactly on an edge is inside too:
        /// otherwise the search would go back and forth between two neighbours.
        /// </summary>
        int Outside(int start, Vector2 p)
        {
            for (int k = 0; k < 3; k++)
                if (Plane2D.Side(_points[_triangles[start + k]], _points[_triangles[start + (k + 1) % 3]], p) < 0) return k;
            return -1;
        }

        void Flip()
        {
            for (int limit = _triangles.Count * 100; limit > 0 && _queue.Count > 0; limit--)
            {
                (int a, int b) = _queue.Pop();
                if (OnRim(a, b) || !_owner.TryGetValue(Key(a, b), out int one) || !_owner.TryGetValue(Key(b, a), out int two)) continue;
                int c = Opposite(one, a, b), d = Opposite(two, a, b);
                if (c == d || _owner.ContainsKey(Key(c, d)) || _owner.ContainsKey(Key(d, c))) continue;
                if (!ShouldFlip(_points[a], _points[b], _points[c], _points[d])) continue;
                _owner.Remove(Key(a, b));
                _owner.Remove(Key(b, a));
                Set(one, c, a, d);
                Set(two, d, b, c);
            }
            _queue.Clear();
        }

        // The angles opposite the edge add up to more than 180°, and the quadrilateral is convex.
        static bool ShouldFlip(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            double sinC = Plane2D.Side(c, a, b), sinD = Plane2D.Side(d, b, a);
            double cosC = Dot(a - c, b - c), cosD = Dot(a - d, b - d);
            double scale = Math.Sqrt((sinC * sinC + cosC * cosC) * (sinD * sinD + cosD * cosD));
            return sinC * cosD + cosC * sinD < -1e-5 * scale
                && Plane2D.Side(c, a, d) > 1e-12 && Plane2D.Side(d, b, c) > 1e-12;
        }

        bool OnRim(int a, int b) =>
            (_next.TryGetValue(a, out int afterA) && afterA == b) || (_next.TryGetValue(b, out int afterB) && afterB == a);

        int Opposite(int start, int a, int b)
        {
            for (int k = 0; k < 2; k++)
                if (_triangles[start + k] != a && _triangles[start + k] != b) return _triangles[start + k];
            return _triangles[start + 2];
        }

        void Set(int start, int a, int b, int c)
        {
            _triangles[start] = a;
            _triangles[start + 1] = b;
            _triangles[start + 2] = c;
            _owner[Key(a, b)] = _owner[Key(b, c)] = _owner[Key(c, a)] = start;
            _queue.Push((a, b));
            _queue.Push((b, c));
            _queue.Push((c, a));
        }

        static double Dot(Vector2 a, Vector2 b) => (double)a.x * b.x + (double)a.y * b.y;

        static long Key(int a, int b) => ((long)a << 32) | (uint)b;
    }
}
