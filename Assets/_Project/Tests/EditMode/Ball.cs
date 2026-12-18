using System.Collections.Generic;
using SliceALot.Core;
using UnityEngine;

namespace SliceALot.Tests
{
    /// <summary>A ball whose volume and halves are known exactly.</summary>
    static class Ball
    {
        public static Solid Create(int subdivisions, double volume)
        {
            var solid = new Solid();
            foreach (Vector3 p in new[] { Vector3.right, Vector3.up, Vector3.forward, Vector3.left, Vector3.down, Vector3.back })
                solid.AddVertex(p, p);
            foreach ((int a, int b, int c) in new[] { (0, 1, 2), (1, 3, 2), (3, 4, 2), (4, 0, 2), (1, 0, 5), (3, 1, 5), (4, 3, 5), (0, 4, 5) })
                solid.AddTriangle(a, b, c, Solid.Rind);
            for (int i = 0; i < subdivisions; i++) solid = Finer(solid);
            // Turned, so that no vertex lies exactly on the lines of the tests.
            Quaternion turn = Quaternion.Euler(11f, 23f, 37f);
            for (int i = 0; i < solid.Positions.Count; i++) solid.Positions[i] = solid.RindNormals[i] = turn * solid.Positions[i];
            solid.Transform(Vector3.zero, Mathf.Pow((float)(volume / solid.Volume()), 1f / 3f));
            return solid;
        }

        static Solid Finer(Solid solid)
        {
            var finer = new Solid();
            foreach (Vector3 p in solid.Positions) finer.AddVertex(p, p);
            var middles = new Dictionary<(int, int), int>();
            int Middle(int a, int b)
            {
                (int, int) key = a < b ? (a, b) : (b, a);
                if (middles.TryGetValue(key, out int index)) return index;
                Vector3 p = (solid.Positions[a] + solid.Positions[b]).normalized;
                return middles[key] = finer.AddVertex(p, p);
            }
            for (int i = 0; i < solid.Triangles.Count; i += 3)
            {
                int a = solid.Triangles[i], b = solid.Triangles[i + 1], c = solid.Triangles[i + 2];
                int ab = Middle(a, b), bc = Middle(b, c), ca = Middle(c, a);
                finer.AddTriangle(a, ab, ca, Solid.Rind);
                finer.AddTriangle(b, bc, ab, Solid.Rind);
                finer.AddTriangle(c, ca, bc, Solid.Rind);
                finer.AddTriangle(ab, bc, ca, Solid.Rind);
            }
            return finer;
        }
    }
}
