using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SliceALot.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static SliceALot.Stage.Editor.ClaySculptor;

/// <summary>
/// Builds the base of the reference frame (docs/art.md): the timber shop, the town square, the goods, the light and the camera,
/// with plain stand-ins for the musketeers, the glove and the letters. Runs in the open editor without compiling into the project:
/// unity command script run --file "Assets/_Project/ReferenceFrame/Source~/ReferenceFrame.cs" --entry ReferenceFrame.Build
/// (or ReferenceFrame.Shoot). Neither replaces the scene that is open in the editor.
///
/// The recipe repeats the mock-up: the same lumps, sizes and colours, in the mock-up's axes (z towards the player).
/// Only the finished vertices are turned into Unity's axes (z away from the player). The lumps and their meshes are in ClaySculptor.
/// </summary>
public static class ReferenceFrame
{
    const string Folder = "Assets/_Project/ReferenceFrame/";
    const string ScenePath = Folder + "ReferenceFrame.unity", MeshFolder = Folder + "Meshes";
    const string CheeseFolder = "Assets/_Project/Cheese/";
    const string ClayShader = "Assets/_Project/ClayTwins/ClayPart.shader";

    // The whole cheese of the frame: a shape number of the game's own generator.
    const int CheeseSeed = 15;
    static readonly Vector3 CheesePosition = new(0f, 1.95f, -1f);
    const float CheeseScale = 0.8f;

    // Towards the light, in the mock-up's axes. The same for everything, all day.
    static readonly Vector3 ToLight = new Vector3(-0.5f, 0.78f, 0.62f).normalized;

    // ---------- Colours: the Blue palette by day, docs/art/palette.md and docs/art.md ----------

    const string Cream = "#F3DFB4", White = "#F6F0E2", Red = "#B23B33", String = "#B99A66", Dark = "#6B3F2C";
    const string Awning1 = "#D8452E", Awning2 = "#F6F0E2", Post = "#8E4630", Plank = "#6B4134", Shelf = "#BC8350", Counter = "#8B5433";
    const string Sky = "#5F9CC6", FarHill = "#7F9150";
    static readonly string CounterTop = Mix(Counter, "#3A2018", 0.22f);
    static readonly string[] HouseWalls = new[] { "#E7D2B0", "#D9A68C", "#B9C4B0", "#D8BFA6" }.Select(c => Mix(c, Sky, 0.06f)).ToArray();
    static readonly string Roof = Mix("#B5523F", Sky, 0.036f), BlueRoof = Mix("#5E6E8C", Sky, 0.036f), Window = "#4F5E73";
    static readonly string Road = Mix("#D2B48C", FarHill, 0.25f), Cloud = Mix("#F1EDE2", Sky, 0.05f);

    // ---------- The recipe ----------

    static void Recipe()
    {
        Things = new List<Thing>();
        World();
        Town();
        Shop();
        Goods();
        StandIns();
    }

