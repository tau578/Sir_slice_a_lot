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

        // The rims of the small craters are thin.
        const float Cell = 0.07f, MoonCell = 0.05f;

        public static Solid Create(ItemKind kind, int seed)
        {
            var random = new System.Random(seed);
            return kind switch
            {
                ItemKind.EvenCheese => CheeseGenerator.Create(seed, CheeseShape.Even),
                ItemKind.CrookedCheese => CheeseGenerator.Create(seed, CheeseShape.Default),
                ItemKind.Blanket => Fit(Blanket(random), new Vector3(1.9f, 0.8f, 1.5f)),
                ItemKind.RoundOne => RoundOne.Create(seed),
                ItemKind.Nugget => Fit(Nugget(random), new Vector3(1.95f, 1.25f, 1.25f)),
                ItemKind.Island => Fit(Island(random), new Vector3(1.9f, 1.5f, 1.9f)),
                ItemKind.Moon => Fit(Moon(random), new Vector3(1.15f, 1.15f, 1.15f), MoonRadius, MoonCell),
                _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
            };
        }

        static Solid Fit(Func<Vector3, float> field, Vector3 halfSize, float radius = Radius, float cell = Cell)
        {
            Solid solid = ImplicitMesher.Create(field, halfSize, cell);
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
        /// A long lump with one thick end, covered with knobs as a real nugget is, so that it does not look like one more cheese.
        /// The faces make a convex body and the knobs are low: the knife must not leave the silhouette halfway.
        /// </summary>
        static Func<Vector3, float> Nugget(System.Random random)
        {
            const int Faces = 24, Knobs = 18;
            // No knob reaches this far from the faces: beyond it only the sign matters, and counting further is a waste.
            const float Far = 0.5f;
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
            var knobs = new Vector4[Knobs];
            for (int i = 0; i < Knobs; i++)
            {
                float y = 1f - (2f * i + 1f) / Knobs, around = turn + 1f + 2.39996f * i, r = Mathf.Sqrt(1f - y * y);
                // Along the whole lump, and lower towards the thin end.
                float way = (i * 0.618f + Range(random, 0f, 0.2f)) % 1f * 0.8f, body = Mathf.Lerp(thickRadius, thinRadius, way);
                Vector3 side = (new Vector3(0.5f * y, r * Mathf.Cos(around), r * Mathf.Sin(around)) + 0.2f * Direction(random)).normalized;
                Vector3 knob = Vector3.Lerp(thick, thin, way) + side * (body * 0.84f);
                knobs[i] = new Vector4(knob.x, knob.y, knob.z, body * Range(random, 0.26f, 0.36f));
            }
            float a = Angle(random), b = Angle(random), c = Angle(random);
            return p =>
            {
                float nugget = float.NegativeInfinity;
                foreach (Vector4 face in faces)
                {
                    float outside = Vector3.Dot(p, face) - face.w;
                    if (outside > Far) return outside;
                    nugget = float.IsNegativeInfinity(nugget) ? outside : SmoothMax(nugget, outside, 0.1f);
                }
                if (nugget < -Far) return nugget;
                foreach (Vector4 knob in knobs) nugget = SmoothMin(nugget, (p - (Vector3)knob).magnitude - knob.w, 0.07f);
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

        /// <summary>A ball covered with craters that have raised rims, and one chipped place, half turned to the player.</summary>
        static Func<Vector3, float> Moon(System.Random random)
        {
            const int Craters = 26;
            var craters = new Vector4[Craters];
            float turn = Angle(random);
            for (int i = 0; i < Craters; i++)
            {
                // Spread evenly and then pushed aside, large ones among small ones: no side of the Moon is bare.
                float y = 1f - (2f * i + 1f) / Craters, around = turn + 2.39996f * i, r = Mathf.Sqrt(1f - y * y);
                Vector3 c = (new Vector3(r * Mathf.Cos(around), y, r * Mathf.Sin(around)) + 0.16f * Direction(random)).normalized;
                craters[i] = new Vector4(c.x, c.y, c.z, (i % 4) switch { 0 => Range(random, 0.32f, 0.4f), 2 => Range(random, 0.2f, 0.27f), _ => Range(random, 0.11f, 0.16f) });
            }
            Vector3 chip = new Vector3(Sign(random) * Range(random, 0.6f, 0.8f), Range(random, 0.3f, 0.6f), -0.55f).normalized * 1.5f;
            return p =>
            {
                Vector3 way = p.normalized;
                float floor = 0f, rim = 0f;
                foreach (Vector4 crater in craters)
                {
                    float far = (way - (Vector3)crater).magnitude / crater.w;
                    if (far > 1.6f) continue;
                    // A bowl with a flat floor and a steep wall; the rim is a ridge around it.
                    floor = Mathf.Max(floor, crater.w * 0.36f * Mathf.SmoothStep(0f, 1f, (1f - far) / 0.5f));
                    rim = Mathf.Max(rim, crater.w * 0.17f * Mathf.Exp(-(far - 1.08f) * (far - 1.08f) / 0.028f));
                }
                // One crater inside another breaks the rim of the older one.
                float moon = p.magnitude - 1f - rim * (1f - Mathf.Clamp01(floor / 0.05f)) + floor;
                return SmoothMax(moon * 0.8f, 0.79f - (p - chip).magnitude + 0.03f * Mathf.Sin(7f * p.x) * Mathf.Sin(6f * p.y + 2f * p.z), 0.04f);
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
