using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using static SliceALot.Stage.Editor.ClaySculptor;

/// <summary>
/// Sculpts the first drafts of the customers, the gifts and the kitchen scale for the game scene. Eyes, mouths, brows, hands and arms
/// are not here: every customer gets the twins' ones from Game.cs. Looks: docs/art/customers.md, docs/art/shop-7-gifts.jpg.
/// Runs in the open editor:
/// unity command script run --file "Assets/_Project/Stage/Source~/Models.cs" --entry Models.Build
/// unity command script run --file "Assets/_Project/Stage/Source~/Models.cs" --entry Models.Only --args '["Lion"]'
///
/// A customer is made around the centre of the head, in the axes of the mock-ups: x right, y up, z towards the player.
/// </summary>
public static class Models
{
    const string MeshFolder = "Assets/_Project/Stage/Meshes";
    const string Skin1 = "#F0BE98", Skin2 = "#E9A27C", Skin3 = "#D98B6A", Skin4 = "#8A4B36";
    const string White = "#F6F0E2", Cream = "#F3DFB4", Black = "#2A1A24", Red = "#D8452E", Brown = "#7A3E22", Plum = "#5B3A5E", Bone = "#EFE3D0";
    static readonly int[] Sides = { -1, 1 };

    public static string Build() => Make("");

    /// <summary>Only the things whose name starts like this.</summary>
    public static string Only(string name) => Make(name);

    static string Make(string start)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "The editor is busy, try later";
        if (!AssetDatabase.IsValidFolder(MeshFolder)) AssetDatabase.CreateFolder("Assets/_Project/Stage", "Meshes");
        Things = new List<Thing>();
        World();
        Musketeers();
        Dragon();
        LionAndMouse();
        Couple();
        Robbers();
        Kings();
        Alien();
        Gifts();
        KitchenScale();

        var log = new StringBuilder();
        int all = 0;
        foreach (Thing thing in Things.Where(t => t.Name.StartsWith(start)))
        {
            Shape shape = Sculpt(thing, Things.Where(t => t.Group == thing.Group).SelectMany(t => t.Lumps).ToList());
            Mesh mesh = Saved(thing.Name);
            Fill(mesh, shape, thing.Pivot);
            MeshUtility.SetMeshCompression(mesh, ModelImporterMeshCompression.Medium);
            EditorUtility.SetDirty(mesh);
            all += shape.Vertices.Count;
            log.Append($"{thing.Name} {shape.Vertices.Count}; ");
        }
        AssetDatabase.SaveAssets();
        return log.Append($"all {all}").ToString();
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

    // ---------- what the customers are made of ----------

    static void Start(string customer, string part, float cell, bool castsShadow = true) => Begin(customer, $"{customer} {part}", Vector3.zero, cell, castsShadow);

    static void Ball(Vector3 p, Vector3 size, string colour, float blend = 0f, Quaternion? turn = null) => Add(Kind.Ellipsoid, p, size, colour, 0f, blend, turn);

    static void Face(string skin, float w = 1f, float h = 1f, bool ears = true)
    {
        Ball(V(0, 0.07f, 0), V(0.46f * w, 0.52f * h, 0.44f), skin);
        Ball(V(0, -0.29f * h, 0.06f), V(0.46f * w, 0.34f, 0.42f), skin, 0.2f);
        if (!ears) return;
        foreach (int e in Sides) Ball(V(e * 0.47f * w, 0f, 0f), V(0.1f, 0.14f, 0.08f), skin, 0.03f);
    }

    static void Nose(string skin, float length = 0f)
    {
        if (length > 0f) Segment(V(0, 0.02f, 0.46f), V(0, 0.02f - length, 0.6f), 0.07f, 0.11f, skin);
        else Ball(V(0, -0.12f, 0.5f), V(0.11f, 0.1f, 0.12f), skin);
    }

    static void Moustache(string colour, float half, float drop, float thick = 0.07f)
    {
        foreach (int e in Sides) Segment(V(e * 0.04f, -0.22f, 0.5f), V(e * half, -0.22f - drop, 0.4f), thick, thick * 0.5f, colour, 0.03f);
    }