    static void Town()
    {
        const string g = "Town";
        Begin(g, "Sky", V(0, 2.6f, -4.4f), 0.4f, false, Behind);
        Add(Kind.Box, V(0, 2.6f, -4.6f), V(8.2f, 5f, 0.3f), Sky, 0.1f);
        foreach ((float x, float y, float s) in new[] { (-0.9f, 3.5f, 0.8f), (1.3f, 3.15f, 0.65f) })
        {
            Begin(g, x < 0 ? "Cloud Left" : "Cloud Right", V(x, y, -4.1f), 0.06f, true, Behind);
            Add(Kind.Ellipsoid, V(x, y, -4.1f), V(0.55f * s, 0.2f * s, 0.14f), Cloud);
            Add(Kind.Ellipsoid, V(x - 0.2f * s, y + 0.13f * s, -4.1f), V(0.27f * s, 0.22f * s, 0.16f), Cloud, 0f, 0.06f);
            Add(Kind.Ellipsoid, V(x + 0.2f * s, y + 0.1f * s, -4.1f), V(0.25f * s, 0.17f * s, 0.15f), Cloud, 0f, 0.06f);
        }
        Begin(g, "Hill", V(0, -0.2f, -3.95f), 0.16f, true, Behind);
        Add(Kind.Ellipsoid, V(0, -0.2f, -3.95f), V(4.5f, 1.35f, 0.25f), FarHill);
        Begin(g, "Road", V(0, -0.3f, -3.4f), 0.25f, true, Behind);
        Add(Kind.Box, V(0, -0.3f, -3.4f), V(7f, 0.6f, 0.4f), Road, 0.1f);
        House("House 1", -5.3f, 0.1f, 0.7f, 2.5f, -3.3f, 0, true);
        House("House 2", -4f, 0.1f, 0.55f, 1.95f, -3.1f, 1, true);
        House("House 3", -2.75f, 0.1f, 0.42f, 1.45f, -3.5f, 2);
        House("House 4", 5.3f, 0.1f, 0.7f, 2.3f, -3.3f, 3, true);
        House("House 5", 4f, 0.1f, 0.52f, 2.15f, -3.1f, 2, true);
        House("House 6", 2.85f, 0.1f, 0.42f, 1.35f, -3.5f, 1);
        House("Tower", -1.6f, 0.5f, 0.27f, 2.3f, -3.7f, 0, false, true);
    }

    static void House(string name, float x, float y, float w, float h, float z, int i, bool beams = false, bool tower = false)
    {
        Begin("Town", name, V(x, y, z), 0.14f, true, Behind);
        string roof = i % 2 == 1 ? BlueRoof : Roof;
        Add(Kind.Box, V(x, y + h / 2, z), V(w, h / 2, 0.16f), HouseWalls[i % 4], 0.07f, 0f, Turn(0, 0, 0.035f * Mathf.Sin(i * 9 + 1)));
        if (tower) Add(Kind.Cylinder, V(x, y + h + 0.34f * w / 0.4f, z), V(w + 0.16f, 0.36f * w / 0.4f, 0.02f), roof, 0.04f);
        else Add(Kind.Box, V(x, y + h - 0.06f, z - 0.13f), V(w * 0.86f, w * 0.86f, 0.12f), roof, 0.06f, 0f, Turn(0, 0, Mathf.PI / 4));
        if (beams)
            foreach (int e in Sides) Add(Kind.Box, V(x + e * w * 0.5f, y + h * 0.35f, z + 0.15f), V(0.03f, h * 0.33f, 0.03f), "#7A4A30", 0.02f, 0f, Turn(0, 0, e * 0.25f));
        Add(Kind.Box, V(x, y + h * 0.72f, z + 0.14f), V(w * 0.24f, 0.13f, 0.06f), Window, 0.05f);
    }

    static readonly int[] Sides = { -1, 1 };
    static readonly Vector3 Behind = Vector3.back;
    static readonly float[] ShelfHeights = { 1f, 2.05f, 3.1f };

