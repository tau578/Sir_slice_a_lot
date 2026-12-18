using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// An uneven wheel of cheese by shape number. The surface is defined by its radius from the centre,
    /// so there are no hidden cavities: every dent is visible from outside.
    /// </summary>
    public static class CheeseGenerator
    {
        const int WaveCount = 5;
        const float LobeSharpness = 4f;

        public static Solid Create(int seed, CheeseShape shape)
        {
            var random = new System.Random(seed);
            Solid solid = IcoSphere(shape.subdivisions);

            Vector3 thinEnd = Direction(random);
            var lobes = new Vector4[shape.lobes];
            for (int i = 0; i < lobes.Length; i++)
            {
                Vector3 d = Direction(random);
                lobes[i] = new Vector4(d.x, d.y, d.z, shape.lobeHeight * Range(random, 0.4f, 1f));
            }
            var waves = new Vector4[WaveCount];
            for (int i = 0; i < WaveCount; i++)
            {
                Vector3 w = Direction(random) * Range(random, 1.5f, 3.5f);
                waves[i] = new Vector4(w.x, w.y, w.z, Range(random, 0f, Mathf.PI * 2f));
            }
            var dents = new Vector4[shape.dents];
            for (int i = 0; i < dents.Length; i++)
            {
                Vector3 d = Direction(random);
                dents[i] = new Vector4(d.x, d.y, d.z, Range(random, 0.3f, 0.55f));
            }

            for (int i = 0; i < solid.Positions.Count; i++)
            {
                Vector3 direction = solid.Positions[i];
                float radius = 1f;
                foreach (Vector4 lobe in lobes)
                    radius += lobe.w * Mathf.Exp(LobeSharpness * (Vector3.Dot(direction, lobe) - 1f));
                foreach (Vector4 wave in waves)
                    radius += shape.lumpiness / WaveCount * 2f * Mathf.Sin(Vector3.Dot(direction, wave) + wave.w);
                foreach (Vector4 dent in dents)
                {
                    float angle = Mathf.Acos(Mathf.Clamp(Vector3.Dot(direction, dent), -1f, 1f));
                    float depth = Mathf.Clamp01(1f - angle / dent.w);
                    radius -= shape.dentDepth * depth * depth * (3f - 2f * depth);
                }
                Vector3 p = direction * Mathf.Max(radius, 0.2f);
                // Narrowing across the axis: the surface does not cross itself, and no cavities appear.
                float along = Vector3.Dot(p, thinEnd);
                float width = 1f - shape.taper * (0.5f + 0.5f * along / Mathf.Sqrt(1f + along * along));
                p = thinEnd * along + (p - thinEnd * along) * width;
                p.y *= shape.flattening;
                solid.Positions[i] = p;
            }

            // Rotate around the centre of the bounds, not the centre of mass: otherwise a cut through
            // the centre of the screen would almost always divide the cheese equally.
            float scale = Mathf.Pow((float)(shape.volume / solid.Volume()), 1f / 3f);
            solid.Transform(-solid.Bounds().center, scale);
            RecalculateRindNormals(solid);
            return solid;
        }

        static void RecalculateRindNormals(Solid solid)
        {
            for (int i = 0; i < solid.RindNormals.Count; i++) solid.RindNormals[i] = Vector3.zero;
            for (int i = 0; i < solid.Triangles.Count; i += 3)
            {
                int a = solid.Triangles[i], b = solid.Triangles[i + 1], c = solid.Triangles[i + 2];
                Vector3 n = Vector3.Cross(solid.Positions[b] - solid.Positions[a], solid.Positions[c] - solid.Positions[a]);
                solid.RindNormals[a] += n;
                solid.RindNormals[b] += n;
                solid.RindNormals[c] += n;
            }
            for (int i = 0; i < solid.RindNormals.Count; i++) solid.RindNormals[i] = solid.RindNormals[i].normalized;
        }

        static Solid IcoSphere(int subdivisions)
        {
            float g = (1f + Mathf.Sqrt(5f)) / 2f;
            var points = new List<Vector3>
            {
                new(-1, g, 0), new(1, g, 0), new(-1, -g, 0), new(1, -g, 0),
                new(0, -1, g), new(0, 1, g), new(0, -1, -g), new(0, 1, -g),
                new(g, 0, -1), new(g, 0, 1), new(-g, 0, -1), new(-g, 0, 1)
            };
            for (int i = 0; i < points.Count; i++) points[i] = points[i].normalized;
            var triangles = new List<int>
            {
                0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
                3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1
            };

            for (int level = 0; level < subdivisions; level++)
            {
                var middles = new Dictionary<long, int>();
                int Middle(int a, int b)
                {
                    long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
                    if (middles.TryGetValue(key, out int index)) return index;
                    points.Add(((points[a] + points[b]) * 0.5f).normalized);
                    middles.Add(key, points.Count - 1);
                    return points.Count - 1;
                }

                var finer = new List<int>(triangles.Count * 4);
                for (int i = 0; i < triangles.Count; i += 3)
                {
                    int a = triangles[i], b = triangles[i + 1], c = triangles[i + 2];
                    int ab = Middle(a, b), bc = Middle(b, c), ca = Middle(c, a);
                    finer.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
                }
                triangles = finer;
            }

            var solid = new Solid();
            foreach (Vector3 p in points) solid.AddVertex(p, p);
            for (int i = 0; i < triangles.Count; i += 3)
                solid.AddTriangle(triangles[i], triangles[i + 1], triangles[i + 2], Solid.Rind);
            return solid;
        }

        static float Range(System.Random random, float min, float max) =>
            min + (max - min) * (float)random.NextDouble();

        static Vector3 Direction(System.Random random)
        {
            float z = Range(random, -1f, 1f);
            float angle = Range(random, 0f, Mathf.PI * 2f);
            float r = Mathf.Sqrt(1f - z * z);
            return new Vector3(r * Mathf.Cos(angle), r * Mathf.Sin(angle), z);
        }
    }
}
