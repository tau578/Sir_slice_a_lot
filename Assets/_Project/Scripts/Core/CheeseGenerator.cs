using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// A wheel of cheese by shape number: the same number always gives the same cheese, every other number
    /// a slightly different one. There are no hidden cavities: every eye is visible from outside.
    /// </summary>
    public static class CheeseGenerator
    {
        // The shape in its own units always fits this box: the wheel's radius is about 1.
        static readonly Vector3 HalfSize = new(1.3f, 0.95f, 1.3f);

        public static Solid Create(int seed, CheeseShape shape)
        {
            var body = new CheeseBody(new System.Random(seed), shape);
            // The scale is not known before the volume is: the wheel without the sliced sides and the eyes is close enough.
            float expected = Mathf.Pow(shape.volume / (2f * Mathf.PI * shape.flattening), 1f / 3f);
            float cell = shape.cell / expected;
            Solid solid = ImplicitMesher.Create(body.Field, HalfSize, cell, false);
            Finish(solid, body, cell * 0.2f);

            // Rotate around the centre of the bounds, not the centre of mass: otherwise a cut through
            // the centre of the screen would almost always divide the cheese equally.
            float scale = Mathf.Pow((float)(shape.volume / solid.Volume()), 1f / 3f);
            Vector3 offset = -solid.Bounds().center;
            solid.Transform(offset, scale);
            body.Follow(offset, scale);
            solid.Body = body;
            return solid;
        }

        // The mesher keeps vertices off the grid corners, which leaves ripples: move them back to the surface.
        static void Finish(Solid solid, CheeseBody body, float limit)
        {
            System.Func<Vector3, float> field = body.Field;
            for (int i = 0; i < solid.Positions.Count; i++)
            {
                Vector3 p = solid.Positions[i], normal = CheeseBody.Slope(p, field);
                solid.Positions[i] = p - normal * Mathf.Clamp(body.Field(p), -limit, limit);
                solid.RindNormals[i] = normal;
                solid.Openness[i] = body.Openness(solid.Positions[i], normal);
            }
            // Light changes sharply at the rim of an eye, and the triangles there would show.
            for (int pass = 0; pass < 2; pass++) SmoothOpenness(solid);
        }

        static void SmoothOpenness(Solid solid)
        {
            int count = solid.Openness.Count;
            var sum = new float[count];
            var parts = new int[count];
            for (int i = 0; i < solid.Triangles.Count; i += 3)
            {
                int a = solid.Triangles[i], b = solid.Triangles[i + 1], c = solid.Triangles[i + 2];
                float open = solid.Openness[a] + solid.Openness[b] + solid.Openness[c];
                sum[a] += open;
                sum[b] += open;
                sum[c] += open;
                parts[a] += 3;
                parts[b] += 3;
                parts[c] += 3;
            }
            for (int i = 0; i < count; i++) solid.Openness[i] = sum[i] / parts[i];
        }
    }
}
