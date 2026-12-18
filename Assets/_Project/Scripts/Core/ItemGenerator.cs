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

        // A ball fills the frame much more than a ship of the same radius: the Moon would cover the text.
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
                ItemKind.Ship => Fit(Ship(random), new Vector3(2.1f, 1.5f, 0.8f)),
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

        /// <summary>The bow points along x. The stern castle, the masts and the sails make the stern half heavier.</summary>
        static Func<Vector3, float> Ship(System.Random random)
        {
            float castle = Range(random, 0.28f, 0.42f), mainMast = Range(random, -0.35f, -0.15f), foreMast = Range(random, 0.5f, 0.7f);
            float mainHeight = Range(random, 1.05f, 1.2f), foreHeight = Range(random, 0.8f, 0.95f);
            return p =>
            {
                float along = p.x / 1.45f;
                float bow = along > 0f ? 1f - along * along * along : 1f - 0.25f * along * along;
                float keel = -0.95f + 0.4f * Mathf.Pow(Mathf.Abs(along), 4f);
                float deck = -0.35f + 0.15f * along * along
                    + castle * Mathf.SmoothStep(0f, 1f, (-0.75f - p.x) / 0.08f)
                    + 0.14f * Mathf.SmoothStep(0f, 1f, (p.x - 0.95f) / 0.08f);
                float width = 0.1f + 0.4f * Mathf.Max(0f, bow) * Mathf.Sqrt(Mathf.Clamp01((p.y - keel) / 0.5f));
                float hull = SmoothMax(SmoothMax(Mathf.Abs(p.z) - width, p.y - deck, 0.05f),
                    SmoothMax(keel - p.y, Mathf.Abs(p.x) - 1.45f, 0.05f), 0.05f) * 0.8f;

                float rig = Mathf.Min(
                    Capsule(p, new Vector3(mainMast, -0.5f, 0f), new Vector3(mainMast, mainHeight, 0f), 0.085f),
                    Capsule(p, new Vector3(foreMast, -0.5f, 0f), new Vector3(foreMast, foreHeight, 0f), 0.08f));
                rig = Mathf.Min(rig, Capsule(p, new Vector3(1.2f, -0.3f, 0f), new Vector3(1.85f, 0f, 0f), 0.08f));
                rig = SmoothMin(rig, Sail(p, mainMast, mainHeight - 0.52f, 0.42f, 0.58f), 0.04f);
                rig = SmoothMin(rig, Sail(p, foreMast, foreHeight - 0.44f, 0.34f, 0.46f), 0.04f);
                return SmoothMin(hull, rig, 0.06f);
            };
        }

        static float Sail(Vector3 p, float mast, float middle, float halfHeight, float halfWidth)
        {
            float y = p.y - middle;
            float belly = 0.16f * (1f - y * y / (halfHeight * halfHeight)) * (1f - 0.5f * p.z * p.z / (halfWidth * halfWidth));
            return Slab(RoundedBox(new Vector2(y, p.z), new Vector2(halfHeight, halfWidth), 0.1f), p.x - mast - belly, 0.085f, 0.07f);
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

        static float Capsule(Vector3 p, Vector3 a, Vector3 b, float radius)
        {
            float t = Mathf.Clamp01(Vector3.Dot(p - a, b - a) / (b - a).sqrMagnitude);
            return (p - Vector3.Lerp(a, b, t)).magnitude - radius;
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
