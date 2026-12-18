using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// The title as cheese: thick letters of Rubik Black with eyes in the front, standing a little crooked. All of them are one solid
    /// made of loose parts, so one line cuts the word. The front looks along -z, the middle of the word is at zero.
    /// </summary>
    public sealed class TitleWord : IRind
    {
        // From the mock-up, in sizes of the font: how close the letters stand, how high the baseline is, how crooked they are.
        const float Advance = 0.985f, Baseline = -0.35f, Jump = 0.035f, Lean = 0.11f, Smallest = 0.97f, Growth = 0.07f;
        const float HalfDepth = 0.24f, Rounding = 0.07f, EdgeSoftness = 0.03f, Cell = 0.042f;

        readonly List<Letter> _letters = new();

        TitleWord(string text, float widest, float largest)
        {
            float width = 0f;
            foreach (char c in text) width += TitleGlyphs.All[c].width * 0.001f * Advance;
            Size = Mathf.Min(largest, widest / width);
            var random = new System.Random(text.Length * 91 + 7);
            float Next() => (float)random.NextDouble();
            float x = -width * 0.5f;
            foreach (char c in text)
            {
                (int units, int[][] contours) = TitleGlyphs.All[c];
                float wide = units * 0.001f;
                var place = new Vector2(x + wide * Advance * 0.5f, Baseline + (Next() - 0.5f) * Jump) * Size;
                float angle = (Next() - 0.5f) * Lean, scale = (Smallest + Next() * Growth) * Size;
                x += wide * Advance;
                if (contours.Length > 0) _letters.Add(new Letter(contours, wide, place, angle, scale));
            }
            foreach (Letter letter in _letters) letter.AddEyes(random, Size);
        }

        /// <summary>The size of the font.</summary>
        public float Size { get; }
        public Solid Solid { get; private set; }
        /// <summary>A box round the word: the knife is inside it between the letters too.</summary>
        public Solid Outline { get; private set; }

        /// <param name="widest">The word is made smaller if it would be wider.</param>
        /// <param name="largest">Size of the font for a short word.</param>
        public static TitleWord Create(string text, float widest, float largest)
        {
            var word = new TitleWord(text, widest, largest);
            var all = new Solid { Body = word };
            foreach (Letter letter in word._letters) all.Append(letter.Make());
            word.Solid = all;
            word.Outline = Box(all.Bounds());
            return word;
        }

        /// <summary>The eyes do not count: their walls are flesh.</summary>
        public float Depth(Vector3 p)
        {
            float deepest = float.NegativeInfinity;
            foreach (Letter letter in _letters)
                if (letter.IsNear(p)) deepest = Mathf.Max(deepest, -letter.Plain(p));
            return float.IsNegativeInfinity(deepest) ? 0f : deepest;
        }

        static Solid Box(Bounds bounds)
        {
            var box = new Solid();
            for (int m = 0; m < 8; m++)
                box.AddVertex(new Vector3((m & 1) == 0 ? bounds.min.x : bounds.max.x, (m & 2) == 0 ? bounds.min.y : bounds.max.y, (m & 4) == 0 ? bounds.min.z : bounds.max.z), Vector3.zero);
            foreach ((int a, int b, int c, int d) in new[] { (0, 2, 3, 1), (4, 5, 7, 6), (0, 1, 5, 4), (2, 6, 7, 3), (0, 4, 6, 2), (1, 3, 7, 5) })
            {
                box.AddTriangle(a, b, c, Solid.Rind);
                box.AddTriangle(a, c, d, Solid.Rind);
            }
            return box;
        }

        /// <summary>One letter: its outline pulled into depth, with rounded edges and eyes.</summary>
        sealed class Letter
        {
            readonly List<Vector2[]> _outside = new(), _holes = new();
            readonly Rect _bounds;
            readonly List<Vector4> _eyes = new();

            public Letter(int[][] contours, float width, Vector2 place, float angle, float scale)
            {
                float cos = Mathf.Cos(angle) * scale, sin = Mathf.Sin(angle) * scale;
                Vector2 low = Vector2.positiveInfinity, high = Vector2.negativeInfinity;
                foreach (int[] contour in contours)
                {
                    var points = new Vector2[contour.Length / 2];
                    float area = 0f;
                    for (int i = 0; i < points.Length; i++)
                    {
                        float x = contour[i * 2] * 0.001f - width * 0.5f, y = contour[i * 2 + 1] * 0.001f;
                        points[i] = place + new Vector2(x * cos - y * sin, x * sin + y * cos);
                        low = Vector2.Min(low, points[i]);
                        high = Vector2.Max(high, points[i]);
                    }
                    for (int i = 0, j = points.Length - 1; i < points.Length; j = i++) area += points[j].x * points[i].y - points[i].x * points[j].y;
                    // A font draws what is filled clockwise.
                    (area < 0f ? _outside : _holes).Add(points);
                }
                _bounds = Rect.MinMaxRect(low.x, low.y, high.x, high.y);
            }

            // Round hollows in the front, some of them over the edge, never touching each other.
            public void AddEyes(System.Random random, float size)
            {
                float Next() => (float)random.NextDouble();
                int wanted = Mathf.RoundToInt(_bounds.width / size * 6f);
                for (int attempt = 0; attempt < 200 && _eyes.Count < wanted; attempt++)
                {
                    var at = new Vector2(Mathf.Lerp(_bounds.xMin, _bounds.xMax, Next()), Mathf.Lerp(_bounds.yMin, _bounds.yMax, Next()));
                    float radius = (0.04f + 0.055f * Next()) * size;
                    if (Flat(at) > -0.25f * radius) continue;
                    if (_eyes.Exists(e => (new Vector2(e.x, e.y) - at).magnitude < e.w + radius + 0.03f * size)) continue;
                    _eyes.Add(new Vector4(at.x, at.y, -HalfDepth - radius * 0.25f, radius));
                }
            }

            public bool IsNear(Vector3 p) => p.x > _bounds.xMin - 0.1f && p.x < _bounds.xMax + 0.1f;

            public Solid Make()
            {
                var middle = new Vector3(_bounds.center.x, _bounds.center.y, 0f);
                var half = new Vector3(_bounds.width * 0.5f, _bounds.height * 0.5f, HalfDepth) + Vector3.one * (Cell * 1.6f);
                System.Func<Vector3, float> field = p => Field(p + middle);
                Solid solid = ImplicitMesher.Create(field, half, Cell, false);
                for (int i = 0; i < solid.Positions.Count; i++)
                {
                    // The mesher keeps vertices off the grid corners, which leaves ripples: move them back to the surface.
                    Vector3 p = solid.Positions[i], normal = CheeseBody.Slope(p, field);
                    p -= normal * Mathf.Clamp(field(p), -Cell * 0.25f, Cell * 0.25f);
                    solid.Positions[i] = p + middle;
                    solid.RindNormals[i] = normal;
                    solid.Openness[i] = Openness(p + middle);
                }
                return solid;
            }

            // Darker at the bottom of an eye.
            float Openness(Vector3 p)
            {
                float open = 1f;
                foreach (Vector4 eye in _eyes)
                {
                    float away = ((Vector3)eye - p).magnitude / eye.w;
                    if (away < 1.15f) open = Mathf.Min(open, 1f - 0.45f * Mathf.Clamp01((p.z + HalfDepth) / (0.75f * eye.w)));
                }
                return open;
            }

            float Field(Vector3 p)
            {
                float field = Plain(p);
                foreach (Vector4 eye in _eyes)
                {
                    float wall = eye.w - ((Vector3)eye - p).magnitude, h = Mathf.Max(EdgeSoftness - Mathf.Abs(field - wall), 0f) / EdgeSoftness;
                    field = Mathf.Max(field, wall) + h * h * EdgeSoftness * 0.25f;
                }
                return field;
            }

            /// <summary>Without the eyes: negative inside.</summary>
            public float Plain(Vector3 p)
            {
                float side = Flat(new Vector2(p.x, p.y)) + Rounding, depth = Mathf.Abs(p.z) - HalfDepth + Rounding;
                return new Vector2(Mathf.Max(side, 0f), Mathf.Max(depth, 0f)).magnitude + Mathf.Min(Mathf.Max(side, depth), 0f) - Rounding;
            }

            // Strokes of one letter may overlap, as in У: each is measured on its own, then the nearest is taken.
            float Flat(Vector2 p)
            {
                float distance = float.PositiveInfinity;
                foreach (Vector2[] stroke in _outside) distance = Mathf.Min(distance, ToContour(stroke, p));
                foreach (Vector2[] hole in _holes) distance = Mathf.Max(distance, -ToContour(hole, p));
                return distance;
            }

            static float ToContour(Vector2[] points, Vector2 p)
            {
                float nearest = float.PositiveInfinity;
                bool inside = false;
                for (int i = 0, j = points.Length - 1; i < points.Length; j = i++)
                {
                    Vector2 a = points[j], b = points[i];
                    float ex = b.x - a.x, ey = b.y - a.y, wx = p.x - a.x, wy = p.y - a.y;
                    float t = Mathf.Clamp01((wx * ex + wy * ey) / Mathf.Max(ex * ex + ey * ey, 1e-12f)), dx = wx - ex * t, dy = wy - ey * t;
                    nearest = Mathf.Min(nearest, dx * dx + dy * dy);
                    if (a.y > p.y != b.y > p.y && wx < ex * wy / ey) inside = !inside;
                }
                nearest = Mathf.Sqrt(nearest);
                return inside ? -nearest : nearest;
            }
        }
    }
}
