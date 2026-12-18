using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// A closed solid. Adjacent triangles share vertices, so connectivity can be read
    /// straight from the indices. The rind is smooth, with a sharp edge between the rind and a cut.
    /// </summary>
    public sealed class Solid
    {
        public const int Rind = -1;

        public readonly List<Vector3> Positions = new();
        /// <summary>Smoothed normals of the rind. Not used on cuts.</summary>
        public readonly List<Vector3> RindNormals = new();
        /// <summary>How much light reaches each vertex of the outside: 1 in the open, less in a hole. Not used on cuts.</summary>
        public readonly List<float> Openness = new();
        public readonly List<int> Triangles = new();
        /// <summary>One value per triangle: Rind or the number of the cut in CutNormals.</summary>
        public readonly List<int> Faces = new();
        /// <summary>The average normal of each cut: the cut itself may be curved.</summary>
        public readonly List<Vector3> CutNormals = new();
        /// <summary>What is inside, if it is cheese; null for everything else. All the pieces share it.</summary>
        public IRind Body;

        public int TriangleCount => Faces.Count;

        /// <summary>Adds a loose part: the two share no vertices, and one line cuts both.</summary>
        public void Append(Solid part)
        {
            int first = Positions.Count, cuts = CutNormals.Count;
            Positions.AddRange(part.Positions);
            RindNormals.AddRange(part.RindNormals);
            Openness.AddRange(part.Openness);
            foreach (int vertex in part.Triangles) Triangles.Add(first + vertex);
            foreach (int face in part.Faces) Faces.Add(face == Rind ? Rind : cuts + face);
            CutNormals.AddRange(part.CutNormals);
        }

        public int AddVertex(Vector3 position, Vector3 rindNormal, float openness = 1f)
        {
            Positions.Add(position);
            RindNormals.Add(rindNormal);
            Openness.Add(openness);
            return Positions.Count - 1;
        }

        public void AddTriangle(int a, int b, int c, int face)
        {
            Triangles.Add(a);
            Triangles.Add(b);
            Triangles.Add(c);
            Faces.Add(face);
        }

        /// <summary>The sum of signed tetrahedra. Correct only for a closed solid.</summary>
        public double Volume()
        {
            // Measured from the first vertex, not from zero: less precision is lost.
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

        /// <summary>Splits the solid into unconnected parts.</summary>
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
                    part = new Solid { Body = Body };
                    part.CutNormals.AddRange(CutNormals);
                    parts.Add(root, part);
                }
                for (int k = 0; k < 3; k++)
                {
                    int v = Triangles[t * 3 + k];
                    if (remap[v] < 0) remap[v] = part.AddVertex(Positions[v], RindNormals[v], Openness[v]);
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
