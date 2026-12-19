using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using static SliceALot.Stage.Editor.ClaySculptor;

/// <summary>
/// The receipt, the slip of the credits, the bit of receipt after an order, the boards of the Wall of Fame and the dawn sky of the main menu.
/// The letters on them are UI Toolkit: Menu.uxml, Final.uxml, Counter.uxml. Places: docs/art/main-menu.md and docs/art/leaderboard.md,
/// in pixels of the mock-ups, 1280 x 720. Runs in the open editor, before Game.Build:
/// unity command script run --file "Assets/_Project/Stage/Source~/Papers.cs" --entry Papers.Build
/// </summary>
public static class Papers
{
    const string MeshFolder = "Assets/_Project/Stage/Meshes";
    const string Paper = "#F1E2BE", Slate = "#2C3A66", Red = "#D8452E", Rope = "#8F97C4";

    static StringBuilder _log;

    public static string Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "The editor is busy, try later";
        _log = new StringBuilder();
        Sheet("Receipt", 364f, 704f, 2.2f, 8, 22.6f);
        Sheet("Order Slip", 150f, 40f, 2.04f, 7, 8f);
        Sheet("Credits Slip", 308f, 240f, 2f, 0, 0f);
        Sky();

        Things = new List<Thing>();
        World();
        Board("Best Games Board", 232f, 274f, 0.05f, 72f, 62f);
        Board("Wall of Fame", 456f, 428f, 0.1f, 170f, 84f);
        Begin("Best Games Strip", "Best Games Strip", Vector3.zero, 0.05f, false, V(0, 0, -1));
        Add(Kind.Box, Vector3.zero, V(Units(104f, -0.2f) - 0.03f, Units(21f, -0.2f) - 0.03f, 0.01f), Red, 0.03f);
        foreach (Thing thing in Things)
        {
            Mesh mesh = Saved(thing.Name);
            Shape shape = Sculpt(thing, thing.Lumps);
            Fill(mesh, shape, thing.Pivot);
            Finish(mesh, thing.Name);
        }
        AssetDatabase.SaveAssets();
        return _log.ToString();
    }

    // Pixels of the mock-up at this depth in its units.
    static float Units(float pixels, float z) => pixels * (10.6f - z) / 1454f;

    // A slab that hangs on two ropes; the middle of the slab is the pivot.
    static void Board(string name, float width, float height, float round, float ropes, float ropeLength)
    {
        const float z = -0.3f;
        float w = Units(width, z) * 0.5f, h = Units(height, z) * 0.5f, x = Units(ropes, z);
        Begin(name, name, Vector3.zero, 0.07f, true, V(0, 0, -1));
        Add(Kind.Box, Vector3.zero, V(w - round, h - round, 0.02f), Slate, round);
        // Far above the window: the board comes down on them.
        foreach (int e in new[] { -1, 1 }) Segment(V(e * x, h - 0.06f, 0f), V(e * x, h + Units(ropeLength, z) + 4.5f, 0f), 0.022f, 0.022f, Rope);
    }

    // Paper is flat and its teeth are sharp, so it is a net, not a lump. A little uneven, as everything made by hand.
    static void Sheet(string name, float width, float height, float z, int teeth, float toothHeight)
    {
        float w = Units(width, z), h = Units(height, z), tooth = Units(toothHeight, z);
        int nx = Mathf.Max(teeth * 4, Mathf.CeilToInt(w / 0.05f)), ny = Mathf.CeilToInt(h / 0.05f);
        var shape = new Shape();
        Color32 colour = Parse(Paper);
        Vector3 Point(float u, float v)
        {
            float x = (u - 0.5f) * w, y = (0.5f - v) * h;
            // The last row goes along the teeth.
            if (v >= 1f && teeth > 0)
            {
                float t = u * teeth % 1f;
                y -= tooth * (1f - Mathf.Abs(2f * t - 1f));
            }
            float edge = Mathf.Max(Mathf.Abs(u - 0.5f), Mathf.Abs(v - 0.5f)) * 2f;
            x += 0.012f * Mathf.Sin(y * 5.1f + w) + 0.006f * Mathf.Sin(y * 17f);
            if (v <= 0f || v >= 1f && teeth == 0) y += 0.012f * Mathf.Sin(x * 6.3f + h);
            float bend = 0.014f * Mathf.Sin(x * 3.1f + y * 2.3f) + 0.01f * Mathf.Sin(y * 5.7f - x * 4.1f) - 0.05f * Mathf.Pow(edge, 8f);
            return V(x, y, bend);
        }
        for (int j = 0; j <= ny; j++)
            for (int i = 0; i <= nx; i++)
            {
                float u = i / (float)nx, v = j / (float)ny;
                const float e = 0.002f;
                Vector3 p = Point(u, v), across = Point(Mathf.Min(u + e, 1f), Mathf.Min(v, 0.999f)) - Point(Mathf.Max(u - e, 0f), Mathf.Min(v, 0.999f)),
                    down = Point(u, Mathf.Min(v + e, 0.999f)) - Point(u, Mathf.Max(Mathf.Min(v, 0.999f) - e, 0.001f));
                shape.Vertices.Add(p);
                shape.Normals.Add(Vector3.Cross(down.normalized, across.normalized).normalized);
                shape.Colours.Add(colour);
                shape.Open.Add(new Vector2(1f, 0f));
            }
        Net(shape, nx, ny);
        Mesh mesh = Saved(name);
        Fill(mesh, shape, Vector3.zero);
        Finish(mesh, name);
    }

    // The colours come from DawnSky.cs, so the rows must be close to each other.
    static void Sky()
    {
        const int nx = 2, ny = 40;
        var shape = new Shape();
        for (int j = 0; j <= ny; j++)
            for (int i = 0; i <= nx; i++)
            {
                shape.Vertices.Add(V((i / (float)nx - 0.5f) * 30f, 8f - 11f * j / ny, 0f));
                shape.Normals.Add(V(0, 0, 1));
                shape.Colours.Add(Parse("#C79BB0"));
                shape.Open.Add(new Vector2(1f, 0f));
            }
        Net(shape, nx, ny);
        Mesh mesh = Saved("Dawn Sky");
        Fill(mesh, shape, Vector3.zero);
        Finish(mesh, "Dawn Sky", false);
    }

    // Rows go down, columns to the right; seen from the player, as the sculptor lists them.
    static void Net(Shape shape, int nx, int ny)
    {
        for (int j = 0; j < ny; j++)
            for (int i = 0; i < nx; i++)
            {
                int a = j * (nx + 1) + i, b = a + 1, c = a + nx + 1, d = c + 1;
                shape.Triangles.AddRange(new[] { a, c, d, a, d, b });
            }
    }

    static void Finish(Mesh mesh, string name, bool compressed = true)
    {
        if (compressed) MeshUtility.SetMeshCompression(mesh, ModelImporterMeshCompression.Medium);
        EditorUtility.SetDirty(mesh);
        _log.Append($"{name} {mesh.vertexCount}; ");
    }

    // The same asset is refilled, so that the scene keeps its references.
    static Mesh Saved(string name)
    {
        string path = $"{MeshFolder}/SM_{name.Replace(" ", "")}.asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh == null) AssetDatabase.CreateAsset(mesh = new Mesh(), path);
        mesh.Clear();
        return mesh;
    }
}