    static void Shop()
    {
        const string g = "Shop";
        Begin(g, "Counter", V(0, 0, 0.6f), 0.12f, true, V(0, -1, -1));
        Add(Kind.Box, V(0, -0.42f, 0.55f), V(4.4f, 0.5f, 1.1f), Counter, 0.1f);
        Add(Kind.Box, V(0, 0.1f, 0.6f), V(4.6f, 0.07f, 1.28f), CounterTop, 0.09f, 0.04f);

        Begin(g, "Cutting Board", V(0, 0.33f, 0.9f), 0.07f);
        Add(Kind.Box, V(-0.05f, 0.33f, 0.9f), V(1.12f, 0.03f, 0.56f), "#B98A62", 0.05f);
        Add(Kind.Box, V(1.38f, 0.33f, 0.9f), V(0.24f, 0.025f, 0.12f), "#B98A62", 0.05f, 0.1f);
        Add(Kind.Cylinder, V(1.5f, 0.41f, 0.9f), V(0.06f, 0.012f, 0.06f), Dark, 0.01f);

        // The ceiling, the walls, the shelves and the awning cast no shadow: otherwise the faces and the cheese are dark.
        Begin(g, "Awning", V(0, 4f, -2f), 0.12f, false);
        for (int i = 0; i < 11; i++)
        {
            const float w = 8.4f / 11f;
            float x = (i - 5) * w;
            string c = i % 2 == 1 ? Awning1 : Awning2;
            Add(Kind.Box, V(x, 4.02f, -1.85f), V(w * 0.47f, 0.04f, 0.72f), c, 0.05f, 0f, Turn(0.22f));
        }
        // A thin rim needs small details, the canvas does not.
        Begin(g, "Awning Edge", V(0, 3.84f, -2.5f), 0.05f, false, Behind);
        for (int i = 0; i < 11; i++)
            Add(Kind.Ellipsoid, V((i - 5) * 8.4f / 11f, 3.84f + 0.015f * Mathf.Sin(i * 3), -2.5f), V(4.2f / 11f, 0.2f, 0.07f), i % 2 == 1 ? Awning1 : Awning2);

        foreach (int e in Sides)
        {
            string side = e < 0 ? "Left" : "Right";
            Begin(g, "Wall " + side, V(e * 4.42f, 1.9f, 0.6f), 0.16f, false, V(e, 0, 0));
            // The mock-up only draws the gaps between the planks; here every plank is a lump of its own shade.
            for (int i = 0; i < 6; i++)
                Add(Kind.Box, V(e * (4.42f + 0.012f * Mathf.Sin(i * 5 + e)), 1.9f, -0.87f + 0.6f * i), V(0.1f, 2.6f, 0.235f), Mix(Plank, i % 2 == 0 ? "#1A1014" : "#8E5A44", 0.05f + 0.09f * Mathf.Abs(Mathf.Sin(i * 2.3f + e))), 0.05f);
            for (int i = 0; i < ShelfHeights.Length; i++)
            {
                float y = ShelfHeights[i];
                Begin(g, $"Shelf {side} {i + 1}", V(e * 4.08f, y, 0.25f), 0.08f, false);
                Add(Kind.Box, V(e * 4.08f, y - 0.06f, 0.25f), V(0.27f, 0.035f, 1.25f), Shelf, 0.03f);
            }
            Begin(g, "Shelf Brackets " + side, V(e * 4.08f, 1.9f, 0.25f), 0.05f, false);
            foreach (float y in ShelfHeights)
                foreach (float z in new[] { -0.75f, 0.6f }) Segment(V(e * 4.32f, y - 0.36f, z), V(e * 3.95f, y - 0.1f, z), 0.035f, 0.035f, Shelf);
            Begin(g, "Post " + side, V(e * 4.2f, 1.9f, -1.1f), 0.12f, false, Behind);
            Add(Kind.Box, V(e * 4.2f, 1.9f, -1.1f), V(0.1f, 2.5f, 0.1f), Post, 0.07f, 0f, Turn(0, 0, e * 0.012f));
            Segment(V(e * 4.1f, 3.35f, -1.05f), V(e * 3.45f, 4.1f, -1.05f), 0.08f, 0.08f, Post);
        }

        Begin(g, "Ceiling", V(0, 4.5f, 0), 0.16f, false, Vector3.up);
        Add(Kind.Box, V(0, 4.22f, -1.05f), V(4.5f, 0.1f, 0.1f), Post, 0.07f);
        for (int i = 0; i < 7; i++) Add(Kind.Box, V((i - 3) * 1.35f, 4.5f, 0.2f), V(0.07f, 0.08f, 1.3f), Plank, 0.05f);
        Add(Kind.Box, V(0, 4.91f, 0.4f), V(5f, 0.2f, 1.8f), Mix(Plank, "#1A1014", 0.4f), 0.04f);
    }

    // ---------- Goods and gifts: each one is an object of its own, the shelves change from order to order ----------

