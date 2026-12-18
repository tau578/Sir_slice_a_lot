using System;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// Everything the player cuts, by kind and number: the same number always gives the same shape.
    /// Each item is one solid closed piece with no hidden cavities, and y points up.
    /// </summary>
    public static class ItemGenerator
    {
        /// <summary>The largest distance from the centre to a point: any item fits the frame at any rotation.</summary>
        public const float Radius = 1.8f;

        // A ball fills the frame much more than a flat item of the same radius: the Moon would cover the text.
        const float MoonRadius = 1.45f;

        const float Cell = 0.07f;

        static CheeseShape EvenCheese => new()
        {
            subdivisions = 5,
            flattening = 0.75f,
            taper = 0.1f,
            lumpiness = 0.06f,
            dents = 3,
            dentDepth = 0.06f,
            volume = 4.2f
        };

        public static Solid Create(ItemKind kind, int seed)
        {
            var random = new System.Random(seed);
            return kind switch
            {
                ItemKind.EvenCheese => CheeseGenerator.Create(seed, EvenCheese),
                ItemKind.CrookedCheese => CheeseGenerator.Create(seed, CheeseShape.Default),
                ItemKind.Blanket => Fit(Blanket(random), new Vector3(1.9f, 0.8f, 1.5f)),
                ItemKind.Nugget => Fit(Nugget(random), new Vector3(1.7f, 1.1f, 1.1f)),
                ItemKind.Island => Fit(Island(random), new Vector3(1.9f, 1.5f, 1.9f)),
                ItemKind.Galaxy => Fit(Galaxy(random), new Vector3(2.1f, 0.6f, 2.1f)),
                ItemKind.Moon => Fit(Moon(random), new Vector3(1.1f, 1.1f, 1.1f), MoonRadius),
                _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
            };
        }

        static Solid Fit(Func<Vector3, float> field, Vector3 halfSize, float radius = Radius)
        {
            Solid solid = ImplicitMesher.Create(field, halfSize, Cell);
            Vector3 center = solid.Bounds().center;
            float farthest = 0f;
            foreach (Vector3 p in solid.Positions) farthest = Mathf.Max(farthest, (p - center).magnitude);
            solid.Transform(-center, radius / farthest);
            return solid;
        }

        /// <summary>A thick sheet with folds; one corner is turned over, so half the area is not half the blanket.</summary>
        static Func<Vector3, float> Blanket(System.Random random)
        {
            float a = Angle(random), b = Angle(random), c = Angle(random), d = Angle(random);
            float cornerX = Sign(random), cornerZ = Sign(random), fold = Range(random, 0.75f, 1.05f);
            return p =>
            {
                // The outline: a rounded rectangle pulled out of shape.
                float x = p.x + 0.12f * Mathf.Sin(2.1f * p.z + a), z = p.z + 0.12f * Mathf.Sin(1.7f * p.x + b);
                float edge = RoundedBox(new Vector2(x, z), new Vector2(1.45f, 1.05f), 0.25f);
                float height = 0.17f * Mathf.Sin(1.8f * p.x + 0.9f * p.z + c) + 0.09f * Mathf.Sin(3.3f * p.z - 1.2f * p.x + d);
                float wrinkle = Mathf.Max(0f, Mathf.Sin(4.2f * p.x + 2.2f * p.z + b));
                float half = 0.12f + 0.06f * wrinkle;
                float turned = Mathf.SmoothStep(0f, 1f, (cornerX * p.x + cornerZ * p.z - fold) / 0.15f);
                half += 0.11f * turned;
                return Slab(edge, p.y - height - 0.11f * turned, half, 0.1f);
            };
        }

        /// <summary>
        /// A long lump with flat faces and one thick end, so that it does not look like one more cheese.
        /// The faces make a convex body and the dents are shallow: the knife must not leave the silhouette halfway.
        /// </summary>
        static Func<Vector3, float> Nugget(System.Random random)
        {
            const int Faces = 24;
            Vector3 thick = new Vector3(-0.75f, 0f, 0f), thin = new Vector3(1.4f, Range(random, -0.3f, 0.3f), Range(random, -0.3f, 0.3f));
            float thickRadius = Range(random, 0.8f, 0.9f), thinRadius = Range(random, 0.05f, 0.12f), turn = Angle(random);
            var faces = new Vector4[Faces];
            for (int i = 0; i < Faces; i++)
            {
                // Spread evenly and then pushed aside: there are no bare sides and no pattern.
                float y = 1f - (2f * i + 1f) / Faces, around = turn + 2.39996f * i, r = Mathf.Sqrt(1f - y * y);
                Vector3 normal = (new Vector3(r * Mathf.Cos(around), y, r * Mathf.Sin(around)) + 0.25f * Direction(random)).normalized;
                float reach = Mathf.Max(Vector3.Dot(normal, thick) + thickRadius, Vector3.Dot(normal, thin) + thinRadius);
                faces[i] = new Vector4(normal.x, normal.y, normal.z, reach * Range(random, 0.86f, 1f));
            }
            float a = Angle(random), b = Angle(random), c = Angle(random);
            return p =>
            {
                float nugget = float.NegativeInfinity;
                foreach (Vector4 face in faces)
                {
                    float outside = Vector3.Dot(p, face) - face.w;
                    nugget = float.IsNegativeInfinity(nugget) ? outside : SmoothMax(nugget, outside, 0.06f);
                }
                return nugget + 0.035f * Mathf.Sin(4.1f * p.x + a) * Mathf.Sin(4.7f * p.y + b) * Mathf.Sin(4.4f * p.z + c);
            };
        }

        /// <summary>The mountain stands off centre: the flat side needs much more land to be fair.</summary>
        static Func<Vector3, float> Island(System.Random random)
        {
            float a = Angle(random), b = Angle(random), c = Angle(random), side = Angle(random);
            var mountain = new Vector2(Mathf.Cos(side), Mathf.Sin(side)) * Range(random, 0.4f, 0.6f);
            float hillSide = side + Range(random, 1.9f, 2.6f);
            var hill = new Vector2(Mathf.Cos(hillSide), Mathf.Sin(hillSide)) * 0.75f;
            float height = Range(random, 1.15f, 1.35f);
            return p =>
            {
                var ground = new Vector2(p.x, p.z);
                float r = ground.magnitude, angle = Mathf.Atan2(p.z, p.x);
                float coast = 1.35f + 0.13f * Mathf.Sin(2f * angle + a) + 0.1f * Mathf.Sin(3f * angle + b) + 0.05f * Mathf.Sin(5f * angle + c);
                float inland = Mathf.SmoothStep(0f, 1f, (coast - r) / 0.5f);
                float top = 0.08f + inland * (0.1f
                    + height * Mathf.Exp(-(ground - mountain).sqrMagnitude / 0.17f)
                    + 0.4f * Mathf.Exp(-(ground - hill).sqrMagnitude / 0.09f));
                float bottom = -0.14f - 0.3f * Mathf.SmoothStep(0f, 1f, (coast - r) / 1f);
                return Slab(r - coast, p.y - (top + bottom) * 0.5f, (top - bottom) * 0.5f, 0.1f) * 0.7f;
            };
        }

        /// <summary>A lopsided disc with two raised arms. It has no real gaps: one cut must not leave loose pieces.</summary>
        static Func<Vector3, float> Galaxy(System.Random random)
        {
            float start = Angle(random), heavy = Angle(random), side = Angle(random);
            Vector2 core = new Vector2(Mathf.Cos(side), Mathf.Sin(side)) * 0.28f;
            return p =>
            {
                Vector2 ground = new Vector2(p.x, p.z) - core;
                float r = ground.magnitude, angle = Mathf.Atan2(ground.y, ground.x);
                float arm = 0.5f + 0.5f * Mathf.Cos(2f * (angle - start) - 5f * Mathf.Log(r + 0.25f));
                // One side is wider, thicker and has a fatter arm: otherwise any line through the middle would be fair.
                float weight = 1f + 0.55f * Mathf.Cos(angle - heavy);
                float rim = 1.25f + 0.3f * Mathf.Cos(angle - heavy) + 0.3f * (arm - 0.5f) * Mathf.SmoothStep(0f, 1f, r);
                float half = 0.14f + 0.08f * Mathf.Cos(angle - heavy) * Mathf.SmoothStep(0f, 1f, r) + 0.28f * Mathf.Exp(-r * r / 0.09f)
                    + 0.15f * arm * arm * weight * Mathf.SmoothStep(0f, 1f, r / 0.4f);
                return Slab(r - rim, p.y, half, 0.09f) * 0.7f;
            };
        }

        /// <summary>A ball with craters and a large chipped area.</summary>
        static Func<Vector3, float> Moon(System.Random random)
        {
            var craters = new Vector4[12];
            for (int i = 0; i < craters.Length; i++)
            {
                float radius = Range(random, 0.14f, 0.36f);
                Vector3 c = Direction(random) * (1f + radius * 0.5f);
                craters[i] = new Vector4(c.x, c.y, c.z, radius);
            }
            Vector3 chip = Direction(random) * 1.45f;
            return p =>
            {
                float moon = p.magnitude - 1f;
                foreach (Vector4 crater in craters)
                    moon = SmoothMax(moon, crater.w - (p - (Vector3)crater).magnitude, 0.04f);
                return SmoothMax(moon, 0.85f - (p - chip).magnitude + 0.04f * Mathf.Sin(7f * p.x) * Mathf.Sin(6f * p.y + 2f * p.z), 0.04f);
            };
        }

        /// <summary>A layer of the given thickness inside an outline, with a round edge.</summary>
        static float Slab(float outsideOutline, float fromMiddle, float halfThickness, float rounding)
        {
            float x = outsideOutline + rounding, y = Mathf.Abs(fromMiddle) - halfThickness + rounding;
            return new Vector2(Mathf.Max(x, 0f), Mathf.Max(y, 0f)).magnitude + Mathf.Min(Mathf.Max(x, y), 0f) - rounding;
        }

        static float RoundedBox(Vector2 p, Vector2 half, float rounding)
        {
            float x = Mathf.Abs(p.x) - half.x + rounding, y = Mathf.Abs(p.y) - half.y + rounding;
            return new Vector2(Mathf.Max(x, 0f), Mathf.Max(y, 0f)).magnitude + Mathf.Min(Mathf.Max(x, y), 0f) - rounding;
        }

        static float SmoothMin(float a, float b, float k)
        {
            float h = Mathf.Max(k - Mathf.Abs(a - b), 0f) / k;
            return Mathf.Min(a, b) - h * h * k * 0.25f;
        }

        static float SmoothMax(float a, float b, float k) => -SmoothMin(-a, -b, k);

        static float Range(System.Random random, float min, float max) => min + (max - min) * (float)random.NextDouble();

        static float Angle(System.Random random) => Range(random, 0f, Mathf.PI * 2f);

        static float Sign(System.Random random) => random.Next(2) == 0 ? -1f : 1f;

        static Vector3 Direction(System.Random random)
        {
            float z = Range(random, -1f, 1f), angle = Angle(random), r = Mathf.Sqrt(1f - z * z);
            return new Vector3(r * Mathf.Cos(angle), r * Mathf.Sin(angle), z);
        }
    }
}
