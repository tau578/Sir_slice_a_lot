using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace SliceALot.ClayTransition.Editor
{
    /// <summary>
    /// Лепит модели для каждого кадра перехода из простых комков: эллипсоидов, колбасок, колец.
    /// Комки одного цвета срастаются, комки разных цветов просто прижаты друг к другу.
    /// </summary>
    public static class ClayBaker
    {
        const string Folder = "Assets/_Project/ClayTransition";
        const string SourcePath = Folder + "/Editor/transition.json";
        const string FilmPath = Folder + "/TransitionFilm.asset";
        const int Stride = 16;

        [Serializable] class Lumps { public float[] v; }
        [Serializable] class Source { public float fps; public Lumps stall; public Lumps[] frames; }

        struct Lump
        {
            public Vector3 Position, Size;
            public Quaternion Inverse, Rotation;
            public int Type, Material;
            public bool Carves;
            public float Round, Blend, Bound, Thickness;
            public Color32 Color;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct Vertex
        {
            public Vector3 Position;
            public sbyte NormalX, NormalY, NormalZ, NormalW;
            public Color32 Color;
            public ushort ClayX, ClayY, ClayZ, Occlusion;
        }

        sealed class Surface
        {
            public readonly List<Vertex> Vertices = new();
            public readonly List<int> Indices = new();
        }

        [MenuItem("Tools/Sir Slice-a-lot/Перелепить переход между клиентами")]
        public static void Bake()
        {
            var source = JsonUtility.FromJson<Source>(File.ReadAllText(SourcePath));
            Lump[] stall = Read(source.stall.v);

            var film = AssetDatabase.LoadAssetAtPath<ClayFilm>(FilmPath);
            if (film == null)
            {
                film = ScriptableObject.CreateInstance<ClayFilm>();
                AssetDatabase.CreateAsset(film, FilmPath);
            }
            // Прежние модели переписываем на месте: на них ссылается сцена.
            Dictionary<string, Mesh> old = AssetDatabase.LoadAllAssetsAtPath(FilmPath).OfType<Mesh>().ToDictionary(m => m.name);

            film.framesPerSecond = source.fps;
            film.stall = Store(film, old, Sculpt(stall, stall, 0.09f, false), "Лавка");
            film.cheese = Store(film, old, SculptCheese(), "Сыр");
            film.frames = new Mesh[source.frames.Length];
            var ready = new Dictionary<string, Mesh>();
            for (int i = 0; i < source.frames.Length; i++)
            {
                string key = string.Join(";", source.frames[i].v);
                if (!ready.TryGetValue(key, out Mesh mesh))
                {
                    Lump[] figures = Read(source.frames[i].v);
                    mesh = Store(film, old, Sculpt(figures, figures.Concat(stall).ToArray(), 0.07f, true), $"Кадр {i:00}");
                    ready.Add(key, mesh);
                }
                film.frames[i] = mesh;
            }

            foreach (Mesh unused in old.Values) UnityEngine.Object.DestroyImmediate(unused, true);
            EditorUtility.SetDirty(film);
            AssetDatabase.SaveAssetIfDirty(film);
            Debug.Log($"Переход слеплен: кадров {film.frames.Length}, моделей {ready.Count}, " +
                      $"вершин в самом тяжёлом кадре {film.frames.Max(m => m.vertexCount)}, в лавке {film.stall.vertexCount}.");
        }

        static Mesh Store(ClayFilm film, Dictionary<string, Mesh> old, Surface surface, string name)
        {
            bool known = old.Remove(name, out Mesh mesh);
            if (known) mesh.Clear();
            else mesh = new Mesh { name = name };
            mesh.SetVertexBufferParams(surface.Vertices.Count,
                new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
                new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
                new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
                new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float16, 4));
            mesh.SetVertexBufferData(surface.Vertices, 0, 0, surface.Vertices.Count);
            mesh.indexFormat = surface.Vertices.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.SetIndices(surface.Indices, MeshTopology.Triangles, 0);
            mesh.RecalculateBounds();
            if (known) EditorUtility.SetDirty(mesh);
            else AssetDatabase.AddObjectToAsset(mesh, film);
            return mesh;
        }

        // ---------- чтение комков ----------

        static Lump[] Read(float[] v)
        {
            var lumps = new Lump[v.Length / Stride];
            for (int i = 0; i < lumps.Length; i++)
            {
                int o = i * Stride, type = Mathf.RoundToInt(v[o + 3]), rgb = Mathf.RoundToInt(v[o + 12]);
                var rotation = new Quaternion(v[o + 8], v[o + 9], v[o + 10], v[o + 11]);
                var lump = new Lump
                {
                    Position = new Vector3(v[o], v[o + 1], v[o + 2]), Type = type % 100, Carves = type >= 100,
                    Size = new Vector3(v[o + 4], v[o + 5], v[o + 6]), Round = v[o + 7],
                    Rotation = rotation, Inverse = Quaternion.Inverse(rotation),
                    Color = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8 & 255), (byte)(rgb & 255), 255),
                    Blend = v[o + 13], Bound = v[o + 14], Material = Mathf.RoundToInt(v[o + 15])
                };
                Vector3 s = lump.Size;
                lump.Thickness = lump.Type switch
                {
                    0 => Mathf.Min(s.x, s.y, s.z),
                    1 => Mathf.Min(s.x, s.y, s.z) + lump.Round,
                    2 => Mathf.Min(s.x, s.z),
                    4 => Mathf.Min(s.x, s.y, s.z) + lump.Round,
                    _ => s.y
                };
                lumps[i] = lump;
            }
            return lumps;
        }

        // ---------- расстояние до поверхности ----------

        /// <summary>Лёгкая кривизна всего мира, чтобы не было ровных линий.</summary>
        static Vector3 Wobble(Vector3 p) => new(
            0.022f * Mathf.Sin(p.y * 2.7f) + 0.007f * Mathf.Sin(p.z * 9f + 2f),
            0.022f * Mathf.Sin(p.z * 2.7f + 1f) + 0.007f * Mathf.Sin(p.x * 9f),
            0.022f * Mathf.Sin(p.x * 2.7f + 2f) + 0.007f * Mathf.Sin(p.y * 9f + 1f));

        static float Distance(in Lump l, Vector3 p)
        {
            Vector3 s = l.Size;
            switch (l.Type)
            {
                case 0:
                {
                    float a = new Vector3(p.x / s.x, p.y / s.y, p.z / s.z).magnitude;
                    float b = new Vector3(p.x / (s.x * s.x), p.y / (s.y * s.y), p.z / (s.z * s.z)).magnitude;
                    return a * (a - 1f) / Mathf.Max(b, 1e-4f);
                }
                case 1:
                {
                    var q = new Vector3(Mathf.Abs(p.x) - s.x, Mathf.Abs(p.y) - s.y, Mathf.Abs(p.z) - s.z);
                    return Vector3.Max(q, Vector3.zero).magnitude + Mathf.Min(Mathf.Max(q.x, q.y, q.z), 0f) - l.Round;
                }
                case 2:
                {
                    float h = Mathf.Clamp01(p.y / (2f * s.y) + 0.5f);
                    return new Vector3(p.x, p.y - Mathf.Clamp(p.y, -s.y, s.y), p.z).magnitude - Mathf.Lerp(s.x, s.z, h);
                }
                case 3:
                    return new Vector2(new Vector2(p.x, p.z).magnitude - s.x, p.y).magnitude - s.y;
                case 4:
                {
                    float h = Mathf.Clamp01(p.y / (2f * s.y) + 0.5f);
                    var d = new Vector2(new Vector2(p.x, p.z).magnitude - Mathf.Lerp(s.x, s.z, h), Mathf.Abs(p.y) - s.y);
                    return (Mathf.Min(Mathf.Max(d.x, d.y), 0f) + Vector2.Max(d, Vector2.zero).magnitude) * 0.9f - l.Round;
                }
                default:
                {
                    p.x = Mathf.Abs(p.x);
                    float sin = Mathf.Sin(s.z), cos = Mathf.Cos(s.z);
                    float k = cos * p.x > sin * p.y ? p.x * sin + p.y * cos : new Vector2(p.x, p.y).magnitude;
                    return Mathf.Sqrt(Mathf.Max(p.sqrMagnitude + s.x * s.x - 2f * s.x * k, 0f)) - s.y;
                }
            }
        }

        static float Distance(Lump[] lumps, Vector3 point)
        {
            Vector3 p = point + Wobble(point);
            float result = 1000f;
            for (int i = 0; i < lumps.Length; i++)
            {
                ref readonly Lump l = ref lumps[i];
                Vector3 local = p - l.Position;
                float far = local.magnitude - l.Bound;
                if (l.Carves ? far > 0.12f : far > result + l.Blend) continue;
                float d = Distance(l, l.Inverse * local), k = Mathf.Max(l.Blend, 1e-4f);
                if (l.Carves)
                {
                    float h = Mathf.Max(k - Mathf.Abs(result + d), 0f) / k;
                    result = Mathf.Max(result, -d) + h * h * k * 0.25f;
                }
                else
                {
                    float h = Mathf.Max(k - Mathf.Abs(result - d), 0f) / k;
                    result = Mathf.Min(result, d) - h * h * k * 0.25f;
                }
            }
            return result;
        }

        static Vector3 Gradient(Lump[] lumps, Vector3 p, float e)
        {
            var x = new Vector3(e, 0f, 0f); var y = new Vector3(0f, e, 0f); var z = new Vector3(0f, 0f, e);
            return new Vector3(Distance(lumps, p + x) - Distance(lumps, p - x),
                Distance(lumps, p + y) - Distance(lumps, p - y), Distance(lumps, p + z) - Distance(lumps, p - z)) / (2f * e);
        }

        /// <summary>Насколько точка открыта свету: в складках и под фигурами темнее.</summary>
        static float Openness(Lump[] world, Vector3 p, Vector3 n)
        {
            float open = 1f, weight = 1f;
            for (int i = 1; i <= 5; i++)
            {
                float h = 0.03025f * i * i + 0.02f;
                open -= weight * Mathf.Max(h - Distance(world, p + n * h), 0f) * 1.25f;
                weight *= 0.72f;
            }
            return Mathf.Clamp(open, 0.12f, 1f);
        }

        // ---------- лепка ----------

        static Surface Sculpt(Lump[] lumps, Lump[] world, float coarsest, bool anchored)
        {
            List<Lump[]> clusters = Clusters(lumps.Where(l => l.Material != 1).ToArray());
            var parts = new Surface[clusters.Count + 1];
            Parallel.For(0, clusters.Count, i => parts[i] = Contour(clusters[i], world, coarsest, anchored));
            parts[clusters.Count] = Eyes(lumps.Where(l => l.Material == 1), world);
            return Join(parts);
        }

        /// <summary>Делит комки на группы: один цвет и соприкасаются. У каждой группы своя подробность.</summary>
        static List<Lump[]> Clusters(Lump[] lumps)
        {
            Lump[] solid = lumps.Where(l => !l.Carves).ToArray(), carving = lumps.Where(l => l.Carves).ToArray();
            int[] group = Enumerable.Range(0, solid.Length).ToArray();
            int Root(int i) { while (group[i] != i) i = group[i]; return i; }
            for (int i = 0; i < solid.Length; i++)
                for (int j = 0; j < i; j++)
                    if (Same(solid[i], solid[j]) && Vector3.Distance(solid[i].Position, solid[j].Position) <
                        solid[i].Bound + solid[j].Bound + Mathf.Max(solid[i].Blend, solid[j].Blend))
                        group[Root(i)] = Root(j);
            return Enumerable.Range(0, solid.Length).GroupBy(Root)
                .Select(g => g.Select(i => solid[i]).Concat(carving).ToArray()).ToList();
        }

        // Тонкие детали лепим отдельно: иначе из-за усов весь пиджак станет таким же подробным.
        static bool Same(in Lump a, in Lump b) =>
            a.Thickness < 0.05f == b.Thickness < 0.05f && a.Material == b.Material && a.Color.r == b.Color.r && a.Color.g == b.Color.g && a.Color.b == b.Color.b;

        static Surface Contour(Lump[] lumps, Lump[] world, float coarsest, bool anchored)
        {
            Lump[] solid = lumps.Where(l => !l.Carves).ToArray();
            float cell = Mathf.Clamp(solid.Min(l => l.Thickness) * 0.6f, 0.016f, coarsest);
            var box = new Bounds(solid[0].Position, Vector3.zero);
            foreach (Lump l in solid)
                box.Encapsulate(new Bounds(l.Position, Vector3.one * 2f * (l.Bound + l.Blend * 0.25f + 0.05f + cell)));
            // Слишком большую сетку огрубляем, чтобы не съесть память.
            while (box.size.x * box.size.y * box.size.z / (cell * cell * cell) > 6e6f) cell *= 1.15f;

            int nx = Mathf.CeilToInt(box.size.x / cell) + 2, ny = Mathf.CeilToInt(box.size.y / cell) + 2,
                nz = Mathf.CeilToInt(box.size.z / cell) + 2;
            var field = new float[nx * ny * nz];
            int At(int x, int y, int z) => x + nx * (y + ny * z);
            Vector3 Corner(int x, int y, int z) => box.min + new Vector3(x, y, z) * cell;
            Parallel.For(0, nz, z =>
            {
                for (int y = 0; y < ny; y++)
                    for (int x = 0; x < nx; x++) field[At(x, y, z)] = Distance(lumps, Corner(x, y, z));
            });

            var surface = new Surface();
            var vertexOf = new int[field.Length];
            Color32 color = solid[0].Color;
            color.a = (byte)(solid[0].Material == 2 ? 128 : 0);
            Vector3 anchor = anchored ? solid[0].Position : Vector3.zero;
            for (int z = 0; z < nz - 1; z++)
                for (int y = 0; y < ny - 1; y++)
                    for (int x = 0; x < nx - 1; x++)
                    {
                        Vector3 sum = Vector3.zero;
                        int crossings = 0;
                        for (int e = 0; e < 12; e++)
                        {
                            // Двенадцать рёбер ячейки: ось и два смещения.
                            int axis = e >> 2, u = e & 1, w = e >> 1 & 1;
                            int ax = axis == 0 ? 0 : u, ay = axis == 1 ? 0 : axis == 0 ? u : w, az = axis == 2 ? 0 : w;
                            int bx = ax + (axis == 0 ? 1 : 0), by = ay + (axis == 1 ? 1 : 0), bz = az + (axis == 2 ? 1 : 0);
                            float a = field[At(x + ax, y + ay, z + az)], b = field[At(x + bx, y + by, z + bz)];
                            if (a < 0f == b < 0f) continue;
                            sum += Vector3.Lerp(new Vector3(ax, ay, az), new Vector3(bx, by, bz), a / (a - b));
                            crossings++;
                        }
                        if (crossings == 0) continue;
                        vertexOf[At(x, y, z)] = surface.Vertices.Count;
                        Vector3 p = box.min + (new Vector3(x, y, z) + sum / crossings) * cell;
                        Vector3 g = Gradient(lumps, p, cell * 0.25f);
                        p -= g * Mathf.Clamp(Distance(lumps, p) / Mathf.Max(g.sqrMagnitude, 0.1f), -cell * 0.5f, cell * 0.5f);
                        Vector3 n = Gradient(lumps, p, cell * 0.25f).normalized;
                        surface.Vertices.Add(Pack(p, n, color, p - anchor, Openness(world, p, n)));
                    }

            for (int z = 1; z < nz - 1; z++)
                for (int y = 1; y < ny - 1; y++)
                    for (int x = 1; x < nx - 1; x++)
                    {
                        bool inside = field[At(x, y, z)] < 0f;
                        if (inside != field[At(x + 1, y, z)] < 0f)
                            Quad(surface, vertexOf[At(x, y - 1, z - 1)], vertexOf[At(x, y, z - 1)], vertexOf[At(x, y, z)], vertexOf[At(x, y - 1, z)]);
                        if (inside != field[At(x, y + 1, z)] < 0f)
                            Quad(surface, vertexOf[At(x - 1, y, z - 1)], vertexOf[At(x, y, z - 1)], vertexOf[At(x, y, z)], vertexOf[At(x - 1, y, z)]);
                        if (inside != field[At(x, y, z + 1)] < 0f)
                            Quad(surface, vertexOf[At(x - 1, y - 1, z)], vertexOf[At(x, y - 1, z)], vertexOf[At(x, y, z)], vertexOf[At(x - 1, y, z)]);
                    }
            return surface;
        }

        static void Quad(Surface surface, int a, int b, int c, int d)
        {
            Triangle(surface, a, b, c);
            Triangle(surface, a, c, d);
        }

        /// <summary>Разворачивает треугольник лицом наружу, сверяясь с нормалью.</summary>
        static void Triangle(Surface surface, int a, int b, int c)
        {
            Vertex v = surface.Vertices[a], w = surface.Vertices[b], u = surface.Vertices[c];
            Vector3 face = Vector3.Cross(w.Position - v.Position, u.Position - v.Position);
            var normal = new Vector3(v.NormalX + w.NormalX + u.NormalX, v.NormalY + w.NormalY + u.NormalY, v.NormalZ + w.NormalZ + u.NormalZ);
            bool outward = Vector3.Dot(face, normal) >= 0f;
            surface.Indices.Add(a);
            surface.Indices.Add(outward ? b : c);
            surface.Indices.Add(outward ? c : b);
        }

        /// <summary>Глаза и зрачки гладкие, их лепим отдельно и подробнее.</summary>
        static Surface Eyes(IEnumerable<Lump> eyes, Lump[] world)
        {
            const int around = 24, rings = 14;
            var surface = new Surface();
            foreach (Lump eye in eyes)
            {
                int first = surface.Vertices.Count;
                Color32 color = eye.Color;
                color.a = 255;
                for (int j = 0; j <= rings; j++)
                    for (int i = 0; i <= around; i++)
                    {
                        float f = Mathf.PI * j / rings, t = 2f * Mathf.PI * i / around;
                        var d = new Vector3(Mathf.Sin(f) * Mathf.Cos(t), Mathf.Cos(f), Mathf.Sin(f) * Mathf.Sin(t));
                        Vector3 p = eye.Position + eye.Rotation * Vector3.Scale(d, eye.Size);
                        p -= Wobble(p);
                        Vector3 n = (eye.Rotation * new Vector3(d.x / eye.Size.x, d.y / eye.Size.y, d.z / eye.Size.z)).normalized;
                        surface.Vertices.Add(Pack(p, n, color, d, Openness(world, p, n)));
                    }
                Grid(surface, first, around, rings);
            }
            return surface;
        }

        static void Grid(Surface surface, int first, int around, int rings)
        {
            for (int j = 0; j < rings; j++)
                for (int i = 0; i < around; i++)
                {
                    int a = first + j * (around + 1) + i;
                    Quad(surface, a, a + 1, a + around + 2, a + around + 1);
                }
        }

        /// <summary>Сыр из макета. Он гладкий: отпечатки на нём игрок принял бы за вмятины.</summary>
        static Surface SculptCheese()
        {
            const int around = 160, rings = 100;
            Quaternion pose = Quaternion.AngleAxis(-0.35f * Mathf.Rad2Deg, Vector3.up) *
                              Quaternion.AngleAxis(0.25f * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(0.1f * Mathf.Rad2Deg, Vector3.forward);
            var surface = new Surface();
            Vector3 Point(Vector3 d) => pose * (d * CheeseRadius(d));
            for (int j = 0; j <= rings; j++)
                for (int i = 0; i <= around; i++)
                {
                    // У полюсов чуть отступаем, иначе нормаль не посчитать.
                    float f = Mathf.Clamp(Mathf.PI * j / rings, 0.002f, Mathf.PI - 0.002f), t = 2f * Mathf.PI * i / around;
                    var d = new Vector3(Mathf.Sin(f) * Mathf.Cos(t), Mathf.Cos(f), Mathf.Sin(f) * Mathf.Sin(t));
                    Vector3 side = Vector3.Cross(Mathf.Abs(d.y) < 0.9f ? Vector3.up : Vector3.right, d).normalized, other = Vector3.Cross(d, side);
                    const float e = 0.004f;
                    Vector3 n = Vector3.Cross(Point((d + side * e).normalized) - Point((d - side * e).normalized),
                        Point((d + other * e).normalized) - Point((d - other * e).normalized)).normalized;
                    Vector3 p = Point(d);
                    if (Vector3.Dot(n, p) < 0f) n = -n;
                    surface.Vertices.Add(Pack(p, n, new Color32(255, 255, 255, 0), p, 1f));
                }
            Grid(surface, 0, around, rings);
            return surface;
        }

        static float CheeseRadius(Vector3 d)
        {
            float Bump(float x, float y, float z, float sharpness) => Mathf.Exp(sharpness * (Vector3.Dot(d, new Vector3(x, y, z).normalized) - 1f));
            float r = 0.74f + 0.42f * Bump(-0.8f, 0.35f, 0.4f, 3f) + 0.34f * Bump(0.75f, -0.2f, 0.55f, 4f) + 0.25f * Bump(0.1f, 0.7f, -0.6f, 4f);
            r -= 0.2f * Bump(-0.3f, 0.3f, 0.9f, 17f) + 0.17f * Bump(0.6f, 0.5f, 0.62f, 19f) + 0.14f * Bump(0.2f, -0.5f, 0.84f, 22f) +
                 0.16f * Bump(-0.9f, -0.1f, 0.2f, 18f) + 0.15f * Bump(0.9f, 0.2f, -0.2f, 20f);
            return r * 1.1f;
        }

        /// <summary>Исходные данные смотрят на камеру со стороны +Z, в Unity камера стоит со стороны −Z.</summary>
        static Vertex Pack(Vector3 p, Vector3 n, Color32 color, Vector3 clay, float openness) => new()
        {
            Position = new Vector3(p.x, p.y, -p.z),
            NormalX = Signed(n.x), NormalY = Signed(n.y), NormalZ = Signed(-n.z),
            Color = color,
            ClayX = Mathf.FloatToHalf(clay.x), ClayY = Mathf.FloatToHalf(clay.y), ClayZ = Mathf.FloatToHalf(-clay.z),
            Occlusion = Mathf.FloatToHalf(openness)
        };

        static sbyte Signed(float value) => (sbyte)Mathf.RoundToInt(Mathf.Clamp(value, -1f, 1f) * 127f);

        static Surface Join(IEnumerable<Surface> parts)
        {
            var whole = new Surface();
            foreach (Surface part in parts)
            {
                int first = whole.Vertices.Count;
                whole.Vertices.AddRange(part.Vertices);
                whole.Indices.AddRange(part.Indices.Select(i => i + first));
            }
            return whole;
        }
    }
}