    static void Goods()
    {
        const string g = "Goods";
        const string blue = "#5E7F8E", orange = "#A85A3C", olive = "#7E8A4A", purple = "#8A6A9A", green = "#4E7A5A", wine = "#8E3B34";
        float a = ShelfHeights[0], b = ShelfHeights[1], c = ShelfHeights[2];

        void Put(string name, float x, float y, float z, Action shape, float yaw = 0f, float size = 1f, bool castsShadow = true, float cell = 0.05f)
        {
            Begin(g, name, V(x, y, z), cell, castsShadow);
            Frame(V(x, y, z), Turn(0, yaw, 0), size);
            shape();
            World();
        }
        void Wheel(string colour, float r, float h) => Add(Kind.Cylinder, V(0, h, 0), V(r, h, r), colour, 0.05f);
        void Half(string rind, string flesh)
        {
            Add(Kind.Cylinder, V(0, 0.14f, 0), V(0.31f, 0.12f, 0.31f), rind, 0.04f);
            Add(Kind.Cylinder, V(0, 0.14f, 0.055f), V(0.285f, 0.1f, 0.31f), flesh, 0.02f);
        }
        void Jar(string colour, float s)
        {
            Add(Kind.Cylinder, V(0, 0.17f * s, 0), V(0.15f * s, 0.17f * s, 0.16f * s), colour, 0.05f);
            Add(Kind.Cylinder, V(0, 0.38f * s, 0), V(0.15f * s, 0.045f * s, 0.14f * s), Cream, 0.03f);
        }
        void Bottle(string colour)
        {
            Add(Kind.Cylinder, V(0, 0.22f, 0), V(0.12f, 0.2f, 0.11f), colour, 0.05f);
            Add(Kind.Cylinder, V(0, 0.5f, 0), V(0.05f, 0.13f, 0.045f), colour, 0.02f, 0.06f);
            Add(Kind.Cylinder, V(0, 0.63f, 0), V(0.06f, 0.04f, 0.055f), String, 0.02f);
        }
        void Salami(float length)
        {
            Segment(Vector3.zero, V(0, -0.2f, 0), 0.022f, 0.022f, String);
            Segment(V(0, -0.3f, 0), V(0.04f, -0.3f - length, 0), 0.12f, 0.13f, wine);
            Add(Kind.Torus, V(0.02f, -0.3f - length * 0.5f, 0), V(0.125f, 0.022f, 0), "#EFE3D0");
        }

        // Two orders are done: the bow tie and the scale have come, two wheels are gone.
        Put("Gift 1 Bow Tie", -3.9f, a, -0.8f, () =>
        {
            Add(Kind.Cylinder, V(0, 0.05f, 0), V(0.2f, 0.05f, 0.2f), Cream, 0.04f);
            foreach (int e in Sides) Add(Kind.Ellipsoid, V(e * 0.18f, 0.27f, 0), V(0.18f, 0.15f, 0.09f), "#D8452E", 0f, 0f, Turn(0, 0, e * 0.35f));
            Add(Kind.Ellipsoid, V(0, 0.27f, 0.05f), V(0.075f, 0.09f, 0.08f), "#A83224");
        }, 0.4f);
        Put("Gift 2 Scale", 3.9f, c, -0.8f, () =>
        {
            Quaternion lean = Turn(-0.12f, 0, 0.12f);
            Add(Kind.Cylinder, V(0, 0.04f, 0), V(0.2f, 0.04f, 0.2f), "#8C5A3C", 0.03f);
            Add(Kind.Ellipsoid, V(0, 0.36f, 0), V(0.24f, 0.33f, 0.07f), "#4F9A4A", 0f, 0f, lean);
            Add(Kind.Ellipsoid, V(-0.01f, 0.3f, 0.06f), V(0.15f, 0.22f, 0.05f), "#86C466", 0f, 0f, lean);
            Add(Kind.Ellipsoid, V(-0.02f, 0.22f, 0.1f), V(0.07f, 0.11f, 0.04f), "#C5E39A", 0f, 0f, lean);
        }, -0.4f);
        Put("Half Wheel Red", -3.96f, c, -0.6f, () => Half(Red, Cream));
        Put("Wheel Orange", 3.94f, a, -0.7f, () => Wheel(orange, 0.3f, 0.17f), cell: 0.065f);
        Put("Wheel Blue", -3.9f, b, -0.8f, () => Wheel(blue, 0.29f, 0.16f), cell: 0.065f);
        Put("Half Wheel Blue", 3.94f, b, -0.7f, () => Half(blue, Cream));
        Put("Jar Olive", 4.08f, c, 0.3f, () => Jar(olive, 1.25f));
        Put("Bottle Green", -4.08f, b, 0.25f, () => Bottle(green));
        Put("Bottle Wine Left", -4.06f, b, -0.17f, () => Bottle(wine));
        Put("Jar Purple", -4.08f, a, 0.3f, () => Jar(purple, 1.2f));
        Put("Bottle Wine Right", 4f, b, 0.12f, () => Bottle(wine));
        Put("Wheel Red", 4f, a, 0.2f, () => Wheel(Red, 0.26f, 0.12f), cell: 0.065f);

        // Hanging from the beam: no shadow on the hats and the faces.
        const float beam = 4.15f;
        Put("Garlic", -3.5f, beam, -0.9f, () =>
        {
            Segment(Vector3.zero, V(0.03f, -0.97f, 0), 0.025f, 0.025f, String);
            for (int i = 0; i < 4; i++) Add(Kind.Ellipsoid, V(i % 2 == 1 ? 0.09f : -0.09f, -0.25f - 0.18f * i, 0.05f), V(0.13f, 0.12f, 0.12f), "#EFE3D0", 0f, 0.04f);
        }, 0f, 1f, false);
        Put("Salami 1", -1.95f, beam, -0.9f, () => Salami(0.3f), 0f, 1f, false);
        Put("Salami 2", -1.65f, beam, -0.95f, () => Salami(0.22f), 0f, 1f, false);
        Put("Salami 3", 1.7f, beam, -0.95f, () => Salami(0.25f), 0f, 1f, false);
        Put("Lamp", 3.4f, beam, -0.9f, () =>
        {
            Segment(Vector3.zero, V(0, -0.25f, 0), 0.02f, 0.02f, String);
            Add(Kind.Cylinder, V(0, -0.28f, 0), V(0.17f, 0.05f, 0.06f), Dark, 0.03f);
            Add(Kind.Ellipsoid, V(0, -0.46f, 0), V(0.14f, 0.17f, 0.14f), Cream);
            Add(Kind.Cylinder, V(0, -0.64f, 0), V(0.1f, 0.03f, 0.12f), Dark, 0.02f);
        }, 0f, 1.1f, false);
    }

