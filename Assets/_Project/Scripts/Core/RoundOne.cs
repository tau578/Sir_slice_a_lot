using System;
using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// The round customer of order 7, who asks to be cut himself: docs/art/neverhood.md. One closed lump: no neck, arms pressed
    /// to the sides, hands on the feet, so the knife meets no gap. The player is at -z, as for the other items.
    /// </summary>
    public static class RoundOne
    {
        /// <summary>What a point of his surface belongs to, for the colours.</summary>
        public enum Part { Skin, Vest, Eye, Lips, Tooth, Button, Hair }

        // From the mock-up's proportions to the size of the other items, and the middle of him in those proportions.
        const float Scale = 1.28f, Cell = 0.045f, Deep = 0.2f, Soft = 0.026f;
        static readonly Vector3 Middle = new(0f, 1.18f, -0.05f), Box = new(1.25f, 1.35f, 1.05f);

        /// <summary>A ball pulled out of shape, a ball with everything below a plane cut off, a sausage, a brick with round edges or a coin.</summary>
        enum Shape { Ball, Lid, Sausage, Brick, Coin }

        sealed class Lump
        {
            public Part Part;
            public Shape Shape;
            public float Blend;
            /// <summary>The centre, or one end of a sausage.</summary>
            public Vector3 A;
            /// <summary>The radii, the other end of a sausage, the half sides of a brick or the axis of a coin.</summary>
            public Vector3 B;
            /// <summary>The radii at the ends of a sausage; the radius and half the thickness of a coin; the height of the plane of a lid.</summary>
            public float R, S;

            Vector3 _middle;
            float _reach;

            public float Distance(Vector3 p)
            {
                Vector3 d = p - A;
                switch (Shape)
                {
                    case Shape.Ball: return Ball(d, B);
                    case Shape.Lid: return Mathf.Max(Ball(d, B), R + S * d.x - d.y);
                    case Shape.Sausage:
                    {
                        Vector3 along = B - A;
                        float t = Mathf.Clamp01(Vector3.Dot(d, along) / along.sqrMagnitude);
                        return (d - t * along).magnitude - Mathf.Lerp(R, S, t);
                    }
                    case Shape.Brick:
                    {
                        const float round = 0.03f;
                        var q = new Vector3(Mathf.Abs(d.x) - B.x + round, Mathf.Abs(d.y) - B.y + round, Mathf.Abs(d.z) - B.z + round);
                        return Vector3.Max(q, Vector3.zero).magnitude + Mathf.Min(Mathf.Max(q.x, Mathf.Max(q.y, q.z)), 0f) - round;
                    }
                    default:
                    {
                        float high = Vector3.Dot(d, B);
                        var q = new Vector2((d - high * B).magnitude - R, Mathf.Abs(high) - S);
                        return Vector2.Max(q, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f);
                    }
                }
            }

            /// <summary>A quick answer for the many small lumps: nearly every point is far from them.</summary>
            public bool IsFurther(Vector3 p, float limit)
            {
                float x = p.x - _middle.x, y = p.y - _middle.y, z = p.z - _middle.z, reach = _reach + limit;
                return reach < 0f || x * x + y * y + z * z > reach * reach;
            }

            public Lump Measured()
            {
                _middle = Shape == Shape.Sausage ? (A + B) * 0.5f : A;
                _reach = Shape switch
                {
                    Shape.Sausage => (B - A).magnitude * 0.5f + Mathf.Max(R, S),
                    Shape.Brick => B.magnitude,
                    Shape.Coin => R + S,
                    // The distance to a ball pulled out of shape is not exact, so it is never skipped.
                    _ => B.x == B.y && B.y == B.z ? B.x : float.PositiveInfinity
                };
                return this;
            }

            static float Ball(Vector3 d, Vector3 size)
            {
                var near = new Vector3(d.x / size.x, d.y / size.y, d.z / size.z);
                float a = near.magnitude, b = new Vector3(near.x / size.x, near.y / size.y, near.z / size.z).magnitude;
                return a * (a - 1f) / Mathf.Max(b, 1e-4f);
            }
        }

        public static Solid Create(int seed)
        {
            Lump[] lumps = Lumps(seed);
            Solid solid = ImplicitMesher.Create(p => Distance(lumps, p + Middle), Box, Cell);
            solid.Transform(Vector3.zero, Scale);
            return solid;
        }

        /// <summary>For the colour of a point in the coordinates of the solid with the same seed: the part it belongs to, the one next to it,
        /// and how much of the next one is mixed in, up to a half on the border. Without the mix the borders follow the triangles.</summary>
        public static Func<Vector3, (Part part, Part next, float mix)> Parts(int seed)
        {
            Lump[] lumps = Lumps(seed);
            var near = new float[Enum.GetValues(typeof(Part)).Length];
            return point =>
            {
                Vector3 p = point / Scale + Middle;
                Array.Fill(near, float.PositiveInfinity);
                foreach (Lump lump in lumps) near[(int)lump.Part] = Mathf.Min(near[(int)lump.Part], lump.Distance(p));
                int first = 0, second = -1;
                for (int i = 1; i < near.Length; i++)
                    if (near[i] < near[first]) (first, second) = (i, first);
                    else if (second < 0 || near[i] < near[second]) second = i;
                return ((Part)first, (Part)second, 0.5f * Mathf.Clamp01(1f - (near[second] - near[first]) / Soft));
            };
        }

        /// <summary>The left and the right eye: centre and radius, in the coordinates of the solid. The pupils are put on them separately.</summary>
        public static (Vector3 centre, float radius)[] Eyes(int seed)
        {
            Lump[] eyes = Array.FindAll(Lumps(seed), lump => lump.Part == Part.Eye);
            return Array.ConvertAll(eyes, eye => ((eye.A - Middle) * Scale, eye.B.x * Scale));
        }

        /// <summary>The holes of the buttons, two in each: the place on the surface, the way out of it and the radius. Too small for the mesh.</summary>
        public static List<(Vector3 place, Vector3 outward, float radius)> ButtonHoles(int seed)
        {
            var holes = new List<(Vector3, Vector3, float)>();
            foreach (Lump button in Lumps(seed))
            {
                if (button.Part != Part.Button) continue;
                Vector3 aside = Vector3.Cross(Vector3.up, button.B).normalized * (button.R * 0.32f);
                foreach (int side in new[] { -1, 1 })
                    holes.Add(((button.A + button.S * button.B + side * aside - Middle) * Scale, button.B, 0.15f * button.R * Scale));
            }
            return holes;
        }

        static float Distance(IList<Lump> lumps, Vector3 p)
        {
            float all = lumps[0].Distance(p);
            for (int i = 1; i < lumps.Count; i++)
            {
                // Deep inside only the sign matters.
                if (all < -Deep) return all;
                if (!lumps[i].IsFurther(p, all + lumps[i].Blend)) all = SmoothMin(all, lumps[i].Distance(p), lumps[i].Blend);
            }
            return all;
        }

        // Every one of him leans and bulges a little differently, or the same three lines would always be right.
        static Lump[] Lumps(int seed)
        {
            var random = new System.Random(seed);
            float Range(float min, float max) => min + (max - min) * (float)random.NextDouble();
            float head = Range(-0.09f, 0.09f), belly = Range(-0.07f, 0.07f);
            float[] arm = { Range(0.9f, 1.15f), Range(0.9f, 1.15f) };
            var lumps = new List<Lump>();

            void Ball(Part part, Vector3 centre, Vector3 size, float blend) => lumps.Add(new Lump { Part = part, A = centre, B = size, Blend = blend });
            void Rope(Part part, float blend, float join, params (float x, float y, float z, float r)[] points)
            {
                for (int i = 1; i < points.Length; i++)
                {
                    var (a, b) = (points[i - 1], points[i]);
                    lumps.Add(new Lump { Part = part, Shape = Shape.Sausage, A = new(a.x, a.y, a.z), B = new(b.x, b.y, b.z), R = a.r, S = b.r, Blend = i == 1 ? blend : join });
                }
            }

            Ball(Part.Vest, new(belly, 0.76f, 0f), new(0.84f, 0.74f, 0.62f), 0f);
            Ball(Part.Vest, new(0f, 1.18f, 0f), new(0.78f, 0.4f, 0.5f), 0.2f);
            List<Lump> vest = lumps.ConvertAll(lump => lump.Measured());

            Ball(Part.Skin, new(head, 1.62f, 0f), new(0.72f, 0.48f, 0.5f), 0.14f);
            Ball(Part.Skin, new(head, 1.8f, 0.02f), new(0.56f, 0.42f, 0.46f), 0.15f);
            foreach (int s in new[] { -1, 1 })
            {
                float thick = arm[(s + 1) / 2];
                Rope(Part.Skin, 0.14f, 0.05f, (s * 0.66f, 1.16f, 0f, 0.2f * thick), (s * 0.84f, 0.8f, -0.1f, 0.18f * thick), (s * 0.82f, 0.5f, -0.34f, 0.16f * thick), (s * 0.68f, 0.4f, -0.5f, 0.15f * thick));
                // The folded leg with the foot, and the hand that lies on it.
                Ball(Part.Skin, new(s * 0.5f, 0.2f, -0.36f), new(0.36f, 0.2f, 0.34f), 0.1f);
                Ball(Part.Skin, new(s * 0.6f, 0.37f, -0.56f), new(0.19f, 0.13f, 0.14f), 0.05f);
                for (int finger = -1; finger <= 1; finger++)
                    Rope(Part.Skin, 0.01f, 0.02f, (s * (0.56f + 0.125f * finger), 0.32f + 0.03f * finger, -0.64f, 0.064f), (s * (0.47f + 0.135f * finger), 0.16f + 0.03f * finger, -0.7f, 0.056f));
                Rope(Part.Skin, 0.03f, 0.03f, (s * 0.54f, 0.43f, -0.58f, 0.062f), (s * 0.44f, 0.5f, -0.6f, 0.052f));
            }

            // Straight up: air under a bent lock would end the cut too early, and its tip would fall off as a crumb.
            Rope(Part.Hair, 0.01f, 0.01f, (head - 0.22f, 2.06f, -0.02f, 0.1f), (head - 0.23f, 2.3f, -0.02f, 0.08f));
            Rope(Part.Hair, 0.01f, 0.01f, (head, 2.12f, -0.02f, 0.1f), (head + 0.01f, 2.44f, -0.02f, 0.08f));
            Rope(Part.Hair, 0.01f, 0.01f, (head + 0.23f, 2.06f, -0.02f, 0.1f), (head + 0.24f, 2.24f, -0.02f, 0.08f));

            // Both lids are half down: he is bored.
            foreach ((float x, float r, float down, float tilt) in new[] { (-0.25f, 0.29f, 0.02f, -0.05f), (0.28f, 0.2f, 0.075f, 0.1f) })
            {
                var eye = new Vector3(head + x, 1.82f, -0.38f);
                Ball(Part.Eye, eye, Vector3.one * r, 0.01f);
                lumps.Add(new Lump { Part = Part.Skin, Shape = Shape.Lid, A = eye, B = Vector3.one * (r + 0.055f), R = down, S = tilt, Blend = 0.02f });
            }

            // Two fat lips wider than the face; the upper one has a dip in the middle.
            const int Steps = 8;
            foreach (int s in new[] { 1, -1 })
            {
                var line = new (float, float, float, float)[Steps + 1];
                for (int i = 0; i <= Steps; i++)
                {
                    float t = 2f * i / Steps - 1f, open = 1f - t * t * t * t, dip = s > 0 ? 0.045f * Mathf.Exp(-t * t / 0.03f) : 0f;
                    line[i] = (head + 0.62f * t, 1.39f - 0.06f * t * t + (s > 0 ? 0.1f : -0.125f) * open - dip, -0.52f + 0.3f * t * t - (s < 0 ? 0.03f : 0f), (s > 0 ? 0.105f : 0.125f) * (0.62f + 0.38f * open));
                }
                Rope(Part.Lips, 0.005f, 0.005f, line);
            }
            lumps.Add(new Lump { Part = Part.Tooth, Shape = Shape.Brick, A = new(head + 0.19f, 1.34f, -0.64f), B = new(0.08f, 0.11f, 0.07f), Blend = 0.005f });

            // Four buttons in two rows, flat on the vest.
            foreach (float y in new[] { 1.02f, 0.68f })
                foreach (int s in new[] { -1, 1 })
                {
                    Vector3 place = new(belly + s * 0.26f, y, -1f);
                    for (int i = 0; i < 40; i++) place.z += Mathf.Max(Distance(vest, place), 0f) * 0.8f;
                    Vector3 outward = Slope(vest, place);
                    lumps.Add(new Lump { Part = Part.Button, Shape = Shape.Coin, A = place, B = outward, R = 0.145f, S = 0.065f, Blend = 0.005f });
                }
            return lumps.ConvertAll(lump => lump.Measured()).ToArray();
        }

        static Vector3 Slope(IList<Lump> lumps, Vector3 p)
        {
            float Along(Vector3 axis) => Distance(lumps, p + axis * 0.03f) - Distance(lumps, p - axis * 0.03f);
            return new Vector3(Along(Vector3.right), Along(Vector3.up), Along(Vector3.forward)).normalized;
        }

        static float SmoothMin(float a, float b, float k)
        {
            if (k <= 0f) return Mathf.Min(a, b);
            float h = Mathf.Max(k - Mathf.Abs(a - b), 0f) / k;
            return Mathf.Min(a, b) - h * h * k * 0.25f;
        }
    }
}
