using System;
using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// Turns a field into a closed solid: negative inside, positive outside. Each grid cube is split into
    /// six tetrahedra, so every edge is shared by exactly two triangles, as the slicer requires.
    /// </summary>
    static class ImplicitMesher
    {
        // Corners of a cube are bit masks: 1 is x, 2 is y, 4 is z. Each row is a path from corner 0 to corner 7.
        static readonly int[][] Tetrahedra =
        {
            new[] { 0, 1, 3, 7 }, new[] { 0, 1, 5, 7 }, new[] { 0, 2, 3, 7 },
            new[] { 0, 2, 6, 7 }, new[] { 0, 4, 5, 7 }, new[] { 0, 4, 6, 7 }
        };

        // Vertices stay away from the grid corners: needle-like triangles make the slicer miss.
        const float EdgeMargin = 0.1f;

        /// <param name="halfSize">The field must be positive outside this box.</param>
        /// <param name="normals">Pass false if the caller computes the normals itself: it is half the work.</param>
        public static Solid Create(Func<Vector3, float> field, Vector3 halfSize, float cell, bool normals = true)
        {
            var count = new Vector3Int(
                Mathf.CeilToInt(2f * halfSize.x / cell) + 1,
                Mathf.CeilToInt(2f * halfSize.y / cell) + 1,
                Mathf.CeilToInt(2f * halfSize.z / cell) + 1);
            int rowY = count.x, rowZ = count.x * count.y;
            Vector3 origin = -halfSize;

            var values = new float[rowZ * count.z];
            // Column by column: the cheese remembers everything that does not depend on the height.
            for (int z = 0; z < count.z; z++)
                for (int x = 0; x < count.x; x++)
                    for (int y = 0; y < count.y; y++)
                    {
                        float value = field(origin + new Vector3(x, y, z) * cell);
                        bool border = x == 0 || y == 0 || z == 0 || x == count.x - 1 || y == count.y - 1 || z == count.z - 1;
                        // A shape that does not fit is closed at the border instead of being left open.
                        values[x + y * rowY + z * rowZ] = border ? Mathf.Max(value, cell) : value;
                    }

            var offset = new int[8];
            var corner = new Vector3[8];
            for (int m = 0; m < 8; m++)
            {
                offset[m] = (m & 1) + (m >> 1 & 1) * rowY + (m >> 2) * rowZ;
                corner[m] = new Vector3(m & 1, m >> 1 & 1, m >> 2);
            }

            var solid = new Solid();
            var vertices = new Dictionary<long, int>();
            var inside = new List<int>(4);
            var outside = new List<int>(4);

            for (int z = 0; z + 1 < count.z; z++)
                for (int y = 0; y + 1 < count.y; y++)
                    for (int x = 0; x + 1 < count.x; x++)
                    {
                        int start = x + y * rowY + z * rowZ;
                        int negative = 0;
                        for (int m = 0; m < 8; m++)
                            if (values[start + offset[m]] < 0f) negative++;
                        if (negative == 0 || negative == 8) continue;

                        Vector3 low = origin + new Vector3(x, y, z) * cell;

                        int Vertex(int from, int to)
                        {
                            if (from > to) (from, to) = (to, from);
                            long key = (long)(start + offset[from]) * 8 + (from ^ to);
                            if (vertices.TryGetValue(key, out int index)) return index;
                            float a = values[start + offset[from]], b = values[start + offset[to]];
                            float t = Mathf.Clamp(a / (a - b), EdgeMargin, 1f - EdgeMargin);
                            Vector3 position = low + Vector3.Lerp(corner[from], corner[to], t) * cell;
                            index = solid.AddVertex(position, normals ? Gradient(field, position, cell * 0.5f) : Vector3.zero);
                            vertices.Add(key, index);
                            return index;
                        }

                        foreach (int[] tetrahedron in Tetrahedra)
                        {
                            inside.Clear();
                            outside.Clear();
                            foreach (int m in tetrahedron) (values[start + offset[m]] < 0f ? inside : outside).Add(m);
                            if (inside.Count == 0 || outside.Count == 0) continue;

                            if (inside.Count == 2)
                            {
                                int p = Vertex(inside[0], outside[0]), q = Vertex(inside[0], outside[1]);
                                int r = Vertex(inside[1], outside[1]), s = Vertex(inside[1], outside[0]);
                                Vector3 outward = corner[outside[0]] + corner[outside[1]] - corner[inside[0]] - corner[inside[1]];
                                Vector3 area = Vector3.Cross(solid.Positions[r] - solid.Positions[p], solid.Positions[s] - solid.Positions[q]);
                                if (Vector3.Dot(area, outward) < 0f) (q, s) = (s, q);
                                solid.AddTriangle(p, q, r, Solid.Rind);
                                solid.AddTriangle(p, r, s, Solid.Rind);
                            }
                            else
                            {
                                bool loneInside = inside.Count == 1;
                                int lone = loneInside ? inside[0] : outside[0];
                                List<int> rest = loneInside ? outside : inside;
                                int p = Vertex(lone, rest[0]), q = Vertex(lone, rest[1]), r = Vertex(lone, rest[2]);
                                Vector3 outward = corner[rest[0]] + corner[rest[1]] + corner[rest[2]] - 3f * corner[lone];
                                if (!loneInside) outward = -outward;
                                Vector3 area = Vector3.Cross(solid.Positions[q] - solid.Positions[p], solid.Positions[r] - solid.Positions[p]);
                                if (Vector3.Dot(area, outward) < 0f) (q, r) = (r, q);
                                solid.AddTriangle(p, q, r, Solid.Rind);
                            }
                        }
                    }

            return Largest(solid);
        }

        // Loose crumbs of the field and hidden cavities are separate parts: only the outer surface is kept.
        static Solid Largest(Solid solid)
        {
            Solid largest = null;
            double volume = 0;
            foreach (Solid part in solid.SplitConnected())
            {
                double partVolume = part.Volume();
                if (partVolume <= volume) continue;
                volume = partVolume;
                largest = part;
            }
            return largest ?? throw new ArgumentException("The field is positive everywhere");
        }

        static Vector3 Gradient(Func<Vector3, float> field, Vector3 p, float step)
        {
            float Slope(Vector3 axis) => field(p + axis * step) - field(p - axis * step);
            return new Vector3(Slope(Vector3.right), Slope(Vector3.up), Slope(Vector3.forward)).normalized;
        }
    }
}
