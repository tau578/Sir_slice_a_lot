using System;
using SliceALot.Core;
using SliceALot.Game;
using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>The colours of everything that is cut and is not cheese: by the point of the whole item, so they stay in place when it is cut.</summary>
    public static class ItemPaint
    {
        static readonly int Seed = Shader.PropertyToID("_Seed");
        static readonly Color32[] Patches = { Hex(0xC8402F), Hex(0x2F6FB0), Hex(0xEFE3C6), Hex(0x5E9A45), Hex(0x8E62A8), Hex(0xD98A35) };

        public static void Paint(CheesePiece piece, ItemKind kind, int seed, float clayScale)
        {
            Mesh mesh = piece.GetComponent<MeshFilter>().sharedMesh;
            Solid solid = piece.Solid;
            Vector3[] points = mesh.vertices;
            var colours = new Color32[points.Length];
            var open = new Vector2[points.Length];
            Func<Vector3, Vector3, Color32> outside = Outside(kind, seed);
            Color32 inside = Inside(kind);
            for (int i = 0; i < points.Length; i++)
            {
                // After the points of the solid come the ones of the cuts.
                bool cut = i >= solid.Positions.Count;
                colours[i] = cut ? inside : outside(points[i] + piece.Center, solid.RindNormals[i]);
                open[i] = Vector2.right;
            }
            mesh.colors32 = colours;
            mesh.uv = open;
            // The bumps stay in place too.
            var block = new MaterialPropertyBlock();
            block.SetVector(Seed, piece.Center * clayScale);
            piece.GetComponent<MeshRenderer>().SetPropertyBlock(block);
        }

        static Color32 Inside(ItemKind kind) => kind switch
        {
            ItemKind.Blanket => Hex(0xF3E6C8),
            ItemKind.Nugget => Hex(0xF7AE22),
            ItemKind.Island => Hex(0x7A4C30),
            ItemKind.Moon => Hex(0xF0C24A),
            _ => Hex(0xEAD2A2)
        };

        static Func<Vector3, Vector3, Color32> Outside(ItemKind kind, int seed)
        {
            switch (kind)
            {
                case ItemKind.Blanket:
                    return (p, _) => Patches[Wrap(Mathf.FloorToInt(p.x / 0.52f) * 2 + Mathf.FloorToInt(p.z / 0.52f) * 3 + seed, Patches.Length)];
                case ItemKind.Nugget:
                    return (p, _) => Color32.Lerp(Hex(0xD07C0C), Hex(0xF6AE26), Mathf.PerlinNoise(p.x * 1.6f + 9f, p.y * 1.6f + p.z * 1.1f + 9f));
                case ItemKind.Island:
                    return (p, n) => n.y < -0.35f ? Hex(0x6B4330)
                        : p.y > 0.62f ? Hex(0xF4F1E8)
                        : p.y > 0.2f ? Hex(0x8C8078)
                        : n.y < 0.45f && p.y < -0.25f ? Hex(0xD9B677)
                        : new Vector2(p.x, p.z).magnitude > 1.42f ? Hex(0xE3C486) : Hex(0x5F9440);
                case ItemKind.Moon:
                    // By the distance from the centre: the rims are light, the floors of the craters dark, and the chip shows the cheese.
                    return (p, _) =>
                    {
                        float high = p.magnitude;
                        Color32 stone = Color32.Lerp(Hex(0xE6CC84), Hex(0xB4945C), Mathf.SmoothStep(0f, 1f, Mathf.PerlinNoise(p.x * 1.1f + seed % 50 + 9f, p.y * 1.1f + p.z * 0.9f + 9f) * 2.2f - 0.6f));
                        Color32 ground = high > 1.37f ? Color32.Lerp(stone, Hex(0xFFF0C0), Mathf.InverseLerp(1.37f, 1.42f, high))
                            : Color32.Lerp(Hex(0x6E5436), stone, Mathf.InverseLerp(1.22f, 1.35f, high));
                        return Color32.Lerp(Hex(0xF0B42E), ground, Mathf.InverseLerp(1.12f, 1.15f, high));
                    };
                default:
                    Func<Vector3, (RoundOne.Part part, RoundOne.Part next, float mix)> parts = RoundOne.Parts(seed);
                    return (p, _) =>
                    {
                        (RoundOne.Part part, RoundOne.Part next, float mix) = parts(p);
                        return Color32.Lerp(ColourOf(part), ColourOf(next), mix);
                    };
            }
        }

        // The same as in Source~/sculpt_round.py: his pieces grow into figures made there.
        static Color32 ColourOf(RoundOne.Part part) => part switch
        {
            RoundOne.Part.Vest => Hex(0xE0761C),
            RoundOne.Part.Eye => Glossy(0xF6F0E2),
            RoundOne.Part.Lips => Hex(0xC93422),
            RoundOne.Part.Tooth => Hex(0xF3ECDA),
            RoundOne.Part.Button => Hex(0x73389A),
            RoundOne.Part.Hair => Hex(0x3B2018),
            _ => Hex(0xEBCB9C)
        };

        static int Wrap(int i, int count) => (i % count + count) % count;

        // The alpha is the kind of surface for ClayPart.shader: 0 is clay, 255 is a glossy eye.
        static Color32 Hex(int rgb) => new((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 0);

        static Color32 Glossy(int rgb) => new((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
    }
}
