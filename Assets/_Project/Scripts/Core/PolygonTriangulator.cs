using System;
using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// Триангуляция среза: несколько контуров, в них могут быть отверстия.
    /// Внешние контуры идут против часовой стрелки, отверстия по часовой.
    /// Каждое ребро контура входит ровно в один треугольник, поэтому крышка всегда герметична.
    /// </summary>
    public static class PolygonTriangulator
    {
        public static List<int> Triangulate(Vector2[] points, List<List<int>> loops)
        {
            var result = new List<int>();
            var outers = new List<List<int>>();
            var holes = new List<List<int>>();
            foreach (List<int> loop in loops)
                (SignedArea(points, loop) >= 0 ? outers : holes).Add(loop);

            var holesOf = new Dictionary<List<int>, List<List<int>>>();
            foreach (List<int> outer in outers) holesOf[outer] = new List<List<int>>();
            foreach (List<int> hole in holes)
            {
                List<int> owner = null;
                double ownerArea = double.PositiveInfinity;
                foreach (List<int> outer in outers)
                {
                    double area = SignedArea(points, outer);
                    if (area < ownerArea && Contains(points, outer, points[hole[0]]))
                    {
                        owner = outer;
                        ownerArea = area;
                    }
                }
                if (owner != null) holesOf[owner].Add(hole);
                else AddFan(hole, result);
            }

            foreach (List<int> outer in outers)
                ClipEars(points, Bridge(points, outer, holesOf[outer], result), result);
            return result;
        }

        public static double SignedArea(Vector2[] points, List<int> loop)
        {
            double sum = 0;
            for (int i = 0; i < loop.Count; i++)
            {
                Vector2 a = points[loop[i]], b = points[loop[(i + 1) % loop.Count]];
                sum += (double)a.x * b.y - (double)b.x * a.y;
            }
            return sum * 0.5;
        }

        static List<int> Bridge(Vector2[] points, List<int> outer, List<List<int>> holes, List<int> result)
        {
            var polygon = new List<int>(outer);
            holes.Sort((a, b) => points[b[RightMost(points, b)]].x.CompareTo(points[a[RightMost(points, a)]].x));

            foreach (List<int> hole in holes)
            {
                int start = RightMost(points, hole);
                int bridge = FindBridge(points, polygon, points[hole[start]]);
                if (bridge < 0)
                {
                    AddFan(hole, result);
                    continue;
                }
                var insert = new List<int>(hole.Count + 2);
                for (int i = 0; i <= hole.Count; i++) insert.Add(hole[(start + i) % hole.Count]);
                insert.Add(polygon[bridge]);
                polygon.InsertRange(bridge + 1, insert);
            }
            return polygon;
        }

        static int FindBridge(Vector2[] points, List<int> polygon, Vector2 m)
        {
            int best = -1;
            double hitX = double.PositiveInfinity;
            for (int i = 0; i < polygon.Count; i++)
            {
                int j = (i + 1) % polygon.Count;
                Vector2 a = points[polygon[i]], b = points[polygon[j]];
                if (a.y > m.y || b.y < m.y || a.y == b.y) continue;
                double x = a.x + ((double)m.y - a.y) / ((double)b.y - a.y) * ((double)b.x - a.x);
                if (x < m.x || x >= hitX) continue;
                hitX = x;
                best = a.x > b.x ? i : j;
            }
            if (best < 0) return -1;

            // Вершина, которая загораживает мост, сама становится концом моста.
            var hit = new Vector2((float)hitX, m.y);
            Vector2 corner = points[polygon[best]];
            double bestSlope = Math.Abs((double)corner.y - m.y) / Math.Max(1e-12, (double)corner.x - m.x);
            for (int i = 0; i < polygon.Count; i++)
            {
                Vector2 p = points[polygon[i]];
                if (p == corner || p.x <= m.x) continue;
                bool inside = corner.y < m.y ? InTriangle(p, m, corner, hit) : InTriangle(p, m, hit, corner);
                if (!inside) continue;
                double slope = Math.Abs((double)p.y - m.y) / ((double)p.x - m.x);
                if (slope >= bestSlope) continue;
                bestSlope = slope;
                best = i;
            }
            return best;
        }

        static void ClipEars(Vector2[] points, List<int> polygon, List<int> result)
        {
            int n = polygon.Count;
            if (n < 3) return;
            var previous = new int[n];
            var following = new int[n];
            for (int i = 0; i < n; i++)
            {
                previous[i] = (i + n - 1) % n;
                following[i] = (i + 1) % n;
            }

            int remaining = n, current = 0, sinceLastEar = 0;
            while (remaining > 3)
            {
                int clip = -1;
                if (IsEar(points, polygon, previous, following, current)) clip = current;
                else if (++sinceLastEar >= remaining)
                {
                    // Остались только вырожденные вершины: снимаем самую плоскую.
                    double flattest = double.PositiveInfinity;
                    for (int k = 0, i = current; k < remaining; k++, i = following[i])
                    {
                        double size = Math.Abs(Cross(points[polygon[previous[i]]], points[polygon[i]], points[polygon[following[i]]]));
                        if (size >= flattest) continue;
                        flattest = size;
                        clip = i;
                    }
                }

                if (clip < 0)
                {
                    current = following[current];
                    continue;
                }

                int before = previous[clip], after = following[clip];
                Add(polygon[before], polygon[clip], polygon[after], result);
                following[before] = after;
                previous[after] = before;
                remaining--;
                sinceLastEar = 0;
                current = after;
            }
            Add(polygon[previous[current]], polygon[current], polygon[following[current]], result);
        }

        static bool IsEar(Vector2[] points, List<int> polygon, int[] previous, int[] following, int ear)
        {
            Vector2 a = points[polygon[previous[ear]]], b = points[polygon[ear]], c = points[polygon[following[ear]]];
            if (Cross(a, b, c) <= 1e-12) return false;
            for (int i = following[following[ear]]; i != previous[ear]; i = following[i])
            {
                Vector2 p = points[polygon[i]];
                if (p != a && p != b && p != c && InTriangle(p, a, b, c)) return false;
            }
            return true;
        }

        static bool InTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c) =>
            Cross(a, b, p) >= 0 && Cross(b, c, p) >= 0 && Cross(c, a, p) >= 0;

        static bool Contains(Vector2[] points, List<int> loop, Vector2 p)
        {
            bool inside = false;
            for (int i = 0, j = loop.Count - 1; i < loop.Count; j = i++)
            {
                Vector2 a = points[loop[i]], b = points[loop[j]];
                if (a.y > p.y != b.y > p.y
                    && p.x < ((double)b.x - a.x) * ((double)p.y - a.y) / ((double)b.y - a.y) + a.x)
                    inside = !inside;
            }
            return inside;
        }

        static int RightMost(Vector2[] points, List<int> loop)
        {
            int best = 0;
            for (int i = 1; i < loop.Count; i++)
                if (points[loop[i]].x > points[loop[best]].x) best = i;
            return best;
        }

        // Запасной путь: картинка может быть неточной, но знаковая площадь и герметичность верны.
        static void AddFan(List<int> loop, List<int> result)
        {
            for (int i = 1; i + 1 < loop.Count; i++) Add(loop[0], loop[i], loop[i + 1], result);
        }

        static void Add(int a, int b, int c, List<int> result)
        {
            result.Add(a);
            result.Add(b);
            result.Add(c);
        }

        static double Cross(Vector2 a, Vector2 b, Vector2 c) =>
            ((double)b.x - a.x) * ((double)c.y - a.y) - ((double)b.y - a.y) * ((double)c.x - a.x);
    }
}
