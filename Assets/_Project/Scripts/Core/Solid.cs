using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// Замкнутое тело. Вершины общие для соседних треугольников, поэтому связность читается
    /// прямо из индексов. Корка гладкая, между коркой и срезом резкая грань.
    /// </summary>
    public sealed class Solid
    {
        public const int Rind = -1;

        public readonly List<Vector3> Positions = new();
        /// <summary>Сглаженные нормали корки. На срезах не используются.</summary>
        public readonly List<Vector3> RindNormals = new();
        public readonly List<int> Triangles = new();
        /// <summary>По одному значению на треугольник: Rind или номер среза в CutNormals.</summary>
        public readonly List<int> Faces = new();
        /// <summary>Средняя нормаль каждого среза: сам срез может быть кривым.</summary>
        public readonly List<Vector3> CutNormals = new();

        public int TriangleCount => Faces.Count;

        public int AddVertex(Vector3 position, Vector3 rindNormal)
        {
            Positions.Add(position);
            RindNormals.Add(rindNormal);
            return Positions.Count - 1;
        }

        public void AddTriangle(int a, int b, int c, int face)
        {
            Triangles.Add(a);
            Triangles.Add(b);
            Triangles.Add(c);
            Faces.Add(face);
        }

        /// <summary>Сумма знаковых тетраэдров. Верна только для замкнутого тела.</summary>
        public double Volume()
        {
            // Считаем от первой вершины, а не от нуля: так меньше потери точности.
            Vector3 origin = Positions[0];
            double sum = 0;
            for (int i = 0; i < Triangles.Count; i += 3)
                sum += SixVolumes(i, origin);
            return sum / 6.0;
        }

        public Vector3 Centroid()
        {
            Vector3 origin = Positions[0];
            double total = 0, x = 0, y = 0, z = 0;
            for (int i = 0; i < Triangles.Count; i += 3)
            {
                double v = SixVolumes(i, origin);
                Vector3 s = (Positions[Triangles[i]] - origin)
                          + (Positions[Triangles[i + 1]] - origin)
                          + (Positions[Triangles[i + 2]] - origin);
                total += v;
                x += v * s.x;
                y += v * s.y;
                z += v * s.z;
            }
            double k = 1.0 / (4.0 * total);
            return origin + new Vector3((float)(x * k), (float)(y * k), (float)(z * k));
        }

        public Bounds Bounds()
        {
            var bounds = new Bounds(Positions[0], Vector3.zero);
            foreach (Vector3 p in Positions) bounds.Encapsulate(p);
            return bounds;
        }

        public void Transform(Vector3 offset, float scale)
        {
            for (int i = 0; i < Positions.Count; i++)
                Positions[i] = (Positions[i] + offset) * scale;
        }

        /// <summary>Делит тело на несвязанные части.</summary>
        public List<Solid> SplitConnected()
        {
            var parent = new int[Positions.Count];
            for (int i = 0; i < parent.Length; i++) parent[i] = i;

            int Find(int i)
            {
                while (parent[i] != i) i = parent[i] = parent[parent[i]];
                return i;
            }

            for (int i = 0; i < Triangles.Count; i += 3)
            {
                int root = Find(Triangles[i]);
                parent[Find(Triangles[i + 1])] = root;
                parent[Find(Triangles[i + 2])] = root;
            }

            var parts = new Dictionary<int, Solid>();
            var remap = new int[Positions.Count];
            for (int i = 0; i < remap.Length; i++) remap[i] = -1;

            for (int t = 0; t < TriangleCount; t++)
            {
                int root = Find(Triangles[t * 3]);
                if (!parts.TryGetValue(root, out Solid part))
                {
                    part = new Solid();
                    part.CutNormals.AddRange(CutNormals);
                    parts.Add(root, part);
                }
                for (int k = 0; k < 3; k++)
                {
                    int v = Triangles[t * 3 + k];
                    if (remap[v] < 0) remap[v] = part.AddVertex(Positions[v], RindNormals[v]);
                    part.Triangles.Add(remap[v]);
                }
                part.Faces.Add(Faces[t]);
            }
            return new List<Solid>(parts.Values);
        }

        double SixVolumes(int i, Vector3 origin)
        {
            Vector3 a = Positions[Triangles[i]] - origin;
            Vector3 b = Positions[Triangles[i + 1]] - origin;
            Vector3 c = Positions[Triangles[i + 2]] - origin;
            return (double)a.x * ((double)b.y * c.z - (double)b.z * c.y)
                 + (double)a.y * ((double)b.z * c.x - (double)b.x * c.z)
                 + (double)a.z * ((double)b.x * c.y - (double)b.y * c.x);
        }
    }
}