    // ---------- Stand-ins: only the place, the size and the main colours. The real models are separate tasks ----------

    static void StandIns()
    {
        const string g = "Stand-ins", cloth = "#3D6FA8";
        void Musketeer(int number, float x, float y, float z, float yaw, float w, float h, string skin, string hat, bool tall)
        {
            Begin(g, "Musketeer " + number, V(x, y, z), 0.11f);
            Frame(V(x, y, z), Turn(0, yaw, 0), 0.74f);
            Add(Kind.Ellipsoid, V(0, -1.75f, -0.05f), V(0.78f * w, 1.15f, 0.5f), cloth);
            Add(Kind.Ellipsoid, V(0, -1.05f, 0), V(0.6f * w, 0.5f, 0.42f), cloth, 0f, 0.25f);
            if (tall) Add(Kind.Cylinder, V(0, -2.9f, -0.05f), V(0.74f * w, 1.2f, 0.7f * w), cloth, 0.04f, 0.2f);
            Add(Kind.Ellipsoid, V(0, 0.02f, 0), V(0.5f * w, 0.6f * h, 0.45f), skin);
            // The brim casts no shadow on the face, so the hat is a separate object.
            Begin(g, $"Musketeer {number} Hat", V(x, y, z), 0.07f, false);
            Frame(V(x, y, z), Turn(0, yaw, 0), 0.74f);
            Add(Kind.Cylinder, V(0, 0.48f, -0.02f), V(0.88f, 0.04f, 0.88f), hat, 0.05f, 0f, Turn(0, 0, 0.08f));
            Add(Kind.Cylinder, V(0, 0.66f, -0.05f), V(0.42f, 0.17f, 0.36f), hat, 0.07f, 0.05f);
            World();
        }
        Musketeer(1, -2.95f, 2.68f, -1.9f, 0.3f, 0.86f, 1.22f, "#F0BE98", "#3A3446", true);
        Musketeer(2, -2.02f, 1.75f, -1.3f, 0.4f, 1.16f, 1f, "#D98B6A", "#8E3140", false);
        Musketeer(3, 2.02f, 1.75f, -1.3f, -0.4f, 0.92f, 1f, "#F0BE98", "#5B3A5E", false);
        Musketeer(4, 2.95f, 2.68f, -1.9f, -0.3f, 1f, 1f, "#E9A27C", "#2F5F49", true);

        Begin(g, "Glove and Knife", V(2.95f, 0.24f, 2.3f), 0.06f, false);
        Frame(V(2.95f, 0.24f, 2.3f), Basis(V(0, -0.9f, -0.4f), V(-0.78f, 0.3f, -0.55f)), 0.82f);
        Add(Kind.Capsule, V(-0.36f, -0.05f, -0.2f), V(0.13f, 0.62f, 0.14f), "#D8452E");
        Add(Kind.Cylinder, V(-0.36f, 0.66f, -0.2f), V(0.17f, 0.05f, 0.17f), "#C98F2B", 0.03f);
        Add(Kind.Ellipsoid, V(-0.2f, 0, -0.05f), V(0.44f, 0.5f, 0.36f), Cream);
        Begin(g, "Blade", V(2.95f, 0.24f, 2.3f), 0.03f, false);
        Add(Kind.Box, V(-0.36f, 2f, -0.27f), V(0.012f, 1.28f, 0.25f), "#C9CBD2", 0.018f);
        World();

        Begin(g, "Letters", V(-0.15f, 0, 2.06f), 0.06f, false);
        Add(Kind.Box, V(-0.15f, 0, 2.06f), V(1.58f, 0.07f, 0.02f), Cream, 0.03f);
        Begin(g, "Cuts Left", V(1.85f, 0, 2.06f), 0.06f, false);
        foreach (float x in new[] { 1.79f, 1.92f }) Segment(V(x - 0.03f, -0.08f, 2.06f), V(x + 0.04f, 0.1f, 2.06f), 0.018f, 0.018f, Cream);
    }

