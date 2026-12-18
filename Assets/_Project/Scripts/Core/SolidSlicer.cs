using System;
using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// A cut along the view by a line on the screen, straight or curved. The solid may have loose parts. The side of each vertex
    /// is set by parity: a mesh edge crossed by the line joins different sides.
    /// So only what the line passed over is cut, and the pieces are always closed.
    /// </summary>
    public static class SolidSlicer
    {
        // Spacing of the points inside the cut: without them a curved cut would be faceted.
        const float CapSpacing = 0.07f;
        const int Attempts = 3;
        // Line segments are checked in groups with shared bounds: almost all mesh edges are far from the knife.
        const int GroupSize = 8;

        /// <summary>
        /// The ends of the line must be outside the silhouette. Returns connected pieces; a concave solid
        /// can give more than two. If everything is on one side of the line, both lists are empty.
        /// </summary>
        public static void Cut(Solid solid, Viewpoint viewpoint, IReadOnlyList<Vector2> line, List<Solid> left, List<Solid> right)
        {
            left.Clear();
            right.Clear();

            int count = solid.Positions.Count;
            var view = new Vector2[count];
            var depth = new float[count];
            float nearest = float.PositiveInfinity, farthest = 0f;
            for (int i = 0; i < count; i++)
            {
                view[i] = viewpoint.Project(solid.Positions[i], out depth[i]);
                nearest = Mathf.Min(nearest, depth[i]);
                farthest = Mathf.Max(farthest, depth[i]);
            }

            var knife = new List<Vector2>(line);
            var crossings = new Dictionary<long, Crossing>();
            bool[] isLeft = null;
            for (int attempt = 0; attempt < Attempts && isLeft == null; attempt++)
            {
                // The line went exactly through a mesh vertex: shift it by a fraction of a pixel.
                if (attempt > 0)
                    for (int i = 0; i < knife.Count; i++) knife[i] += new Vector2(1.3e-5f, 0.7e-5f);
                isLeft = FindSides(solid, view, knife, crossings);
            }
            if (isLeft == null || Array.TrueForAll(isLeft, side => side == isLeft[0])) return;

            var surface = new CutSurface(viewpoint, knife, (nearest + farthest) * 0.5f);
            var leftSide = new Side(solid);
            var rightSide = new Side(solid);
            var cutPoints = new Dictionary<long, int>();
            var rim = new List<CapPoint>();
            // Edges of the left half's cap; the right cap goes round the other way.
            var next = new Dictionary<int, int>();

            int PointOn(int a, int b)
            {
                if (a > b) (a, b) = (b, a);
                long key = Key(a, b);
                if (cutPoints.TryGetValue(key, out int index)) return index;
                Crossing crossing = crossings[key];
                Vector2 p = knife[crossing.Segment], q = knife[crossing.Segment + 1];

                // The plane through the eye and a line segment: the distance to it is proportional to depth.
                double da = Plane2D.Side(p, q, view[a]) * depth[a], db = Plane2D.Side(p, q, view[b]) * depth[b];
                float t = da == db ? 0.5f : Mathf.Clamp01((float)(da / (da - db)));
                double dp = Plane2D.Side(view[a], view[b], p), dq = Plane2D.Side(view[a], view[b], q);
                float part = dp == dq ? 0.5f : Mathf.Clamp01((float)(dp / (dp - dq)));

                // If the line has come back from the other side, the cut is mirrored: flip the unrolled surface.
                bool mirrored = isLeft[a] != da > db;
                float y = Mathf.Lerp(depth[a], depth[b], t);
                Vector3 position = Vector3.Lerp(solid.Positions[a], solid.Positions[b], t);
                Vector3 normal = Vector3.Lerp(solid.RindNormals[a], solid.RindNormals[b], t).normalized;
                float openness = Mathf.Lerp(solid.Openness[a], solid.Openness[b], t);
                index = rim.Count;
                rim.Add(new CapPoint
                {
                    Flat = new Vector2(surface.Along(crossing.Segment, part), mirrored ? -y : y),
                    Left = leftSide.Solid.AddVertex(position, normal, openness),
                    Right = rightSide.Solid.AddVertex(position, normal, openness)
                });
                cutPoints.Add(key, index);
                return index;
            }

            for (int t = 0; t < solid.TriangleCount; t++)
            {
                int a = solid.Triangles[t * 3], b = solid.Triangles[t * 3 + 1], c = solid.Triangles[t * 3 + 2];
                int face = solid.Faces[t];
                bool la = isLeft[a], lb = isLeft[b], lc = isLeft[c];
                if (la == lb && lb == lc)
                {
                    (la ? leftSide : rightSide).AddOriginal(a, b, c, face);
                    continue;
                }

                // Rotate the triangle so that the lone vertex comes first.
                if (la == lc) (a, b, c) = (b, c, a);
                else if (la == lb) (a, b, c) = (c, a, b);

                bool loneIsLeft = isLeft[a];
                int p = PointOn(a, b), q = PointOn(a, c);
                Side lone = loneIsLeft ? leftSide : rightSide;
                Side pair = loneIsLeft ? rightSide : leftSide;
                int lp = loneIsLeft ? rim[p].Left : rim[p].Right, lq = loneIsLeft ? rim[q].Left : rim[q].Right;
                int pp = loneIsLeft ? rim[p].Right : rim[p].Left, pq = loneIsLeft ? rim[q].Right : rim[q].Left;
                lone.Solid.AddTriangle(lone.Map(a), lp, lq, face);
                pair.Solid.AddTriangle(pp, pair.Map(b), pair.Map(c), face);
                pair.Solid.AddTriangle(pp, pair.Map(c), pq, face);

                if (loneIsLeft) next[q] = p;
                else next[p] = q;
            }

            AddCaps(rim, next, surface, leftSide, rightSide);
            left.AddRange(leftSide.Solid.SplitConnected());
            right.AddRange(rightSide.Solid.SplitConnected());
        }

        /// <summary>
        /// Sides of the vertices; "left" is the side to the left of the line at the first crossing found.
        /// null if the line does not divide the solid: it stopped inside or went exactly through a vertex.
        /// </summary>
        static bool[] FindSides(Solid solid, Vector2[] view, List<Vector2> knife, Dictionary<long, Crossing> crossings)
        {
            crossings.Clear();
            var groups = new List<Rect>();
            for (int start = 0; start + 1 < knife.Count; start += GroupSize)
            {
                Vector2 low = knife[start], high = low;
                for (int i = start + 1; i <= start + GroupSize && i < knife.Count; i++)
                {
                    low = Vector2.Min(low, knife[i]);
                    high = Vector2.Max(high, knife[i]);
                }
                groups.Add(Rect.MinMaxRect(low.x, low.y, high.x, high.y));
            }

            var parent = new int[view.Length];
            var flipped = new bool[view.Length];
            for (int i = 0; i < parent.Length; i++) parent[i] = i;

            (int root, bool flip) Find(int i)
            {
                bool flip = false;
                while (parent[i] != i)
                {
                    int above = parent[i];
                    flipped[i] ^= flipped[above];
                    parent[i] = parent[above];
                    flip ^= flipped[i];
                    i = parent[i];
                }
                return (i, flip);
            }

            for (int t = 0; t < solid.Triangles.Count; t += 3)
                for (int k = 0; k < 3; k++)
                {
                    int a = solid.Triangles[t + k], b = solid.Triangles[t + (k + 1) % 3];
                    // In a closed solid each edge appears twice, once in each direction.
                    if (a > b) continue;
                    bool crossed = Crosses(view[a], view[b], knife, groups, out int segment);
                    if (crossed) crossings[Key(a, b)] = new Crossing { A = a, B = b, Segment = segment };
                    (int rootA, bool flipA) = Find(a);
                    (int rootB, bool flipB) = Find(b);
                    bool differ = flipA ^ flipB ^ crossed;
                    if (rootA == rootB)
                    {
                        if (differ) return null;
                        continue;
                    }
                    parent[rootA] = rootB;
                    flipped[rootA] = differ;
                }

            // Every loose part takes its side from its own first crossing, or from where it lies if the line passed it by.
            var sides = new bool[view.Length];
            var turned = new Dictionary<int, bool>();
            foreach (Crossing first in crossings.Values)
            {
                (int root, bool flip) = Find(first.A);
                if (turned.ContainsKey(root)) continue;
                Vector2 p = knife[first.Segment], q = knife[first.Segment + 1];
                turned.Add(root, flip != Plane2D.Side(p, q, view[first.A]) > Plane2D.Side(p, q, view[first.B]));
            }
            for (int i = 0; i < sides.Length; i++)
            {
                (int root, bool flip) = Find(i);
                if (!turned.TryGetValue(root, out bool turn)) turned.Add(root, turn = flip != IsLeft(knife, view[i]));
                sides[i] = flip != turn;
            }
            return sides;
        }

        /// <summary>Which side of the line a point lies on; the ends of the line go on straight.</summary>
        static bool IsLeft(List<Vector2> knife, Vector2 p)
        {
            float nearest = float.PositiveInfinity, sharpest = 0f;
            bool left = false;
            for (int i = 0; i + 1 < knife.Count; i++)
            {
                Vector2 a = knife[i], way = knife[i + 1] - a;
                float length = way.magnitude;
                if (length == 0f) continue;
                float along = Vector2.Dot(p - a, way) / length, side = (float)Plane2D.Side(a, knife[i + 1], p) / length;
                float beyond = Mathf.Max(i == 0 ? 0f : -along, i + 2 == knife.Count ? 0f : along - length, 0f);
                float distance = new Vector2(beyond, side).magnitude;
                // Two segments share a corner: the one that looks at the point more squarely knows the side.
                if (distance > nearest + 1e-6f || (distance > nearest - 1e-6f && Mathf.Abs(side) <= sharpest)) continue;
                (nearest, sharpest, left) = (distance, Mathf.Abs(side), side > 0f);
            }
            return left;
        }

        /// <summary>Whether the line crossed the edge an odd number of times.</summary>
        static bool Crosses(Vector2 a, Vector2 b, List<Vector2> knife, List<Rect> groups, out int segment)
        {
            segment = -1;
            float minX = Mathf.Min(a.x, b.x), maxX = Mathf.Max(a.x, b.x);
            float minY = Mathf.Min(a.y, b.y), maxY = Mathf.Max(a.y, b.y);
            bool odd = false;
            for (int g = 0; g < groups.Count; g++)
            {
                Rect group = groups[g];
                if (maxX < group.xMin || minX > group.xMax || maxY < group.yMin || minY > group.yMax) continue;
                for (int i = g * GroupSize; i < (g + 1) * GroupSize && i + 1 < knife.Count; i++)
                {
                    Vector2 p = knife[i], q = knife[i + 1];
                    if ((p.x < minX && q.x < minX) || (p.x > maxX && q.x > maxX)
                        || (p.y < minY && q.y < minY) || (p.y > maxY && q.y > maxY)) continue;
                    if (Plane2D.Side(p, q, a) >= 0 == Plane2D.Side(p, q, b) >= 0) continue;
                    if (Plane2D.Side(a, b, p) >= 0 == Plane2D.Side(a, b, q) >= 0) continue;
                    odd = !odd;
                    if (segment < 0) segment = i;
                }
            }
            return odd;
        }

        static void AddCaps(List<CapPoint> rim, Dictionary<int, int> next, CutSurface surface, Side left, Side right)
        {
            var flat = new List<Vector2>(rim.Count);
            foreach (CapPoint point in rim) flat.Add(point.Flat);

            var loops = new List<List<int>>();
            var visited = new bool[rim.Count];
            for (int start = 0; start < rim.Count; start++)
            {
                if (visited[start]) continue;
                var loop = new List<int>();
                for (int i = start; !visited[i]; i = next[i])
                {
                    visited[i] = true;
                    loop.Add(i);
                }
                loops.Add(loop);
            }

            List<int> cap = PolygonTriangulator.Triangulate(flat.ToArray(), loops);
            CapRefiner.Refine(flat, cap, next, CapSpacing);
            for (int i = rim.Count; i < flat.Count; i++)
            {
                Vector3 position = surface.PointAt(new Vector2(flat[i].x, Mathf.Abs(flat[i].y)));
                rim.Add(new CapPoint
                {
                    Left = left.Solid.AddVertex(position, Vector3.zero),
                    Right = right.Solid.AddVertex(position, Vector3.zero)
                });
            }

            Vector3 area = Vector3.zero;
            int face = left.Solid.CutNormals.Count;
            for (int i = 0; i < cap.Count; i += 3)
            {
                CapPoint a = rim[cap[i]], b = rim[cap[i + 1]], c = rim[cap[i + 2]];
                left.Solid.AddTriangle(a.Left, b.Left, c.Left, face);
                right.Solid.AddTriangle(a.Right, c.Right, b.Right, face);
                Vector3 origin = left.Solid.Positions[a.Left];
                area += Vector3.Cross(left.Solid.Positions[b.Left] - origin, left.Solid.Positions[c.Left] - origin);
            }
            left.Solid.CutNormals.Add(area.normalized);
            right.Solid.CutNormals.Add(-area.normalized);
        }

        static long Key(int low, int high) => ((long)low << 32) | (uint)high;

        struct Crossing
        {
            public int A, B, Segment;
        }

        struct CapPoint
        {
            public Vector2 Flat;
            public int Left, Right;
        }

        sealed class Side
        {
            public readonly Solid Solid = new();
            readonly Solid _source;
            readonly int[] _map;

            public Side(Solid source)
            {
                _source = source;
                _map = new int[source.Positions.Count];
                for (int i = 0; i < _map.Length; i++) _map[i] = -1;
                Solid.CutNormals.AddRange(source.CutNormals);
                Solid.Body = source.Body;
            }

            public int Map(int vertex)
            {
                if (_map[vertex] < 0)
                    _map[vertex] = Solid.AddVertex(_source.Positions[vertex], _source.RindNormals[vertex], _source.Openness[vertex]);
                return _map[vertex];
            }

            public void AddOriginal(int a, int b, int c, int face) =>
                Solid.AddTriangle(Map(a), Map(b), Map(c), face);
        }
    }
}