    static void Body(string cloth, string skin, float w = 1f, bool tall = false)
    {
        Ball(V(0, -1.76f, -0.05f), V(0.78f * w, 1.15f, 0.5f), cloth);
        Ball(V(0, -1.06f, 0f), V(0.6f * w, 0.5f, 0.42f), cloth, 0.25f);
        if (tall) Add(Kind.Cylinder, V(0, -2.9f, -0.05f), V(0.74f * w, 1.2f, 0.6f * w), cloth, 0.04f, 0.2f);
        Segment(V(0, -0.45f, 0f), V(0, -0.8f, 0f), 0.22f, 0.24f, skin);
    }

    // The front of the body at this height: how wide and how deep it is.
    static Vector2 Girth(float y, float w)
    {
        float low = Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((y + 1.76f) / 1.15f, 2f))), high = Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((y + 1.06f) / 0.5f, 2f)));
        return new Vector2(Mathf.Max(0.78f * w * low, 0.6f * w * high), Mathf.Max(0.5f * low - 0.05f, 0.42f * high));
    }

    static void Stripe(float y, string colour, float w, float reach = 1.05f, float thick = 0.065f)
    {
        Vector2 girth = Girth(y, w) * 1.04f;
        Vector3 Point(float angle) => V(Mathf.Sin(angle) * girth.x, y, Mathf.Cos(angle) * girth.y);
        const int parts = 8;
        for (int i = 0; i < parts; i++)
            Segment(Point(Mathf.Lerp(-reach, reach, i / (float)parts)), Point(Mathf.Lerp(-reach, reach, (i + 1f) / parts)), thick, thick, colour);
    }

    static void Collar(string colour, float thick = 0.12f) => Add(Kind.Torus, V(0, -0.72f, 0.02f), V(0.32f, thick, 0f), colour);

    static void Bow()
    {
        foreach (int e in Sides) Ball(V(e * 0.17f, -0.78f, 0.42f), V(0.17f, 0.11f, 0.08f), Red, 0f, Turn(0, 0, e * 0.25f));
        Ball(V(0, -0.78f, 0.47f), V(0.07f, 0.08f, 0.07f), "#A83224");
    }

    // ---------- order 3 ----------

    static void Musketeers()
    {
        // The feathers lean to the cheese, or they cover the faces behind.
        void One(int number, float w, float h, string skin, string hair, string hat, string feather, bool tall, int toCheese, Action moustache)
        {
            // A moustache has a shade of its own: the thinnest lump of a colour decides how dense the whole colour is.
            string name = "Musketeer " + number;
            Start(name, "Head", 0.05f);
            Face(skin, w, h, false);
            Nose(skin);
            foreach (int e in Sides)
            {
                Segment(V(e * 0.43f * w, 0.3f, -0.1f), V(e * 0.48f * w, -0.45f, -0.06f), 0.15f, 0.17f, hair, 0.08f);
                Segment(V(e * 0.2f * w, 0.35f, -0.3f), V(e * 0.22f * w, -0.5f, -0.28f), 0.24f, 0.24f, hair, 0.1f);
            }
            moustache();

            Start(name, "Hat", 0.06f, false);
            Quaternion lean = Turn(0, 0, 0.08f * toCheese);
            Add(Kind.Cylinder, V(0, 0.54f, -0.02f), V(0.8f, 0.035f, 0.8f), hat, 0.05f, 0f, lean);
            Add(Kind.Cylinder, V(0, 0.75f, -0.05f), V(0.42f, 0.16f, 0.36f), hat, 0.07f, 0.05f, lean);
            Segment(V(toCheese * 0.32f, 0.72f, 0.2f), V(toCheese * 0.52f, 1.06f, 0.2f), 0.07f, 0.12f, feather, 0.08f);
            Segment(V(toCheese * 0.52f, 1.06f, 0.2f), V(toCheese * 0.8f, 1f, 0.22f), 0.12f, 0.05f, feather, 0.08f);

            const string cloth = "#3D6FA8";
            Start(name, "Body", 0.08f);
            Body(cloth, skin, w, tall);
            Collar(White, 0.09f);
            float z = Girth(-1.45f, w).y;
            Add(Kind.Box, V(0, -1.48f, z), V(0.045f, 0.24f, 0.03f), White, 0.025f);
            Add(Kind.Box, V(0, -1.4f, z), V(0.17f, 0.045f, 0.03f), White, 0.025f);
        }
        One(1, 0.86f, 1.1f, Skin1, "#2E2030", "#3A3446", Red, true, 1, () =>
        {
            foreach (int e in Sides)
            {
                Segment(V(e * 0.04f, -0.22f, 0.5f), V(e * 0.2f, -0.28f, 0.46f), 0.05f, 0.05f, "#2F2131", 0.03f);
                Segment(V(e * 0.2f, -0.28f, 0.46f), V(e * 0.24f, -0.56f, 0.42f), 0.05f, 0.03f, "#2F2131", 0.03f);
            }
        });
        One(2, 1.16f, 1f, Skin3, "#8A4426", "#8E3140", White, false, 1, () => Moustache("#8B4527", 0.26f, 0.05f, 0.1f));
        One(3, 0.92f, 1f, Skin1, "#D9D3C8", "#5B3A5E", "#9DB8D6", false, -1, () =>
        {
            Moustache("#DAD4C9", 0.36f, 0.02f, 0.045f);
            Segment(V(0, -0.56f, 0.42f), V(0, -0.78f, 0.46f), 0.08f, 0.02f, "#DAD4C9");
        });
        One(4, 1f, 1f, Skin2, "#B4622C", "#2F5F49", "#B2405E", true, -1, () =>
        {
            Moustache("#B5632D", 0.26f, -0.02f, 0.06f);
            foreach (int e in Sides) Segment(V(e * 0.25f, -0.2f, 0.41f), V(e * 0.36f, -0.06f, 0.36f), 0.035f, 0.02f, "#B5632D", 0.03f);
        });
    }

    // ---------- orders 2 and 6: one body, and as many heads as needed ----------

    static void Dragon()
    {
        const string green = "#5C9E3E";
        Start("Dragon", "Head", 0.05f);
        Ball(V(0, 0.08f, -0.04f), V(0.42f, 0.42f, 0.42f), green);
        Ball(V(0, -0.22f, 0.36f), V(0.3f, 0.2f, 0.4f), green, 0.25f);
        Ball(V(0, -0.36f, 0.24f), V(0.27f, 0.13f, 0.36f), green, 0.1f);
        foreach (int e in Sides)
        {
            Ball(V(e * 0.12f, -0.09f, 0.68f), V(0.07f, 0.06f, 0.07f), green, 0.06f);
            Ball(V(e * 0.12f, -0.07f, 0.74f), V(0.035f, 0.03f, 0.03f), Black);
            Segment(V(e * 0.36f, 0.12f, -0.12f), V(e * 0.82f, 0.2f, -0.2f), 0.14f, 0.03f, green, 0.08f);
            Segment(V(e * 0.2f, 0.4f, -0.12f), V(e * 0.27f, 0.78f, -0.18f), 0.08f, 0.02f, Bone);
            Segment(V(e * 0.15f, -0.4f, 0.62f), V(e * 0.15f, -0.53f, 0.63f), 0.04f, 0.012f, White);
        }
        for (int i = 0; i < 3; i++) Segment(V(0, 0.46f - 0.24f * i, -0.26f - 0.1f * i), V(0, 0.64f - 0.26f * i, -0.42f - 0.12f * i), 0.09f, 0.02f, "#B23B33");

        // In the axes of the scene, round its own place: (0, 0.9, -1.9).
        Start("Dragon Trunk", "Body", 0.1f);
        Ball(V(0, 0f, 0f), V(1.3f, 1.05f, 0.62f), green);
        Ball(V(0, -0.1f, 0.3f), V(0.88f, 0.95f, 0.42f), Cream);
        foreach (int e in Sides)
        {
            Ball(V(e * 0.85f, 0.4f, 0.05f), V(0.5f, 0.42f, 0.45f), green, 0.2f);
            Segment(V(e * 1.05f, 0.15f, 0.35f), V(e * 1.3f, -0.42f, 1.15f), 0.24f, 0.2f, green, 0.15f);
            for (int i = -1; i <= 1; i++) Ball(V(e * 1.3f + 0.15f * i, -0.5f, 1.32f), V(0.09f, 0.08f, 0.13f), green, 0.05f);
        }
        for (int i = -2; i <= 2; i++) Segment(V(i * 0.3f, 0.92f - 0.04f * i * i, -0.2f), V(i * 0.33f, 1.2f - 0.05f * i * i, -0.25f), 0.12f, 0.02f, "#B23B33");
    }

    // ---------- order 4 ----------

    static void LionAndMouse()
    {
        const string fur = "#A9542C", mane = "#5E2A1E";
        Start("Lion", "Head", 0.055f);
        Face(fur, 1f, 1f, false);
        Ball(V(0, -0.02f, 0.4f), V(0.11f, 0.2f, 0.13f), fur, 0.15f);
        foreach (int e in Sides)
        {
            Ball(V(e * 0.12f, -0.25f, 0.42f), V(0.17f, 0.13f, 0.14f), Cream, 0.06f);
            Ball(V(e * 0.36f, 0.5f, 0.08f), V(0.14f, 0.15f, 0.08f), fur, 0.04f);
        }
        Ball(V(0, -0.13f, 0.56f), V(0.11f, 0.075f, 0.07f), Black);
        for (int i = 0; i < 14; i++)
        {
            float angle = i * Mathf.PI * 2f / 14f;
            float far = 0.68f + 0.04f * Mathf.Sin(i * 5f);
            Segment(V(Mathf.Sin(angle) * 0.4f, Mathf.Cos(angle) * 0.46f, -0.16f), V(Mathf.Sin(angle) * far, Mathf.Cos(angle) * far * 1.06f - 0.02f, -0.14f), 0.2f, 0.17f, mane, 0.05f);
        }
        Ball(V(0, 0, -0.26f), V(0.6f, 0.64f, 0.24f), mane, 0.05f);
        Start("Lion", "Body", 0.08f);
        Body(fur, fur, 1.05f);
        Ball(V(0, -1.8f, 0.2f), V(0.42f, 0.66f, 0.3f), Cream);

        const string grey = "#8F90A6", pink = "#E6A79C";
        Start("Mouse", "Head", 0.05f);
        Ball(V(0, 0.05f, 0), V(0.46f, 0.46f, 0.42f), grey);
        Ball(V(0, -0.22f, 0.24f), V(0.3f, 0.24f, 0.3f), grey, 0.2f);
        Ball(V(0, -0.17f, 0.55f), V(0.09f, 0.08f, 0.08f), Red);
        foreach (int e in Sides)
        {
            Ball(V(e * 0.52f, 0.5f, -0.08f), V(0.34f, 0.35f, 0.1f), grey, 0.04f);
            Ball(V(e * 0.52f, 0.5f, -0.01f), V(0.24f, 0.25f, 0.07f), pink);
            for (int i = 0; i < 2; i++) Segment(V(e * 0.14f, -0.2f - 0.05f * i, 0.48f), V(e * 0.62f, -0.12f - 0.16f * i, 0.42f), 0.016f, 0.01f, Black);
        }
        Start("Mouse", "Body", 0.08f);
        Body(grey, grey, 0.9f);
        Ball(V(0, -1.6f, 0.2f), V(0.36f, 0.6f, 0.28f), "#D9D6DC");
    }

    // ---------- order 5 ----------

    static void Couple()
    {
        const string cap = "#4A7FB5", pyjamas = "#8DB4D6", curler = "#7FA9CF", hair = "#8A4426";
        Start("Husband", "Head", 0.05f);
        Face("#DB8F62", 1.04f);
        Nose("#E29B70");
        Moustache(hair, 0.28f, 0.08f, 0.12f);
        Start("Husband", "Hat", 0.06f, false);
        Add(Kind.Torus, V(0, 0.42f, -0.02f), V(0.42f, 0.09f, 0f), White, 0f, 0f, Turn(0, 0, 0.06f));
        Add(Kind.Cylinder, V(0, 0.62f, -0.04f), V(0.44f, 0.18f, 0.32f), cap, 0.05f, 0.05f);
        Segment(V(0, 0.8f, -0.04f), V(-0.4f, 0.98f, 0f), 0.29f, 0.16f, cap, 0.15f);
        Segment(V(-0.4f, 0.98f, 0f), V(-0.74f, 0.5f, 0.06f), 0.16f, 0.08f, cap, 0.1f);
        Ball(V(-0.76f, 0.36f, 0.07f), V(0.13f, 0.13f, 0.13f), White);
        Start("Husband", "Body", 0.08f);
        Body(pyjamas, "#DB8F62", 1.06f);
        foreach (float y in new[] { -1.02f, -1.32f, -1.62f, -1.92f }) Stripe(y, White, 1.06f);

        Start("Wife", "Head", 0.05f);
        Face(Skin1, 0.94f, 1.04f);
        Nose("#DB8F62");
        Ball(V(0, 0.3f, -0.12f), V(0.47f, 0.36f, 0.42f), hair);
        foreach ((float x, float y, float z) in new[] { (0f, 0.68f, 0.12f), (-0.3f, 0.58f, 0.14f), (0.3f, 0.58f, 0.14f), (0f, 0.76f, -0.2f) })
            Segment(V(x - 0.17f, y, z), V(x + 0.17f, y, z), 0.11f, 0.11f, curler);
        foreach (int e in Sides)
            foreach (float y in new[] { 0.36f, 0.1f }) Segment(V(e * 0.42f, y, 0.02f), V(e * 0.68f, y - 0.02f, 0.02f), 0.105f, 0.105f, curler);
        Start("Wife", "Body", 0.07f);
        Body("#DD7FA4", Skin1, 0.96f);
        for (int i = 0; i < 9; i++)
        {
            float angle = Mathf.Lerp(-1.35f, 1.35f, i / 8f);
            Ball(V(Mathf.Sin(angle) * 0.37f, -0.74f - 0.06f * Mathf.Cos(angle), Mathf.Cos(angle) * 0.36f), V(0.075f, 0.075f, 0.075f), White);
        }
    }

    // ---------- order 8 ----------

    static void Robbers()
    {
        void One(string name, string skin, float w, float h, float nose, bool tall, Action moustache, Action hat)
        {
            Start(name, "Head", 0.05f);
            Face(skin, w, h);
            Nose(skin, nose);
            Ball(V(0, 0.13f, 0.1f), V(0.5f * w, 0.17f, 0.42f), Black);
            moustache?.Invoke();
            Start(name, "Hat", 0.06f, false);
            hat();
            Start(name, "Body", 0.08f);
            Body("#2B2230", skin, w, tall);
            foreach (float y in new[] { -1.02f, -1.32f, -1.62f, -1.92f }) Stripe(y, White, w);
        }
        One("Boss", Skin1, 1f, 1.12f, 0.34f, false, null, () =>
        {
            Add(Kind.Cylinder, V(0, 0.72f, -0.03f), V(0.42f, 0.2f, 0.36f), Red, 0.05f);
            Ball(V(0, 0.97f, -0.03f), V(0.06f, 0.05f, 0.06f), Black);
            Segment(V(0, 0.97f, -0.03f), V(0.3f, 0.86f, 0.2f), 0.022f, 0.022f, Black);
            Segment(V(0.3f, 0.86f, 0.2f), V(0.34f, 0.66f, 0.26f), 0.035f, 0.05f, Black);
        });
        One("Safecracker", Skin3, 1.05f, 1f, 0f, true, () => Moustache(Brown, 0.27f, 0.05f, 0.075f), () =>
        {
            Ball(V(0, 0.46f, -0.04f), V(0.5f, 0.2f, 0.48f), "#3565A0");
            Ball(V(0, 0.42f, 0.36f), V(0.34f, 0.05f, 0.2f), "#284E80", 0.04f);
        });
        One("Lookout", Skin2, 1.02f, 0.94f, 0f, false, null, () =>
        {
            Ball(V(0.08f, 0.48f, -0.03f), V(0.55f, 0.17f, 0.5f), "#6C9A45", 0f, Turn(0, 0, -0.12f));
            Segment(V(0.08f, 0.62f, -0.03f), V(0.12f, 0.72f, -0.03f), 0.03f, 0.025f, "#4E7434");
        });
    }

    // ---------- order 9 ----------

    static void Kings()
    {
        void One(string name, string robe, string skin, float w, float h, float nose, bool tall, Action extra, Action crown)
        {
            Start(name, "Head", 0.06f);
            Face(skin, w, h);
            Nose(skin, nose);
            extra?.Invoke();
            Start(name, "Crown", 0.05f, false);
            crown();
            Start(name, "Body", 0.09f);
            Body(robe, skin, w, true);
            Collar(White, 0.14f);
            foreach (float x in new[] { -0.3f, 0f, 0.3f }) Ball(V(x, -0.75f, 0.16f + 0.3f * Mathf.Cos(x * 3f)), V(0.028f, 0.045f, 0.028f), Black);
        }
        void Ring(float y, float r, float h, string colour) => Add(Kind.Cylinder, V(0, y, -0.02f), V(r, h, r * 1.08f), colour, 0.04f);
        Vector3 Round(int i, int count, float r, float y) => V(Mathf.Sin((i + 0.5f) * 2f * Mathf.PI / count) * r, y, Mathf.Cos((i + 0.5f) * 2f * Mathf.PI / count) * r - 0.02f);

        const string green = "#4E8A38", red = "#A8362C", orange = "#D9822B", blue = "#4F86C6", purple = "#5A3A7A", pink = "#E39AB8";
        One("King Green", "#69A04A", Skin1, 1f, 1f, 0.24f, true, null, () =>
        {
            Ring(0.46f, 0.43f, 0.08f, green);
            for (int i = 0; i < 6; i++)
            {
                Segment(Round(i, 6, 0.4f, 0.52f), Round(i, 6, 0.46f, 1.12f), 0.11f, 0.035f, green);
                Ball(Round(i, 6, 0.46f, 1.18f), V(0.07f, 0.07f, 0.07f), White);
            }
        });
        One("King Red", "#B0352C", Skin4, 1f, 1f, 0f, true, () => Moustache("#3A1C18", 0.28f, 0.03f, 0.08f), () =>
        {
            Ring(0.46f, 0.44f, 0.08f, red);
            for (int i = 0; i < 6; i++)
            {
                Segment(Round(i, 6, 0.42f, 0.5f), Round(i, 6, 0.76f, 0.74f), 0.1f, 0.05f, red);
                Ball(Round(i, 6, 0.82f, 0.8f), V(0.11f, 0.11f, 0.11f), "#5E8FC0");
            }
        });
        One("King Orange", "#DE8A34", Skin2, 1f, 1.04f, 0.2f, true, null, () =>
        {
            for (int k = 0; k < 3; k++)
            {
                float r = 0.42f - 0.1f * k, y = 0.46f + 0.27f * k;
                string colour = k == 1 ? "#3A2430" : orange;
                Ring(y, r, 0.07f, colour);
                for (int i = 0; i < 6; i++) Segment(Round(i, 6, r, y + 0.05f), Round(i, 6, r * 1.08f, y + 0.2f), 0.07f, 0.03f, colour);
            }
        });
        One("King Blue", "#3F76BE", Skin1, 1.16f, 0.94f, 0f, true, null, () =>
        {
            // Tiny, and it does not cover the bald head.
            Ring(0.6f, 0.15f, 0.04f, blue);
            for (int i = 0; i < 5; i++)
            {
                Segment(Round(i, 5, 0.14f, 0.62f), Round(i, 5, 0.17f, 0.78f), 0.04f, 0.02f, blue);
                Ball(Round(i, 5, 0.17f, 0.81f), V(0.04f, 0.04f, 0.04f), Red);
            }
        });
        One("King Purple", "#7E4A9E", Skin3, 0.94f, 1.08f, 0f, true, () => Segment(V(0, -0.58f, 0.38f), V(0, -0.74f, 0.4f), 0.15f, 0.08f, Brown), () =>
        {
            Ring(0.48f, 0.43f, 0.09f, purple);
            foreach (int e in Sides)
            {
                Segment(V(e * 0.36f, 0.5f, 0f), V(e * 0.66f, 0.62f, 0f), 0.13f, 0.1f, "#7FA05A", 0.08f);
                Segment(V(e * 0.66f, 0.62f, 0f), V(e * 0.78f, 1.08f, 0f), 0.1f, 0.025f, "#7FA05A", 0.08f);
            }
        });
        One("King Pink", "#E08AAE", Skin2, 1f, 1f, 0f, true, null, () =>
        {
            Add(Kind.Cylinder, V(0, 0.62f, -0.02f), V(0.38f, 0.24f, 0.38f), pink, 0.03f);
            for (int i = 0; i < 6; i++) Add(Kind.Box, Round(i, 6, 0.36f, 0.94f), V(0.075f, 0.07f, 0.06f), pink, 0.025f, 0f, Turn(0, (i + 0.5f) * Mathf.PI / 3f));
            Add(Kind.Box, V(0, 0.6f, 0.4f), V(0.06f, 0.09f, 0.02f), Black, 0.025f);
            Segment(V(0.1f, 0.85f, -0.02f), V(0.1f, 1.32f, -0.02f), 0.02f, 0.02f, Brown);
            Add(Kind.Box, V(0.26f, 1.24f, -0.02f), V(0.14f, 0.08f, 0.012f), green, 0.02f);
        });
    }

    // ---------- order 10: both are the same ----------

    static void Alien()
    {
        const string skin = "#7CC8C6";
        Start("Alien", "Head", 0.05f);
        Face(skin, 0.98f, 1.08f);
        Ball(V(0, 0.4f, 0.3f), V(0.36f, 0.09f, 0.2f), skin, 0.06f);
        foreach (int e in Sides)
        {
            Segment(V(e * 0.22f, 0.5f, 0f), V(e * 0.42f, 0.86f, 0f), 0.07f, 0.045f, skin, 0.05f);
            Add(Kind.Torus, V(e * 0.48f, 1.02f, 0f), V(0.12f, 0.05f, 0f), Red, 0f, 0f, Turn(Mathf.PI / 2f));
        }
        Start("Alien", "Body", 0.08f);
        Body(Plum, skin);
        Bow();
    }

    // ---------- the gifts: the pivot is on the shelf ----------

    static void Gifts()
    {
        void Gift(string name, float cell = 0.05f) => Begin(name, name, Vector3.zero, cell);

        Gift("Gift 3 Hat");
        Add(Kind.Cylinder, V(0, 0.06f, 0), V(0.36f, 0.03f, 0.36f), "#3A4FA0", 0.04f);
        Add(Kind.Cylinder, V(0, 0.22f, 0), V(0.22f, 0.11f, 0.19f), "#3A4FA0", 0.04f, 0.04f);
        Segment(V(0.14f, 0.22f, 0.12f), V(0.28f, 0.42f, 0.12f), 0.05f, 0.07f, White, 0.05f);
        Segment(V(0.28f, 0.42f, 0.12f), V(0.44f, 0.36f, 0.12f), 0.07f, 0.03f, White, 0.05f);

        Gift("Gift 4 Mane");
        for (int i = 0; i < 7; i++)
        {
            float lean = Mathf.Lerp(-0.75f, 0.75f, i / 6f);
            Segment(V(lean * 0.1f, 0.06f, 0.02f * (i % 2)), V(lean * 0.42f, 0.5f - 0.12f * lean * lean, 0.04f * (i % 2)), 0.07f, 0.06f, i % 2 == 0 ? "#8A3F28" : "#75331F", 0.02f);
        }
        foreach (int e in Sides) Ball(V(e * 0.1f, 0.16f, 0.1f), V(0.11f, 0.06f, 0.06f), Cream);

        Gift("Gift 5 Patches");
        string[] patch = { "#EFE3C6", "#2F6FB0", "#C8402F", "#6E9A45", "#8E62A8", "#D98A35", "#C8402F", "#EFE3C6", "#4FA3A0" };
        Add(Kind.Box, V(0, 0.05f, 0), V(0.27f, 0.04f, 0.14f), "#4FA3A0", 0.02f);
        for (int i = 0; i < 9; i++) Add(Kind.Box, V((i % 3 - 1) * 0.16f, 0.5f - i / 3 * 0.15f, 0f), V(0.055f, 0.052f, 0.05f), patch[i], 0.025f);

        Gift("Gift 6 Tooth");
        Add(Kind.Cylinder, V(0, 0.07f, 0), V(0.19f, 0.06f, 0.2f), "#7A5AA6", 0.03f);
        Segment(V(0, 0.2f, 0), V(0.05f, 0.56f, 0), 0.14f, 0.025f, White);

        Gift("Gift 7 Button");
        Add(Kind.Cylinder, V(0, 0.05f, 0), V(0.16f, 0.04f, 0.16f), "#E08A22", 0.03f);
        Quaternion stands = Turn(Mathf.PI / 2f - 0.15f);
        Add(Kind.Cylinder, V(0, 0.3f, 0), V(0.21f, 0.035f, 0.21f), "#7A3F9A", 0.04f, 0f, stands);
        Add(Kind.Torus, V(0, 0.3f, 0.03f), V(0.2f, 0.035f, 0f), "#7A3F9A", 0f, 0.03f, stands);
        foreach (int e in Sides) foreach (int u in Sides) Ball(V(e * 0.06f, 0.3f + u * 0.06f, 0.075f), V(0.025f, 0.025f, 0.02f), Black);

        Gift("Gift 8 Mask");
        Add(Kind.Cylinder, V(0, 0.22f, 0), V(0.18f, 0.2f, 0.19f), White, 0.04f);
        Add(Kind.Cylinder, V(0, 0.48f, 0), V(0.17f, 0.04f, 0.15f), Red, 0.03f);
        foreach (int e in Sides)
        {
            Ball(V(e * 0.1f, 0.29f, 0.18f), V(0.1f, 0.08f, 0.06f), Black);
            Ball(V(e * 0.09f, 0.29f, 0.225f), V(0.045f, 0.045f, 0.035f), White);
            Ball(V(e * 0.085f, 0.29f, 0.255f), V(0.018f, 0.018f, 0.014f), Black);
            Segment(V(0.2f, 0.29f, 0.02f), V(0.32f, 0.29f + e * 0.07f, 0f), 0.04f, 0.03f, Black);
        }

        Gift("Gift 9 Crown", 0.045f);
        Add(Kind.Cylinder, V(0, 0.12f, 0), V(0.18f, 0.1f, 0.21f), "#B7B3CC", 0.03f);
        for (int i = 0; i < 6; i++)
        {
            float angle = (i + 0.5f) * Mathf.PI / 3f;
            Segment(V(Mathf.Sin(angle) * 0.2f, 0.2f, Mathf.Cos(angle) * 0.2f), V(Mathf.Sin(angle) * 0.22f, 0.38f, Mathf.Cos(angle) * 0.22f), 0.045f, 0.03f, "#B7B3CC");
            Ball(V(Mathf.Sin(angle) * 0.22f, 0.42f, Mathf.Cos(angle) * 0.22f), V(0.05f, 0.05f, 0.05f), Red);
        }
        foreach (int e in Sides) Ball(V(e * 0.1f, 0.12f, 0.2f), V(0.035f, 0.035f, 0.025f), "#3F8F8A");

        Gift("Gift 10 Galaxy");
        Add(Kind.Cylinder, V(0, 0.24f, 0), V(0.2f, 0.21f, 0.2f), "#33298A", 0.05f);
        Add(Kind.Cylinder, V(0, 0.52f, 0), V(0.16f, 0.04f, 0.15f), "#7CCBC8", 0.03f);
        Ball(V(0, 0.26f, 0.24f), V(0.06f, 0.05f, 0.03f), White);
        for (int i = 0; i < 12; i++)
        {
            float angle = i % 2 * Mathf.PI + i * 0.32f, r = 0.06f + 0.009f * i;
            float x = Mathf.Cos(angle) * r;
            Ball(V(x, 0.26f + Mathf.Sin(angle) * r * 0.8f, 0.25f - 1.2f * x * x), V(0.022f, 0.022f, 0.016f), i % 3 == 0 ? White : "#C9A8E6");
        }
    }

    // ---------- the kitchen scale: the pivot is on the counter ----------

    static void KitchenScale()
    {
        Begin("Dial", "Dial Box", Vector3.zero, 0.06f);
        Add(Kind.Box, V(0, 0.47f, 0), V(0.4f, 0.4f, 0.3f), Red, 0.08f);
        Add(Kind.Cylinder, V(0, 0.46f, 0.39f), V(0.36f, 0.015f, 0.36f), Cream, 0.02f, 0f, Turn(Mathf.PI / 2f));
        Add(Kind.Box, V(0, 0.75f, 0.43f), V(0.035f, 0.055f, 0.012f), "#4E9A3E", 0.012f);
        Add(Kind.Cylinder, V(0, 1f, 0), V(0.12f, 0.12f, 0.12f), "#8C86A0", 0.02f);

        Begin("Dial", "Dial Needle", V(0, 0.46f, 0.45f), 0.03f);
        Segment(V(0, 0.46f, 0.45f), V(0, 0.71f, 0.45f), 0.03f, 0.022f, Black);
        Ball(V(0, 0.46f, 0.45f), V(0.06f, 0.06f, 0.04f), Black);

        Begin("Dial", "Dial Plate", V(0, 1.14f, 0), 0.07f);
        Add(Kind.Cylinder, V(0, 1.11f, 0), V(0.6f, 0.03f, 0.78f), "#A9A3C4", 0.02f);
        Add(Kind.Torus, V(0, 1.15f, 0), V(0.78f, 0.04f, 0f), "#A9A3C4", 0f, 0.05f);
    }
}
