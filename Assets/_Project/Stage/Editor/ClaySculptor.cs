using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SliceALot.Stage.Editor
{
    /// <summary>
    /// Models things from lumps of clay, for the recipes that build the scenes. Everything is in the mock-ups' axes: x right, y up,
    /// z towards the player. Begin starts a thing, Frame places the next lumps, Add and Segment put them in, Sculpt makes the surface.
    /// The same lumps always give the same mesh.
    /// </summary>
    public static class ClaySculptor
    {
        // ---------- Lumps ----------

        public enum Kind { Ellipsoid, Box, Capsule, Torus, Cylinder }

        public sealed class Lump
        {
            public Kind Kind;
            public Vector3 Position, Size, Extent;
            public Quaternion Rotation, Back;
            public float Round, Blend, Thickness;
            public string Colour;

            public float Distance(Vector3 world)
            {
                Vector3 p = Back * (world - Position), s = Size;
                switch (Kind)
                {
                    case Kind.Ellipsoid:
                    {
                        float a = new Vector3(p.x / s.x, p.y / s.y, p.z / s.z).magnitude;
                        float b = new Vector3(p.x / (s.x * s.x), p.y / (s.y * s.y), p.z / (s.z * s.z)).magnitude;
                        return a * (a - 1f) / Mathf.Max(b, 1e-4f);
                    }
                    case Kind.Box:
                    {
                        var q = new Vector3(Mathf.Abs(p.x) - s.x, Mathf.Abs(p.y) - s.y, Mathf.Abs(p.z) - s.z);
                        return Vector3.Max(q, Vector3.zero).magnitude + Mathf.Min(Mathf.Max(q.x, Mathf.Max(q.y, q.z)), 0f) - Round;
                    }
                    case Kind.Capsule:
                    {
                        float h = Mathf.Clamp01(p.y / (2f * s.y) + 0.5f);
                        return (p - new Vector3(0f, Mathf.Clamp(p.y, -s.y, s.y), 0f)).magnitude - Mathf.Lerp(s.x, s.z, h);
                    }
                    case Kind.Torus:
                        return new Vector2(new Vector2(p.x, p.z).magnitude - s.x, p.y).magnitude - s.y;
                    default:
                    {
                        float h = Mathf.Clamp01(p.y / (2f * s.y) + 0.5f);
                        var d = new Vector2(new Vector2(p.x, p.z).magnitude - Mathf.Lerp(s.x, s.z, h), Mathf.Abs(p.y) - s.y);
                        return (Mathf.Min(Mathf.Max(d.x, d.y), 0f) + Vector2.Max(d, Vector2.zero).magnitude) * 0.9f - Round;
                    }
                }
            }
        }

        /// <summary>One object of the scene: lumps of one colour grow together, lumps of different colours only touch.</summary>
        public sealed class Thing
        {
            public string Group, Name;
            public float Cell;
            public bool CastsShadow;
            /// <summary>The side the camera never sees: no triangles there.</summary>
            public Vector3 Unseen;
            public Vector3 Pivot;
            public readonly List<Lump> Lumps = new();
        }

        public static List<Thing> Things = new();
        static Thing _thing;
        // The frame the lumps are placed in, as in the mock-up.
        static Vector3 _at;
        static Quaternion _turn;
        static float _size;

        public static void Frame(Vector3 at, Quaternion turn, float size) => (_at, _turn, _size) = (at, turn, size);
        public static void World() => Frame(Vector3.zero, Quaternion.identity, 1f);
        public static Vector3 V(float x, float y, float z) => new(x, y, z);

        public static Quaternion Axis(float x, float y, float z, float angle)
        {
            float s = Mathf.Sin(angle * 0.5f);
            return new Quaternion(x * s, y * s, z * s, Mathf.Cos(angle * 0.5f));
        }

        /// <summary>The mock-up's order of turns, in radians: y, then x, then z.</summary>
        public static Quaternion Turn(float x = 0f, float y = 0f, float z = 0f) => Axis(0, 1, 0, y) * Axis(1, 0, 0, x) * Axis(0, 0, 1, z);

        public static void Begin(string group, string name, Vector3 pivot, float cell, bool castsShadow = true, Vector3 unseen = default)
        {
            _thing = new Thing { Group = group, Name = name, Pivot = pivot, Cell = cell, CastsShadow = castsShadow, Unseen = unseen.normalized };
            Things.Add(_thing);
        }

        public static void Add(Kind kind, Vector3 p, Vector3 size, string colour, float round = 0f, float blend = 0f, Quaternion? turn = null)
        {
            Vector3 s = size * _size;
            float r = round * _size;
            Vector3 half = kind switch
            {
                Kind.Ellipsoid => s,
                Kind.Box => s + Vector3.one * r,
                Kind.Capsule => V(Mathf.Max(s.x, s.z), s.y + Mathf.Max(s.x, s.z), Mathf.Max(s.x, s.z)),
                Kind.Torus => V(s.x + s.y, s.y, s.x + s.y),
                _ => V(Mathf.Max(s.x, s.z) + r, s.y + r, Mathf.Max(s.x, s.z) + r) * 1.12f
            };
            Quaternion q = _turn * (turn ?? Quaternion.identity);
            Vector3 x = q * V(half.x, 0, 0), y = q * V(0, half.y, 0), z = q * V(0, 0, half.z);
            _thing.Lumps.Add(new Lump
            {
                Kind = kind, Position = _turn * (p * _size) + _at, Size = s, Rotation = q, Back = Quaternion.Inverse(q), Round = r,
                Blend = blend * _size, Colour = colour,
                Extent = V(Mathf.Abs(x.x) + Mathf.Abs(y.x) + Mathf.Abs(z.x), Mathf.Abs(x.y) + Mathf.Abs(y.y) + Mathf.Abs(z.y), Mathf.Abs(x.z) + Mathf.Abs(y.z) + Mathf.Abs(z.z)),
                Thickness = kind == Kind.Torus ? s.y : kind == Kind.Capsule ? Mathf.Max(Mathf.Min(s.x, s.z), 0.4f * Mathf.Max(s.x, s.z)) : Mathf.Min(half.x, Mathf.Min(half.y, half.z))
            });
        }

        /// <summary>A sausage from point to point, with its own thickness at each end.</summary>
        public static void Segment(Vector3 a, Vector3 b, float ra, float rb, string colour, float blend = 0f)
        {
            Vector3 d = b - a, n = d.normalized;
            var across = new Vector2(n.z, -n.x);
            Quaternion turn = across.magnitude < 1e-4f ? Quaternion.identity : Axis(across.x / across.magnitude, 0f, across.y / across.magnitude, Mathf.Acos(Mathf.Clamp(n.y, -1f, 1f)));
            Add(Kind.Capsule, (a + b) * 0.5f, V(ra, d.magnitude * 0.5f, rb), colour, 0f, blend, turn);
        }

        public static Quaternion Basis(Vector3 x, Vector3 y)
        {
            y.Normalize();
            Vector3 z = Vector3.Cross(x, y).normalized;
            x = Vector3.Cross(y, z);
            // Unity's vector and quaternion algebra does not depend on the handedness of the axes.
            return Quaternion.LookRotation(z, y);
        }

        // ---------- From lumps to meshes ----------

        static readonly Func<float, float> Sin = Mathf.Sin;

        /// <summary>Nothing modelled by hand is straight: the same gentle wobble as in the mock-up.</summary>
        public static Vector3 Wobble(Vector3 p) => p
            + 0.022f * V(Sin(p.y * 2.7f), Sin(p.z * 2.7f + 1f), Sin(p.x * 2.7f + 2f))
            + 0.007f * V(Sin(p.z * 9f + 2f), Sin(p.x * 9f), Sin(p.y * 9f + 1f));

        public static float Union(List<Lump> lumps, Vector3 p)
        {
            p = Wobble(p);
            float d = 1000f;
            foreach (Lump lump in lumps)
            {
                float e = lump.Distance(p), k = Mathf.Max(lump.Blend, 1e-4f), h = Mathf.Max(k - Mathf.Abs(d - e), 0f) / k;
                d = Mathf.Min(d, e) - h * h * k * 0.25f;
            }
            return d;
        }

        public static Vector3 Normal(List<Lump> lumps, Vector3 p, float e) => V(
            Union(lumps, p + V(e, 0, 0)) - Union(lumps, p - V(e, 0, 0)),
            Union(lumps, p + V(0, e, 0)) - Union(lumps, p - V(0, e, 0)),
            Union(lumps, p + V(0, 0, e)) - Union(lumps, p - V(0, 0, e))).normalized;

        public sealed class Shape
        {
            public readonly List<Vector3> Vertices = new(), Normals = new();
            public readonly List<Color32> Colours = new();
            public readonly List<Vector2> Open = new();
            public readonly List<int> Triangles = new();
        }

        public static Shape Sculpt(Thing thing, List<Lump> around)
        {
            var shape = new Shape();
            foreach (IGrouping<string, Lump> colour in thing.Lumps.GroupBy(l => l.Colour))
            {
                List<Lump> lumps = colour.ToList();
                float cell = Mathf.Min(thing.Cell, lumps.Min(l => l.Thickness) * 1.1f);
                Net(shape, lumps, cell, Parse(colour.Key));
            }
            shape = Seen(shape, thing.Unseen);
            for (int i = 0; i < shape.Vertices.Count; i++)
                shape.Open.Add(new Vector2(Openness(around, shape.Vertices[i], shape.Normals[i]), 0f));
            return shape;
        }

        public static Shape Seen(Shape all, Vector3 unseen)
        {
            if (unseen == Vector3.zero) return all;
            var seen = new Shape();
            var moved = new Dictionary<int, int>();
            for (int t = 0; t < all.Triangles.Count; t += 3)
            {
                if (Enumerable.Range(t, 3).All(i => Vector3.Dot(all.Normals[all.Triangles[i]], unseen) > 0.5f)) continue;
                for (int i = t; i < t + 3; i++)
                {
                    int old = all.Triangles[i];
                    if (!moved.TryGetValue(old, out int index))
                    {
                        index = seen.Vertices.Count;
                        moved.Add(old, index);
                        seen.Vertices.Add(all.Vertices[old]);
                        seen.Normals.Add(all.Normals[old]);
                        seen.Colours.Add(all.Colours[old]);
                    }
                    seen.Triangles.Add(index);
                }
            }
            return seen;
        }

        /// <summary>One vertex per grid cube the surface passes through, pulled onto the surface; one quad per crossed edge.</summary>
        public static void Net(Shape shape, List<Lump> lumps, float cell, Color32 colour)
        {
            Vector3 low = lumps[0].Position, high = low;
            foreach (Lump l in lumps)
            {
                low = Vector3.Min(low, l.Position - l.Extent);
                high = Vector3.Max(high, l.Position + l.Extent);
            }
            low -= Vector3.one * (cell * 1.37f + 0.04f);
            high += Vector3.one * (cell * 1.37f + 0.04f);
            int nx = Mathf.CeilToInt((high.x - low.x) / cell) + 1, ny = Mathf.CeilToInt((high.y - low.y) / cell) + 1, nz = Mathf.CeilToInt((high.z - low.z) / cell) + 1;
            var values = new float[nx * ny * nz];
            int At(int x, int y, int z) => x + nx * (y + ny * z);
            for (int z = 0; z < nz; z++)
                for (int y = 0; y < ny; y++)
                    for (int x = 0; x < nx; x++)
                        values[At(x, y, z)] = Union(lumps, low + V(x, y, z) * cell);

            var index = new int[values.Length];
            for (int z = 0; z + 1 < nz; z++)
                for (int y = 0; y + 1 < ny; y++)
                    for (int x = 0; x + 1 < nx; x++)
                    {
                        Vector3 sum = Vector3.zero;
                        int crossings = 0;
                        for (int m = 0; m < 8; m++)
                            for (int axis = 1; axis < 8; axis <<= 1)
                            {
                                if ((m & axis) != 0) continue;
                                int n = m | axis;
                                float a = values[At(x + (m & 1), y + (m >> 1 & 1), z + (m >> 2))], b = values[At(x + (n & 1), y + (n >> 1 & 1), z + (n >> 2))];
                                if (a < 0f == b < 0f) continue;
                                sum += Vector3.Lerp(V(m & 1, m >> 1 & 1, m >> 2), V(n & 1, n >> 1 & 1, n >> 2), a / (a - b));
                                crossings++;
                            }
                        if (crossings == 0) continue;
                        Vector3 p = low + (V(x, y, z) + sum / crossings) * cell;
                        for (int pass = 0; pass < 3; pass++)
                            p -= Normal(lumps, p, 0.004f) * Mathf.Clamp(Union(lumps, p), -cell * 0.4f, cell * 0.4f);
                        index[At(x, y, z)] = shape.Vertices.Count;
                        shape.Vertices.Add(p);
                        shape.Normals.Add(Normal(lumps, p, Mathf.Min(cell * 0.25f, 0.02f)));
                        shape.Colours.Add(colour);
                    }

            for (int z = 1; z + 1 < nz; z++)
                for (int y = 1; y + 1 < ny; y++)
                    for (int x = 1; x + 1 < nx; x++)
                    {
                        bool inside = values[At(x, y, z)] < 0f;
                        if (inside != values[At(x + 1, y, z)] < 0f) Quad(inside, index[At(x, y - 1, z - 1)], index[At(x, y, z - 1)], index[At(x, y, z)], index[At(x, y - 1, z)]);
                        if (inside != values[At(x, y + 1, z)] < 0f) Quad(inside, index[At(x - 1, y, z - 1)], index[At(x - 1, y, z)], index[At(x, y, z)], index[At(x, y, z - 1)]);
                        if (inside != values[At(x, y, z + 1)] < 0f) Quad(inside, index[At(x - 1, y - 1, z)], index[At(x, y - 1, z)], index[At(x, y, z)], index[At(x - 1, y, z)]);
                    }

            void Quad(bool outwards, int a, int b, int c, int d)
            {
                if (!outwards) (b, d) = (d, b);
                List<Vector3> v = shape.Vertices;
                if ((v[a] - v[c]).sqrMagnitude > (v[b] - v[d]).sqrMagnitude) (a, b, c, d) = (b, c, d, a);
                shape.Triangles.AddRange(new[] { a, b, c, a, c, d });
            }
        }

        /// <summary>How much light gets to the point past its neighbours: the soft shadow in the corners, as in the mock-up.</summary>
        public static float Openness(List<Lump> around, Vector3 p, Vector3 n)
        {
            float open = 1f, weight = 1f;
            for (int i = 1; i <= 5; i++)
            {
                float h = 0.055f * i * i * 0.55f + 0.02f;
                open -= weight * Mathf.Max(h - Union(around, p + n * h), 0f) * 1.25f;
                weight *= 0.72f;
            }
            return Mathf.Clamp(open, 0.12f, 1f);
        }

        public static Vector3 ToUnity(Vector3 p) => V(p.x, p.y, -p.z);

        /// <summary>From the mock-up's axes to a mesh in Unity's.</summary>
        public static void Fill(Mesh mesh, Shape shape, Vector3 pivot)
        {
            mesh.SetVertices(shape.Vertices.Select(v => ToUnity(v - pivot)).ToList());
            mesh.SetNormals(shape.Normals.Select(ToUnity).ToList());
            mesh.SetColors(shape.Colours);
            mesh.SetUVs(0, shape.Open);
            // Turning the z axis over turns the triangles inside out, so they are listed backwards.
            mesh.SetTriangles(Enumerable.Reverse(shape.Triangles).ToList(), 0);
            mesh.RecalculateBounds();
        }

        // ---------- Colours ----------

        public static Color32 Parse(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color colour);
            Color32 c = colour;
            c.a = 0; // the kind of surface for ClayPart.shader: 0 is clay, 255 is a glossy eye
            return c;
        }

        public static string Mix(string a, string b, float t)
        {
            ColorUtility.TryParseHtmlString(a, out Color from);
            ColorUtility.TryParseHtmlString(b, out Color to);
            return "#" + ColorUtility.ToHtmlStringRGB(Color.LerpUnclamped(from, to, t));
        }
    }
}
