using System;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// The round customer of order 7, who asks to be cut himself: docs/art/neverhood.md. One solid lump: no neck, arms pressed
    /// to the sides, hands on the belly, so the knife meets no gap. The player is at -z, as for the other items.
    /// </summary>
    public static class RoundOne
    {
        /// <summary>What a point of his surface belongs to, for the colours.</summary>
        public enum Part { Skin, Vest, Eye, Lips, Button, Peg }

        // From the mock-up's proportions to the size of the other items, and the middle of him in those proportions.
        const float Scale = 1.42f, Cell = 0.05f;
        static readonly Vector3 Middle = new(0f, 0.06f, -0.04f);

        readonly struct Lump
        {
            public readonly Part Part;
            public readonly float Blend;
            readonly Vector3 _centre, _size;

            public Vector3 Centre => _centre;
            public Vector3 Size => _size;

            public Lump(Part part, Vector3 centre, Vector3 size, float blend) => (Part, _centre, _size, Blend) = (part, centre, size, blend);

            public float Distance(Vector3 p)
            {
                Vector3 d = p - _centre;
                var near = new Vector3(d.x / _size.x, d.y / _size.y, d.z / _size.z);
                float a = near.magnitude, b = new Vector3(near.x / _size.x, near.y / _size.y, near.z / _size.z).magnitude;
                return a * (a - 1f) / Mathf.Max(b, 1e-4f);
            }
        }

        public static Solid Create(int seed)
        {
            Lump[] lumps = Lumps(seed);
            Solid solid = ImplicitMesher.Create(p =>
            {
                float all = lumps[0].Distance(p);
                for (int i = 1; i < lumps.Length; i++) all = SmoothMin(all, lumps[i].Distance(p), lumps[i].Blend);
                return all;
            }, new Vector3(1.25f, 1.4f, 0.95f), Cell);
            solid.Transform(-Middle, Scale);
            return solid;
        }

        /// <param name="point">In the coordinates of the solid with the same seed.</param>
        public static Part PartAt(int seed, Vector3 point) => PartAt(Lumps(seed), point);

        /// <summary>The same for many points of one solid.</summary>
        public static Func<Vector3, Part> Parts(int seed)
        {
            Lump[] lumps = Lumps(seed);
            return point => PartAt(lumps, point);
        }

        /// <summary>The left and the right eye: centre and radii, in the coordinates of the solid. The pupils are put on them separately.</summary>
        public static (Vector3 centre, Vector3 radii)[] Eyes(int seed)
        {
            Lump[] eyes = Array.FindAll(Lumps(seed), lump => lump.Part == Part.Eye);
            return Array.ConvertAll(eyes, eye => ((eye.Centre - Middle) * Scale, eye.Size * Scale));
        }

        static Part PartAt(Lump[] lumps, Vector3 point)
        {
            Vector3 p = point / Scale + Middle;
            var part = Part.Skin;
            float nearest = float.PositiveInfinity;
            foreach (Lump lump in lumps)
            {
                float distance = lump.Distance(p);
                if (distance >= nearest) continue;
                nearest = distance;
                part = lump.Part;
            }
            return part;
        }

        // Every one of him leans and bulges a little differently, or the same three lines would always be right.
        static Lump[] Lumps(int seed)
        {
            var random = new System.Random(seed);
            float Range(float min, float max) => min + (max - min) * (float)random.NextDouble();
            float head = Range(-0.09f, 0.09f), belly = Range(-0.07f, 0.07f), left = Range(0.9f, 1.18f), right = Range(0.9f, 1.18f);
            return new[]
            {
                new Lump(Part.Vest, new(belly, -0.42f, 0f), new(0.64f, 0.66f, 0.52f), 0f),
                new Lump(Part.Vest, new(0f, -0.92f, 0f), new(0.5f, 0.22f, 0.42f), 0.15f),
                // Shoulders up to the cheeks: without them a line down the side of the head comes out into the air.
                new Lump(Part.Vest, new(-0.46f, -0.02f, 0f), new(0.36f, 0.34f, 0.36f), 0.2f),
                new Lump(Part.Vest, new(0.46f, -0.02f, 0f), new(0.36f, 0.34f, 0.36f), 0.2f),
                new Lump(Part.Skin, new(head, 0.5f, 0f), new(0.6f, 0.5f, 0.45f), 0.24f),
                new Lump(Part.Skin, new(-0.7f, -0.26f, 0f), new Vector3(0.26f, 0.4f, 0.33f) * left, 0.12f),
                new Lump(Part.Skin, new(0.7f, -0.26f, 0f), new Vector3(0.26f, 0.4f, 0.33f) * right, 0.12f),
                new Lump(Part.Skin, new(-0.58f, -0.6f, -0.26f), new(0.24f, 0.2f, 0.24f), 0.12f),
                new Lump(Part.Skin, new(0.58f, -0.6f, -0.26f), new(0.24f, 0.2f, 0.24f), 0.12f),
                new Lump(Part.Skin, new(-0.32f, -0.72f, -0.47f), new(0.2f, 0.15f, 0.13f), 0.06f),
                new Lump(Part.Skin, new(0.32f, -0.72f, -0.47f), new(0.2f, 0.15f, 0.13f), 0.06f),
                new Lump(Part.Button, new(belly, -0.26f, -0.5f), new(0.19f, 0.19f, 0.09f), 0.02f),
                new Lump(Part.Lips, new(head, 0.2f, -0.4f), new(0.4f, 0.12f, 0.17f), 0.03f),
                new Lump(Part.Eye, new(head - 0.21f, 0.55f, -0.34f), new(0.26f, 0.26f, 0.22f), 0.02f),
                new Lump(Part.Eye, new(head + 0.29f, 0.56f, -0.34f), new(0.17f, 0.17f, 0.16f), 0.02f),
                // One eyelid is half down: he is bored.
                new Lump(Part.Skin, new(head - 0.2f, 0.75f, -0.32f), new(0.27f, 0.14f, 0.26f), 0.04f),
                new Lump(Part.Peg, new(head - 0.2f, 0.98f, 0f), new(0.09f, 0.2f, 0.09f), 0.04f),
                new Lump(Part.Peg, new(head + 0.02f, 1.02f, 0f), new(0.09f, 0.22f, 0.09f), 0.04f),
                new Lump(Part.Peg, new(head + 0.24f, 0.98f, 0f), new(0.09f, 0.2f, 0.09f), 0.04f)
            };
        }

        static float SmoothMin(float a, float b, float k)
        {
            if (k <= 0f) return Mathf.Min(a, b);
            float h = Mathf.Max(k - Mathf.Abs(a - b), 0f) / k;
            return Mathf.Min(a, b) - h * h * k * 0.25f;
        }
    }
}