    // ---------- Building the scene ----------

    public static string Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "The editor is busy, try later";
        var watch = System.Diagnostics.Stopwatch.StartNew();
        if (!AssetDatabase.IsValidFolder(MeshFolder)) AssetDatabase.CreateFolder(Folder.TrimEnd('/'), "Meshes");
        Recipe();
        Material clay = ClayMaterial();
        var log = new StringBuilder();

        Scene scene = File.Exists(ScenePath) ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive) : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        try
        {
            foreach (GameObject old in scene.GetRootGameObjects()) UnityEngine.Object.DestroyImmediate(old);
            var groups = new Dictionary<string, Transform>();
            var counts = new Dictionary<string, int>();
            foreach (Thing thing in Things)
            {
                Shape shape = Sculpt(thing, Around(thing));
                if (!groups.TryGetValue(thing.Group, out Transform group))
                {
                    group = Make(scene, thing.Group, null).transform;
                    groups.Add(thing.Group, group);
                    counts.Add(thing.Group, 0);
                }
                Mesh mesh = SavedMesh(thing.Name);
                Fill(mesh, shape, thing.Pivot);
                GameObject made = Make(scene, thing.Name, group, mesh, clay);
                made.transform.localPosition = ToUnity(thing.Pivot);
                made.GetComponent<MeshRenderer>().shadowCastingMode = thing.CastsShadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
                counts[thing.Group] += shape.Vertices.Count;
                log.Append($"{thing.Name} {shape.Vertices.Count}; ");
            }
            foreach ((string name, int count) in counts) log.AppendLine($"{name}: {count} vertices");
            log.AppendLine($"Cheese: {Cheese(scene)} vertices");
            Light(scene);
            Camera(scene);
            EditorSceneManager.MarkSceneDirty(scene);
            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
        finally { EditorSceneManager.CloseScene(scene, true); }
        return log.Append($"Built {ScenePath} in {watch.Elapsed.TotalSeconds:0.0} s").ToString();
    }

    /// <summary>Only the meshes of the things whose name starts like this, without touching the scene. For a new colour or a new shape in the same place.</summary>
    public static string Only(string name)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "The editor is busy, try later";
        Recipe();
        var log = new StringBuilder();
        foreach (Thing thing in Things.Where(t => t.Name.StartsWith(name)))
        {
            Shape shape = Sculpt(thing, Around(thing));
            Mesh mesh = SavedMesh(thing.Name);
            Fill(mesh, shape, thing.Pivot);
            AssetDatabase.SaveAssetIfDirty(mesh);
            log.AppendLine($"{thing.Name}: {shape.Vertices.Count} vertices");
        }
        return log.Length > 0 ? log.ToString() : $"No thing starts with {name}";
    }

    // Only what can darken this thing. Stand-ins will be replaced and the goods are sold, so nothing else remembers them.
    static List<Lump> Around(Thing thing)
    {
        const float reach = 0.85f;
        Vector3 low = thing.Lumps[0].Position, high = low;
        foreach (Lump l in thing.Lumps)
        {
            low = Vector3.Min(low, l.Position - l.Extent);
            high = Vector3.Max(high, l.Position + l.Extent);
        }
        return Things.Where(t => t == thing || t.Group == "Shop" || t.Group == "Town").SelectMany(t => t.Lumps)
            .Where(l => Enumerable.Range(0, 3).All(i => l.Position[i] - l.Extent[i] < high[i] + reach && l.Position[i] + l.Extent[i] > low[i] - reach)).ToList();
    }

    static GameObject Make(Scene scene, string name, Transform parent, Mesh mesh = null, Material material = null)
    {
        var made = new GameObject(name);
        SceneManager.MoveGameObjectToScene(made, scene);
        if (parent != null) made.transform.SetParent(parent, false);
        if (mesh == null) return made;
        made.AddComponent<MeshFilter>().sharedMesh = mesh;
        made.AddComponent<MeshRenderer>().sharedMaterial = material;
        return made;
    }

    // The same asset is refilled, so that the scene and anything else that uses it keep their references.
    static Mesh SavedMesh(string name)
    {
        string path = $"{MeshFolder}/SM_{name.Replace(" ", "")}.asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh == null)
        {
            mesh = new Mesh();
            AssetDatabase.CreateAsset(mesh, path);
        }
        mesh.Clear();
        EditorUtility.SetDirty(mesh);
        return mesh;
    }

    static T Saved<T>(string path, Func<T> create) where T : UnityEngine.Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset != null) return asset;
        asset = create();
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    static Material ClayMaterial()
    {
        var shader = AssetDatabase.LoadAssetAtPath<Shader>(ClayShader);
        Material m = Saved(Folder + "ReferenceClay.mat", () => new Material(shader));
        m.shader = shader;
        m.SetFloat("_ClayScale", 1f);
        // The shadow side by day, docs/art/palette.md#time-of-day, at the mock-up's strength.
        m.SetColor("_Sky", (new Color(0.48f, 0.64f, 0.84f) * 0.992f).gamma);
        EditorUtility.SetDirty(m);
        return m;
    }

    static int Cheese(Scene scene)
    {
        Mesh mesh = SavedMesh("Cheese");
        int count = FillCheese(mesh, CheeseSeed);
        GameObject cheese = Make(scene, "Cheese", null, mesh, AssetDatabase.LoadAssetAtPath<Material>(CheeseFolder + "CheeseRind.mat"));
        cheese.transform.position = CheesePosition;
        Quaternion turn = Turn(0.35f, -0.3f, -0.04f);
        cheese.transform.rotation = new Quaternion(-turn.x, -turn.y, turn.z, turn.w);
        cheese.transform.localScale = Vector3.one * CheeseScale;
        cheese.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

        // The cheese darkens the counter and itself, never the customers: docs/art/animation.md.
        var shader = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "CounterShadow.shader");
        Material only = Saved(Folder + "CheeseShadow.mat", () => new Material(shader));
        only.shader = shader;
        only.SetFloat("_Height", 0.26f);
        only.SetFloat("_FarEdge", 0.77f);
        EditorUtility.SetDirty(only);
        GameObject shadow = Make(scene, "Shadow on the Counter", cheese.transform, mesh, only);
        shadow.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;
        return count;
    }

    // The same data as CheesePiece gives to the cheese shader.
    static int FillCheese(Mesh mesh, int seed)
    {
        Solid solid = CheeseGenerator.Create(seed, CheeseShape.Default);
        Vector3 centre = solid.Centroid();
        mesh.indexFormat = IndexFormat.UInt32;
        mesh.SetVertices(solid.Positions.Select(p => p - centre).ToList());
        mesh.SetNormals(solid.RindNormals);
        mesh.SetUVs(0, solid.Positions.Select(p => new Vector4(p.x, p.y, p.z, solid.Body.Depth(p))).ToList());
        mesh.SetUVs(1, solid.Openness.Select(o => new Vector2(o, 0f)).ToList());
        mesh.SetTriangles(solid.Triangles, 0);
        mesh.RecalculateBounds();
        return solid.Positions.Count;
    }

    static void Light(Scene scene)
    {
        var light = Make(scene, "Light", null).AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.LookRotation(-ToUnity(ToLight));
        // By day, docs/art/palette.md#time-of-day. The cheese shader takes only the direction from it.
        light.color = new Color(0.97f, 0.92f, 0.82f).gamma;
        light.intensity = 3.3f;
        light.shadows = LightShadows.Soft;
    }

    static void Camera(Scene scene)
    {
        var camera = Make(scene, "Camera", null).AddComponent<Camera>();
        camera.tag = "MainCamera";
        var from = new Vector3(0f, 2.15f, -10.6f);
        camera.transform.SetPositionAndRotation(from, Quaternion.LookRotation(new Vector3(0f, 1.78f, 0f) - from));
        camera.fieldOfView = 2f * Mathf.Atan(0.5f / 2.02f) * Mathf.Rad2Deg;
        camera.nearClipPlane = 1f;
        camera.farClipPlane = 30f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.018f, 0.013f, 0.026f).gamma;
    }

    // ---------- Pictures ----------

    /// <summary>Takes a 1280x720 picture of the saved scene without opening it. A seed above zero tries another cheese.</summary>
    public static string Shoot(string file, int seed)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "The editor is busy, try later";
        bool wasAsync = ShaderUtil.allowAsyncCompilation;
        ShaderUtil.allowAsyncCompilation = false;
        Scene scene = EditorSceneManager.OpenPreviewScene(ScenePath);
        Mesh other = null;
        try
        {
            Camera camera = scene.GetRootGameObjects().Select(g => g.GetComponent<Camera>()).First(c => c != null);
            camera.scene = scene;
            if (seed > 0)
            {
                other = new Mesh { hideFlags = HideFlags.HideAndDontSave };
                FillCheese(other, seed);
                foreach (MeshFilter f in scene.GetRootGameObjects().First(g => g.name == "Cheese").GetComponentsInChildren<MeshFilter>()) f.sharedMesh = other;
            }
            var target = new RenderTexture(2560, 1440, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
            var small = new RenderTexture(1280, 720, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            camera.targetTexture = target;
            camera.Render(); // the first picture of a preview scene comes out empty
            camera.Render();
            camera.targetTexture = null;
            Graphics.Blit(target, small);
            RenderTexture.active = small;
            var picture = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            RenderTexture.active = null;
            File.WriteAllBytes(file, picture.EncodeToPNG());
            foreach (UnityEngine.Object o in new UnityEngine.Object[] { target, small, picture }) UnityEngine.Object.DestroyImmediate(o);
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
            ShaderUtil.allowAsyncCompilation = wasAsync;
            if (other != null) UnityEngine.Object.DestroyImmediate(other);
        }
        return file;
    }
}
