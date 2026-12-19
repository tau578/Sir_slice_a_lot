using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SliceALot.Game;
using SliceALot.Stage;
using SliceALot.TwinsMotion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

/// <summary>
/// Puts the whole game together: the cutting from TwinsMotion.unity, the shop and the square from ReferenceFrame.unity,
/// the customers, the gifts and the kitchen scales from Models.cs, the receipt and the boards from Papers.cs, the sounds from Audio/Source~/Sounds.cs. Run those recipes first. In the open editor:
/// unity command script run --file "Assets/_Project/Stage/Source~/Game.cs" --entry Game.Build
/// The scene that is open in the editor stays open; if it is Game.unity, the new one takes its place. Manual changes in it are lost.
/// </summary>
public static class Game
{
    const string Folder = "Assets/_Project/Stage/", Meshes = Folder + "Meshes/", Materials = Folder + "Materials";
    const string ScenePath = Folder + "Game.unity", MotionScene = "Assets/_Project/TwinsMotion/TwinsMotion.unity", FrameScene = "Assets/_Project/ReferenceFrame/ReferenceFrame.unity";
    const string Twins = "Assets/_Project/ClayTwins/", Motion = "Assets/_Project/TwinsMotion/", Frame = "Assets/_Project/ReferenceFrame/", Audio = "Assets/_Project/Audio/";
    // The centre of the head in the twins' model; poses are counted from it.
    static readonly Vector3 HeadCentre = new(0f, 2.43f, 0f);
    static readonly Color32 TwinSkin = new(0xE9, 0xA2, 0x7C, 0), Dark = new(0x2A, 0x1A, 0x24, 0);

    static Scene _scene;
    static Material _clay;
    static Dictionary<string, (Mesh mesh, Quaternion turn, Vector3 size)> _parts;
    static Dictionary<string, Vector3> _pivots;

    /// <summary>Who a customer is and where he stands.</summary>
    sealed class Who
    {
        public string Name, Skin = "#E9A27C", Sleeve = "#5B3A5E", Brows = "#7A3E22";
        public string[] Parts;
        public int Side, Shift;
        public Stance Stance;
        // The centre of the head at the side of the item and behind the scale.
        public Vector3 Waits, Weighs;
        public float Size = 1f, WeighingSize = 1f;
        // The twins' eyes and mouths, moved and scaled to the face.
        public Vector3 Eyes, Mouth = new(0f, -0.06f, 0f);
        public float EyeSize = 1f, MouthSize = 1f;
        public bool HasNeck;
        public Vector3 NeckRoot;
    }

    public static string Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "The editor is busy, try later";
        Scene opened = SceneManager.GetActiveScene();
        bool replaces = opened.path == ScenePath;
        if (replaces && opened.isDirty) return "Game.unity is open with unsaved changes";
        if (!AssetDatabase.IsValidFolder(Materials)) AssetDatabase.CreateFolder(Folder.TrimEnd('/'), "Materials");
        // Recolour.cs reads the colours of the twins.
        foreach (string model in new[] { "ClayTwins/SM_Twin.fbx", "TwinsMotion/SM_TwinsMotion.fbx" })
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath("Assets/_Project/" + model);
            if (importer.isReadable) continue;
            importer.isReadable = true;
            importer.SaveAndReimport();
        }
        ReadParts();
        _clay = Load<Material>(Frame + "ReferenceClay.mat");

        Scene frame = EditorSceneManager.OpenPreviewScene(FrameScene);
        _scene = EditorSceneManager.OpenScene(MotionScene, OpenSceneMode.Additive);
        try
        {
            Transform stage = Root("Stage");
            foreach (string old in new[] { "Counter Top", "Counter Front" }) Object.DestroyImmediate(stage.Find(old).gameObject);
            Transform town = Bring(frame, "Town", stage), shop = Bring(frame, "Shop", stage), goods = Bring(frame, "Goods", stage);
            Light sun = Daylight();
            var camera = Root("Camera").GetComponent<Camera>();
            camera.backgroundColor = new Color(0.018f, 0.013f, 0.026f).gamma;

            CustomerGroup[] groups = Customers(stage);
            ClayDial[] dials = Dials(stage);
            Shelves shelves = Shelve(goods);
            // The two pans stay in the test scene: here everybody has a kitchen scale.
            Object.DestroyImmediate(stage.GetComponentInChildren<ClayScale>(true).gameObject);

            Renderer sky = town.Find("Sky").GetComponent<Renderer>(), hill = town.Find("Hill").GetComponent<Renderer>();
            sky.sharedMaterial = Clay("StageSky", "#5F9CC6");
            hill.sharedMaterial = Clay("StageHill", "#7F9150");
            var time = stage.gameObject.AddComponent<TimeOfDay>();
            // docs/art/palette.md: the light of the four times. The colours are in Palette.cs.
            Set(time, ("sun", sun), ("sky", sky), ("hill", hill),
                ("dawn", Dawn(stage)),
                ("lights", new Vector3[] { new(1f, 0.88f, 0.8f), new(0.97f, 0.92f, 0.82f), new(1.2f, 0.82f, 0.52f), new(0.82f, 0.9f, 1.08f) }),
                ("shadows", new Vector3[] { new(0.74f, 0.56f, 0.66f), new(0.48f, 0.64f, 0.84f), new(0.64f, 0.42f, 0.74f), new(0.36f, 0.46f, 0.8f) }));

            var document = Root("UI").GetComponent<UIDocument>();
            Object.DestroyImmediate(document.GetComponent<Lettering>());
            document.visualTreeAsset = Load<VisualTreeAsset>(Folder + "UI/Counter.uxml");
            var text = document.gameObject.AddComponent<CounterText>();
            Set(text, ("view", camera), ("slip", Paper(stage, "Order Slip", 640f, 592f, 2.04f, 0f)));

            // The test scene's film already knows its hands, threads and crumbs.
            var film = stage.GetComponent<TwinsOrder>();
            var known = new SerializedObject(film);
            Object[] Known(string field) => Enumerable.Range(0, known.FindProperty(field).arraySize).Select(i => known.FindProperty(field).GetArrayElementAtIndex(i).objectReferenceValue).ToArray();
            Object[] hands = Known("scaleHands"), threads = Known("threads"), crumbs = Known("crumbs");
            Object.DestroyImmediate(film);

            Material item = Saved("StageItem", () => new Material(_clay));
            item.CopyPropertiesFromMaterial(_clay);
            item.SetFloat("_ClayScale", 0.8f);
            EditorUtility.SetDirty(item);
            Material gold = Saved("StageGold", () => new Material(item));
            gold.CopyPropertiesFromMaterial(item);
            gold.SetFloat("_Metal", 1f);
            EditorUtility.SetDirty(gold);
            Material shade = Saved("StageShadow", () => new Material(Load<Material>(Frame + "CheeseShadow.mat")));
            shade.SetFloat("_Height", 0.52f);
            shade.SetFloat("_FarEdge", 1.54f);
            EditorUtility.SetDirty(shade);

            var sounds = stage.gameObject.AddComponent<DaySounds>();
            Set(sounds, ("music", Load<AudioClip>(Audio + "MUS_OnionCapers.mp3")), ("boing", Sound("Boing")), ("zip", Sound("Zip")), ("smooch", Sound("Smooch")),
                ("stretch", Sound("Stretch")), ("twang", Sound("Twang")), ("whistleDown", Sound("WhistleDown")), ("whistleTone", Sound("WhistleTone")), ("gulp", Sound("Gulp")), ("plop", Sound("Plop")),
                ("glad", Voices("Glad")), ("talk", Voices("Talk")), ("sad", Voices("Sad")));

            Material rind = Load<Material>(Twins + "TwinsCheeseRind.mat"), flesh = Load<Material>(Twins + "TwinsCheeseFlesh.mat");
            var board = Root("Board").GetComponent<SwipeBoard>();
            Transform cuttingBoard = shop.Find("Cutting Board");

            var menuText = Page("Main Menu UI", document, "Menu").gameObject.AddComponent<MenuText>();
            Set(menuText, ("board", Paper(stage, "Wall of Fame", 640f, 342f, -0.3f, 0.008f)));
            var menu = stage.gameObject.AddComponent<MainMenu>();
            Set(menu, ("board", board), ("text", menuText), ("time", time), ("sounds", sounds), ("hint", Hint(board)), ("crumbs", crumbs), ("cuttingBoard", cuttingBoard),
                ("cheeseRind", rind), ("cheeseFlesh", flesh), ("counterShadow", shade));

            var final = Page("Final UI", document, "Final").gameObject.AddComponent<FinalScreen>();
            Transform best = Paper(stage, "Best Games Board", 1000f, 259f, -0.3f, -0.02f);
            // In front of the slab, under the first line.
            Transform strip = Thing("Best Games Strip", best, new Vector3(0f, (259f - 202f) * 10.9f / 1454f, 0.06f), Sculpted("Best Games Strip"), _clay);
            Set(final, ("receipt", Paper(stage, "Receipt", 670f, 322f, 2.2f, 0.01f)), ("credits", Paper(stage, "Credits Slip", 316f, 582f, 2f, 0.008f)), ("board", best), ("strip", strip));

            CustomerGroup twins = groups.First(g => g.name == "Order twins");
            Set(stage.gameObject.AddComponent<Recolour>(), ("shop", shop), ("cuttingBoard", cuttingBoard), ("twins", twins.Customers.Select(c => c.transform).ToArray()),
                ("jumpers", Using("MotionJumper", twins.transform)), ("sleeves", Using("MotionSleeve", _scene.GetRootGameObjects().Select(g => g.transform).ToArray())));

            Set(stage.gameObject.AddComponent<Day>(), ("board", board), ("text", text), ("menu", menu), ("final", final), ("time", time), ("shelves", shelves), ("sounds", sounds), ("groups", groups),
                ("scaleHands", hands), ("dials", dials), ("cuttingBoard", cuttingBoard), ("threads", threads), ("crumbs", crumbs),
                ("cheeseRind", rind), ("cheeseFlesh", flesh), ("clay", item), ("gold", gold), ("counterShadow", shade), ("pupil", Pupil(stage)),
                ("buttonHole", ButtonHole(stage)), ("figure", RoundFigure(stage, item, shade)));

            ClayLetters(stage, camera, time, document, menuText, final);

            // A scene cannot be saved over an open one.
            if (replaces) EditorSceneManager.CloseScene(opened, true);
            if (!EditorSceneManager.SaveScene(_scene, ScenePath)) throw new Exception("The scene was not saved");
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(frame);
            if (SceneManager.sceneCount > 1) EditorSceneManager.CloseScene(_scene, true);
        }
        AssetDatabase.SaveAssets();
        return "Built " + ScenePath;
    }

    // The big words, the buttons, the knives and the mice: docs/art/clay-lettering.md. The models come from Source~/sculpt_letters.py and sculpt_hints.py.
    static void ClayLetters(Transform stage, Camera camera, TimeOfDay time, UIDocument counter, MenuText menu, FinalScreen final)
    {
        // The lump of a button is stretched to its width and changes colour, so the game reads it.
        IEnumerable<Mesh> meshes = Clays("SM_Letters.fbx", true).Concat(Clays("SM_Hints.fbx", false));
        Material clay = Saved("StageLetters", () => new Material(_clay));
        clay.CopyPropertiesFromMaterial(_clay);
        clay.SetFloat("_ClayScale", 1.6f);
        EditorUtility.SetDirty(clay);
        Set(New("Clay Type", stage).gameObject.AddComponent<ClayType>(), ("view", camera), ("time", time), ("clay", clay),
            ("meshes", meshes.ToArray()),
            ("pages", new[] { counter, menu.GetComponent<UIDocument>(), final.GetComponent<UIDocument>() }));
    }

    static IEnumerable<Mesh> Clays(string file, bool isReadable)
    {
        var importer = (ModelImporter)AssetImporter.GetAtPath(Meshes + file);
        if (importer.isReadable != isReadable || importer.materialImportMode != ModelImporterMaterialImportMode.None || importer.animationType != ModelImporterAnimationType.None)
        {
            importer.isReadable = isReadable;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.animationType = ModelImporterAnimationType.None;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAllAssetsAtPath(Meshes + file).OfType<Mesh>().OrderBy(m => m.name, StringComparer.Ordinal);
    }

    // ---------- the shop ----------

    // Made by Audio/Source~/Sounds.cs out of the downloads.
    static AudioClip Sound(string name) => Load<AudioClip>(Audio + "Cut/SFX_" + name + ".wav");
    static AudioClip[] Voices(string mood) => new[] { Sound(mood + "A"), Sound(mood + "B"), Sound(mood + "C") };

    static Transform Root(string name) => _scene.GetRootGameObjects().First(g => g.name == name).transform;

    static Transform Bring(Scene from, string name, Transform stage)
    {
        GameObject copy = Object.Instantiate(from.GetRootGameObjects().First(g => g.name == name));
        copy.name = name;
        SceneManager.MoveGameObjectToScene(copy, _scene);
        copy.transform.SetParent(stage, false);
        return copy.transform;
    }

    // Switched off: the game makes copies.
    static GameObject Pupil(Transform stage)
    {
        Transform pupil = Joint("Pupil of the Round One", stage, Vector3.zero, Load<Material>(Twins + "ClayTwinA.mat"), "Pupil L");
        pupil.gameObject.SetActive(false);
        return pupil.gameObject;
    }

    // The meshes come from Source~/sculpt_round.py.
    static Mesh[] RoundParts(string kind, Type names)
    {
        Dictionary<string, Mesh> meshes = Clays("SM_RoundFigure.fbx", false).ToDictionary(m => m.name);
        return Enum.GetNames(names).Select(name => meshes[$"SM_Round_{kind}_{name}"]).ToArray();
    }

    static GameObject ButtonHole(Transform stage)
    {
        Transform hole = New("Button Hole of the Round One", stage);
        HalfTurned("Mesh", hole, Clays("SM_RoundFigure.fbx", false).First(m => m.name == "SM_Round_Hole"), Load<Material>(Twins + "ClayTwinA.mat"));
        hole.gameObject.SetActive(false);
        return hole.gameObject;
    }

    static RoundFigure RoundFigure(Transform stage, Material clay, Material shade)
    {
        Transform figure = New("Figure of the Round One", stage), head = New("Head", figure);
        head.localPosition = At(new(0f, 2.02f, 0f));
        Mesh[] bodies = RoundParts("Body", typeof(RoundFigure.Pose)), faces = RoundParts("Head", typeof(RoundFigure.Face));

        // Like CounterShadow: darkens the counter and not the neighbours.
        MeshFilter[] WithShadow(Transform parent, Mesh mesh)
        {
            MeshFilter seen = HalfTurned("Mesh", parent, mesh, clay), shadow = HalfTurned("Shadow on the Counter", parent, mesh, shade);
            seen.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            shadow.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            return new[] { seen, shadow };
        }

        var made = figure.gameObject.AddComponent<RoundFigure>();
        Set(made, ("bodies", bodies), ("faces", faces), ("body", WithShadow(figure, bodies[0])), ("face", WithShadow(head, faces[0])), ("head", head));
        figure.gameObject.SetActive(false);
        return made;
    }

    // Blender's models look away from the player.
    static MeshFilter HalfTurned(string name, Transform parent, Mesh mesh, Material material)
    {
        Transform thing = Thing(name, parent, Vector3.zero, mesh, material);
        thing.localRotation = Quaternion.Euler(0f, 180f, 0f);
        return thing.GetComponent<MeshFilter>();
    }

    static Light Daylight()
    {
        var sun = Root("Light").GetComponent<Light>();
        // Towards the light in the mock-ups: the same for everything, all day.
        sun.transform.rotation = Quaternion.LookRotation(-At(new Vector3(-0.5f, 0.78f, 0.62f)));
        sun.color = new Color(0.97f, 0.92f, 0.82f).gamma;
        return sun;
    }

    static Shelves Shelve(Transform goods)
    {
        const float a = 1f, b = 2.05f, c = 3.1f;
        Vector3[] places =
        {
            new(-3.9f, a, -0.8f), new(3.9f, c, -0.8f), new(-3.96f, c, -0.6f), new(3.94f, a, -0.7f), new(-3.9f, b, -0.8f),
            new(3.94f, b, -0.7f), new(4.08f, c, 0.3f), new(-4.08f, a, 0.3f), new(4f, a, 0.2f)
        };
        GameObject Gift(int i, string mesh) => Thing(mesh, goods, places[i - 1], Load<Mesh>(Meshes + "SM_" + mesh.Replace(" ", "") + ".asset"), _clay).gameObject;
        GameObject Good(string name) => goods.Find(name).gameObject;
        GameObject[] gifts =
        {
            Good("Gift 1 Bow Tie"), Good("Gift 2 Scale"), Gift(3, "Gift 3 Hat"), Gift(4, "Gift 4 Mane"), Gift(5, "Gift 5 Patches"),
            Gift(6, "Gift 6 Tooth"), Gift(7, "Gift 7 Button"), Gift(8, "Gift 8 Mask"), Gift(9, "Gift 9 Crown")
        };
        // Turned to the player a little, as the first two.
        for (int i = 2; i < gifts.Length; i++) gifts[i].transform.localRotation = Quaternion.Euler(0f, places[i].x < 0f ? -23f : 23f, 0f);
        GameObject[] sold =
        {
            Thing("Wheel of the First Day", goods, places[0], Load<Mesh>(Frame + "Meshes/SM_WheelOrange.asset"), _clay).gameObject,
            Thing("Wheel under the Beam", goods, places[1], Load<Mesh>(Frame + "Meshes/SM_WheelRed.asset"), _clay).gameObject,
            Good("Half Wheel Red"), Good("Wheel Orange"), Good("Wheel Blue"), Good("Half Wheel Blue"), Good("Jar Olive"), Good("Jar Purple"), Good("Wheel Red")
        };
        var shelves = goods.gameObject.AddComponent<Shelves>();
        Set(shelves, ("sold", sold), ("gifts", gifts), ("hanging", new[] { "Garlic", "Salami 1", "Salami 2", "Salami 3", "Lamp" }.Select(Good).ToArray()));
        return shelves;
    }

    static ClayDial[] Dials(Transform stage)
    {
        Transform all = New("Kitchen Scales", stage);
        Mesh Part(string name) => Load<Mesh>(Meshes + "SM_Dial" + name + ".asset");
        return Enumerable.Range(1, 6).Select(i =>
        {
            Transform dial = New("Kitchen Scale " + i, all);
            Thing("Box", dial, Vector3.zero, Part("Box"), _clay);
            Transform needle = Thing("Needle", dial, new Vector3(0f, 0.46f, 0.45f), Part("Needle"), _clay), plate = Thing("Plate", dial, new Vector3(0f, 1.14f, 0f), Part("Plate"), _clay);
            var scale = dial.gameObject.AddComponent<ClayDial>();
            Set(scale, ("needle", needle), ("plate", plate));
            return scale;
        }).ToArray();
    }

    // ---------- the main menu and the end ----------

    // In front of the plain sky, behind the hills.
    static DawnSky Dawn(Transform stage)
    {
        Transform dawn = Thing("Dawn Sky", stage, new Vector3(0f, 0f, -4.15f), Sculpted("Dawn Sky"), _clay);
        dawn.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        return dawn.gameObject.AddComponent<DawnSky>();
    }

    /// <summary>A sheet or a board from Papers.cs with its middle at this pixel of the mock-up, 1280 x 720.</summary>
    static Transform Paper(Transform stage, string name, float x, float y, float z, float tilt)
    {
        Transform paper = Thing(name, stage, Pixel(x, y, z), Sculpted(name), _clay);
        paper.localRotation = Quaternion.Euler(0f, 0f, tilt * Mathf.Rad2Deg);
        return paper;
    }

    // The camera of the mock-ups: from (0, 2.15, 10.6) to (0, 1.78, 0), focal length 2.02.
    static Vector3 Pixel(float x, float y, float z)
    {
        Vector3 eye = new(0f, 2.15f, 10.6f), ahead = (new Vector3(0f, 1.78f, 0f) - eye).normalized, right = Vector3.right, up = new(0f, -ahead.z, ahead.y);
        Vector3 ray = ahead * 2.02f + right * ((x - 640f) / 720f) + up * ((360f - y) / 720f);
        return eye + ray * ((z - eye.z) / ray.z);
    }

    // Another layer of words over the same window.
    static UIDocument Page(string name, UIDocument counter, string page)
    {
        var document = New(name, null).gameObject.AddComponent<UIDocument>();
        document.panelSettings = counter.panelSettings;
        document.visualTreeAsset = Load<VisualTreeAsset>(Folder + "UI/" + page + ".uxml");
        document.sortingOrder = 1;
        return document;
    }

    // The dashes of the swipe, once more: they show where to cut.
    static CutLine Hint(SwipeBoard board)
    {
        var line = (CutLine)new SerializedObject(board).FindProperty("cutLine").objectReferenceValue;
        GameObject hint = Object.Instantiate(line.gameObject);
        // A copy without a parent lands in the scene that was open before.
        SceneManager.MoveGameObjectToScene(hint, _scene);
        hint.name = "Hint Line";
        // Cream, as in the mock-up; the swipe itself stays dark.
        Material cream = Saved("StageHint", () => new Material(hint.GetComponent<LineRenderer>().sharedMaterial));
        cream.SetColor("_BaseColor", ColorUtility.TryParseHtmlString("#F8EBCB", out Color c) ? c : Color.white);
        EditorUtility.SetDirty(cream);
        hint.GetComponent<LineRenderer>().sharedMaterial = cream;
        return hint.GetComponent<CutLine>();
    }

    static Renderer[] Using(string material, params Transform[] roots) =>
        roots.SelectMany(r => r.GetComponentsInChildren<Renderer>(true)).Where(r => r.sharedMaterial != null && r.sharedMaterial.name == material).ToArray();

    // ---------- the customers ----------

    const string Skin1 = "#F0BE98", Skin2 = "#E9A27C", Skin3 = "#D98B6A", Skin4 = "#8A4B36", Hair = "#7A3E22";

    // How far from the middle two customers stand behind their scales: closer, and the result label would cover the pieces.
    const float PairApart = 2.1f;

    static CustomerGroup[] Customers(Transform stage)
    {
        Transform all = New("Customers", stage);
        var groups = new List<CustomerGroup>();

        CustomerGroup Group(string order, params Customer[] customers)
        {
            var group = New("Order " + order, all).gameObject.AddComponent<CustomerGroup>();
            foreach (Customer each in customers)
            {
                each.transform.SetParent(group.transform, false);
                // The neck is beside its head, not inside it: its points are in the axes of the scene.
                if (new SerializedObject(each).FindProperty("neck").objectReferenceValue is ClaySausage neck) neck.transform.SetParent(group.transform, false);
            }
            Set(group, ("order", order), ("customers", customers));
            groups.Add(group);
            return group;
        }

        // Behind the scales everybody stands in one row; small ones stand on something, or the scale would hide them.
        Vector3 Row(int i, int count, float spacing, float size, float more = 0f) => new((i - (count - 1) * 0.5f) * spacing, Mathf.Max(0.38f + 2.6f * size, 2.35f) + more, -1.3f);
        Who Side(string name, int side, string skin, string sleeve) => new()
        {
            Name = name, Parts = new[] { name }, Side = side, Skin = skin, Sleeve = sleeve, Brows = Hair,
            Waits = new Vector3(side * 2.25f, 2.42f, -1.3f), Weighs = new Vector3(side * PairApart, 2.95f, -1.3f), Shift = side < 0 ? 0 : 7
        };

        // 1. The twins come from the test scene.
        Group("twins", new[] { -1, 1 }.Select(side =>
        {
            Transform twin = stage.Find(side < 0 ? "Twin Left" : "Twin Right"), place = New(twin.name, all);
            twin.SetParent(place, false);
            twin.name = "Puppet";
            var puppet = twin.GetComponent<TwinPuppet>();
            Set(puppet, ("standingDepth", 0f));
            var customer = place.gameObject.AddComponent<Customer>();
            Set(customer, ("puppet", puppet), ("waiting", new Vector3(side * 2.25f, 2.42f, -1.3f)), ("weighing", new Vector3(side * PairApart, 2.95f, -1.3f)), ("shift", 0));
            return customer;
        }).ToArray());

        // 2 and 6. The dragon: one body behind the cheese, the necks go round it.
        const string green = "#5C9E3E";
        Who Dragon(string name, int side, Vector3 waits, float size, Vector3 weighs, float root, int shift) => new()
        {
            Name = name, Parts = new[] { "Dragon" }, Side = side, Skin = green, Sleeve = green, Brows = "#2F5E33", Waits = waits, Weighs = weighs, Size = size, WeighingSize = 0.9f, Shift = shift,
            Eyes = new Vector3(0f, 0.15f, 0.02f), Mouth = new Vector3(0f, 0.03f, 0.28f), MouthSize = 0.8f, HasNeck = true, NeckRoot = new Vector3(root, 1.3f, -1.75f)
        };
        void Trunk(CustomerGroup group)
        {
            var place = new Vector3(0f, 0.9f, -1.9f);
            Transform body = Thing("Trunk", group.transform, place, Sculpted("Dragon Trunk Body"), _clay);
            Set(group, ("body", body), ("bodyPlace", place));
        }
        Trunk(Group("dragon2", Put(all, Dragon("Head Left", -1, new(-2.3f, 2.6f, -1.3f), 0.95f, new(-PairApart, 2.95f, -1.3f), -0.85f, 0)), Put(all, Dragon("Head Right", 1, new(2.3f, 2.6f, -1.3f), 0.95f, new(PairApart, 2.95f, -1.3f), 0.85f, 7))));

        // 3. Two in front, two behind them, taller.
        const string cloth = "#3D6FA8";
        Who Musketeer(int i, float x, string skin, string brows)
        {
            bool back = i is 1 or 4;
            return new Who
            {
                Name = "Musketeer " + i, Parts = new[] { "Musketeer " + i }, Side = x < 0 ? -1 : 1, Skin = skin, Sleeve = cloth, Brows = brows, Mouth = new Vector3(0f, -0.1f, 0f),
                // The two behind do the same, half a loop apart.
                Shift = i == 4 ? 38 : 5 * i,
                Waits = back ? new(x, 2.68f, -1.9f) : new(x, 1.75f, -1.3f), Size = 0.74f, WeighingSize = 0.8f, Weighs = Row(i - 1, 4, 1.75f, 0.8f, i % 2 == 0 ? 0.1f : 0.2f),
                // The two behind have nothing to lean on.
                Stance = back ? Stance.ArmsCrossed : Stance.OnTheBelly
            };
        }
        Group("musketeers", Put(all, Musketeer(1, -2.95f, Skin1, "#2E2030")), Put(all, Musketeer(2, -2.02f, Skin3, "#8A4426")), Put(all, Musketeer(3, 2.02f, Skin1, "#A9A296")), Put(all, Musketeer(4, 2.95f, Skin2, "#B4622C")));

        // 4. The size shows the share. The mouse comes back in the epilogue.
        Who mouse = Side("Mouse", 1, "#8F90A6", "#8F90A6");
        (mouse.Waits, mouse.Size, mouse.Weighs, mouse.WeighingSize) = (new(2.15f, 1.5f, -1.3f), 0.55f, new(1.5f, 2.6f, -1.3f), 0.66f);
        (mouse.Eyes, mouse.Mouth, mouse.MouthSize, mouse.Brows) = (new(0f, 0.04f, 0.02f), new(0f, -0.05f, 0.08f), 0.7f, "#5C5D72");
        Who lion = Side("Lion", -1, "#A9542C", "#A9542C");
        (lion.Waits, lion.Size, lion.Weighs, lion.WeighingSize) = (new(-2.2f, 2.75f, -1.3f), 1.15f, new(-1.5f, 3.1f, -1.3f), 1.05f);
        (lion.Eyes, lion.Mouth, lion.Brows) = (new(0f, 0.06f, 0f), new(0f, -0.09f, 0.08f), "#5E2A1E");
        Group("lion", Put(all, lion), Put(all, mouse));
        Group("moon", Put(all, mouse));

        // 5.
        Who husband = Side("Husband", -1, "#DB8F62", "#8DB4D6"), wife = Side("Wife", 1, Skin1, "#DD7FA4");
        husband.Mouth = new Vector3(0f, -0.13f, 0f);
        (husband.Brows, wife.Brows) = ("#8A4426", "#8A4426");
        Group("couple", Put(all, husband), Put(all, wife));

        // 6. The dragon returns with one more head.
        Trunk(Group("dragon3",
            Put(all, Dragon("Head Left", -1, new(-2.75f, 2.95f, -1.8f), 0.85f, new(-2.1f, 2.95f, -1.3f), -0.95f, 0)),
            Put(all, Dragon("Head Middle", -1, new(-2f, 1.7f, -1.15f), 0.85f, new(0f, 3.1f, -1.3f), -0.4f, 9)),
            Put(all, Dragon("Head Right", 1, new(2.3f, 2.6f, -1.3f), 0.9f, new(2.1f, 2.95f, -1.3f), 0.85f, 5))));

        // 8. Boss, safecracker, lookout: 3 to 2 to 1, also by size.
        const string jumper = "#2B2230";
        Who boss = Side("Boss", -1, Skin1, jumper), safecracker = Side("Safecracker", 1, Skin3, jumper), lookout = Side("Lookout", 1, Skin2, jumper);
        (boss.Waits, boss.Weighs, boss.WeighingSize) = (new(-2.3f, 2.45f, -1.3f), Row(0, 3, 2.1f, 0.95f, 0.15f), 0.95f);
        (safecracker.Waits, safecracker.Size, safecracker.Weighs, safecracker.WeighingSize) = (new(2.95f, 2.75f, -1.9f), 0.82f, Row(1, 3, 2.1f, 0.85f, 0.25f), 0.85f);
        (lookout.Waits, lookout.Size, lookout.Weighs, lookout.WeighingSize, lookout.Shift) = (new(1.98f, 1.72f, -1.2f), 0.68f, Row(2, 3, 2.1f, 0.72f, 0.35f), 0.72f, 13);
        safecracker.Stance = Stance.ArmsCrossed;
        boss.Mouth = safecracker.Mouth = new Vector3(0f, -0.1f, 0f);
        Group("robbers", Put(all, boss), Put(all, safecracker), Put(all, lookout));

        // 9. Three and three; from left to right as at the scales.
        (string name, string robe, string skin, float x, bool back)[] kings =
        {
            ("Green", "#69A04A", Skin1, -3.1f, false), ("Red", "#B0352C", Skin4, -2.55f, true), ("Orange", "#DE8A34", Skin2, -1.98f, false),
            ("Blue", "#3F76BE", Skin1, 1.98f, false), ("Purple", "#7E4A9E", Skin3, 2.55f, true), ("Pink", "#E08AAE", Skin2, 3.1f, false)
        };
        Group("kings", kings.Select((k, i) => Put(all, new Who
        {
            Name = "King " + k.name, Parts = new[] { "King " + k.name }, Side = k.x < 0 ? -1 : 1, Skin = k.skin, Sleeve = k.robe, Brows = k.skin == Skin4 ? "#3A1C18" : Hair, Shift = 7 * i, Stance = !k.back ? Stance.OnTheBelly : k.x < 0 ? Stance.HandsOnHips : Stance.ArmsCrossed,
            Waits = k.back ? new(k.x, 2.62f, -1.9f) : new(k.x, 1.62f, -1.25f), Size = 0.6f, WeighingSize = 0.62f, Weighs = Row(i, 6, 1.3f, 0.62f), Mouth = new Vector3(0f, k.name == "Red" ? -0.1f : -0.06f, 0f)
        })).ToArray());
        return groups.ToArray();
    }

    /// <summary>A puppet with the twins' eyes, mouths and arms round its own head and body.</summary>
    static Customer Put(Transform parent, Who who)
    {
        // The place and the size are the customer's, the movements are the puppet's.
        Transform place = New(who.Name, parent), root = New("Puppet", place), head = New("Head", root);
        string model = who.Parts[0];
        Thing("Head Mesh", head, Vector3.zero, Sculpted(model + " Head"), _clay);
        foreach (string hat in new[] { "Hat", "Crown" })
            if (Sculpted($"{model} {hat}", true) is { } mesh) Thing(hat, head, Vector3.zero, mesh, _clay).GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        if (!who.HasNeck) Thing("Body Mesh", root, Vector3.zero, Sculpted(model + " Body"), _clay);

        Material twin = Load<Material>(Twins + "ClayTwinA.mat"), skin = Tinted(who.Skin), brow = Tinted(who.Brows);
        // Scaled round the middle between the eyes, and round the middle of the mouth.
        Transform Moved(string name, Vector3 centre, Vector3 by, float size)
        {
            Transform moved = New(name, head);
            moved.localPosition = At(centre * (1f - size) + by);
            moved.localScale = Vector3.one * size;
            return moved;
        }
        Transform look = Moved("Eyes", new Vector3(0f, 0.13f, 0.36f), who.Eyes, who.EyeSize), mouth = Moved("Mouths", new Vector3(0f, -0.38f, 0.45f), who.Mouth, who.MouthSize);

        Transform Eye(string name, string pivot, Material material, string part, string e) =>
            Joint(name + " " + e, look, _pivots[$"{pivot} {e}"] - HeadCentre, material, part + " " + e);
        Transform[] Pair(Func<string, Transform> make) => new[] { make("L"), make("R") };
        Transform[] eyes = Pair(e => Eye("Eye", "Eye", twin, "Eye", e));
        Transform[] pupils = eyes.Select((eye, i) => Joint("Pupil", eye, Vector3.zero, twin, i == 0 ? "Pupil L" : "Pupil R")).ToArray();
        GameObject Mouth(string name, Vector3 pivot, Material material, string part) => Joint(name, mouth, pivot - HeadCentre, material, part).gameObject;
        string own = OwnSkin(who.Skin);

        var hands = Array.Empty<Transform>();
        var arms = Array.Empty<ClaySausage>();
        var fingers = Array.Empty<Transform>();
        if (!who.HasNeck)
        {
            hands = Pair(e => Joint("Hand " + e, root, Vector3.zero, skin, "Palm " + e));
            Transform[] Fingers(Transform hand) => Enumerable.Range(0, 3).Select(i => Joint("Finger " + (i + 1), hand, new Vector3((i - 1) * 0.115f, -0.02f, 0.08f), skin, "Finger")).ToArray();
            Fingers(hands[0]);
            fingers = Fingers(hands[1]);
            arms = new[] { "L", "R" }.Select(e => Sausage("Arm " + e, root, Tinted(who.Sleeve))).ToArray();
        }

        var puppet = root.gameObject.AddComponent<TwinPuppet>();
        Set(puppet, ("side", who.Side), ("head", head), ("standingDepth", 0f), ("eyes", eyes), ("pupils", pupils),
            ("brows", Pair(e => Eye("Brow", "Brow", brow, "Brow", e))), ("shutEyes", Pair(e => Eye("Shut Eye", "Eye", twin, "Blink" + own, e))), ("lids", Pair(e => Eye("Lid", "Eye", skin, "Lid", e))),
            ("smile", Mouth("Mouth Smile", _pivots["Mouth Happy"], twin, "Mouth Happy")), ("sad", Mouth("Mouth Sad", _pivots["Mouth Sad"], twin, "Mouth Sad")),
            ("flat", Mouth("Mouth Flat", new Vector3(0f, 2.03f, 0.46f), twin, "Mouth Flat")), ("gape", Mouth("Mouth Round", new Vector3(0f, 2.01f, 0.45f), twin, "Mouth Round")),
            ("grin", Mouth("Mouth Grin", new Vector3(0f, 2.06f, 0.43f), twin, "Mouth Grin" + own)), ("tongue", Mouth("Tongue", new Vector3(0.06f, 2.07f, 0.5f), twin, "Tongue")),
            ("arms", arms), ("hands", hands), ("fingers", fingers));

        var customer = place.gameObject.AddComponent<Customer>();
        Set(customer, ("puppet", puppet), ("waiting", who.Waits), ("weighing", who.Weighs), ("size", who.Size), ("weighingSize", who.WeighingSize), ("shift", who.Shift), ("stance", (int)who.Stance));
        if (who.HasNeck) Set(customer, ("neck", Sausage("Neck of " + who.Name, parent, skin)), ("neckRoot", who.NeckRoot));
        return customer;
    }

    /// <summary>The shut eyes and the grin have skin round them, so every skin has its own. Returns what to add to the name of the part.</summary>
    static string OwnSkin(string hex)
    {
        if (hex == Skin2) return "";
        string mark = " " + hex.Substring(1);
        foreach (string part in new[] { "Blink L", "Blink R", "Mouth Grin" })
        {
            string name = part.StartsWith("Blink") ? $"Blink{mark} {part[^1]}" : part + mark;
            if (_parts.ContainsKey(name)) continue;
            (Mesh mesh, Quaternion turn, Vector3 size) = _parts[part];
            _parts[name] = (Repaint(mesh, name, hex), turn, size);
        }
        return mark;
    }

    static Mesh Repaint(Mesh from, string name, string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color skin);
        string path = $"{Meshes}SM_{name.Replace(" ", "")}.asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh == null) AssetDatabase.CreateAsset(mesh = new Mesh(), path);
        mesh.Clear();
        using Mesh.MeshDataArray all = MeshUtility.AcquireReadOnlyMeshData(from);
        Mesh.MeshData data = all[0];
        var points = new List<Vector3>();
        var normals = new List<Vector3>();
        var open = new List<Vector2>();
        using var vertices = new Unity.Collections.NativeArray<Vector3>(data.vertexCount, Unity.Collections.Allocator.Temp);
        using var directions = new Unity.Collections.NativeArray<Vector3>(data.vertexCount, Unity.Collections.Allocator.Temp);
        using var colours = new Unity.Collections.NativeArray<Color32>(data.vertexCount, Unity.Collections.Allocator.Temp);
        using var light = new Unity.Collections.NativeArray<Vector2>(data.vertexCount, Unity.Collections.Allocator.Temp);
        using var indices = new Unity.Collections.NativeArray<int>(data.GetSubMesh(0).indexCount, Unity.Collections.Allocator.Temp);
        data.GetVertices(vertices);
        data.GetNormals(directions);
        data.GetColors(colours);
        if (data.HasVertexAttribute(VertexAttribute.TexCoord0)) data.GetUVs(0, light);
        data.GetIndices(indices, 0);
        mesh.SetVertices(vertices);
        mesh.SetNormals(directions);
        mesh.SetUVs(0, light);
        mesh.SetColors(colours.Select(c =>
        {
            // The colour is the twins' skin, or a step from it to the dark line; anything else stays.
            Vector3 a = new(TwinSkin.r, TwinSkin.g, TwinSkin.b), way = new Vector3(Dark.r, Dark.g, Dark.b) - a, p = new Vector3(c.r, c.g, c.b) - a;
            float t = Mathf.Clamp01(Vector3.Dot(p, way) / way.sqrMagnitude);
            if ((p - way * t).magnitude > 30f) return c;
            Color32 made = Color.Lerp(skin, Dark, t);
            made.a = c.a;
            return made;
        }).ToArray());
        mesh.SetIndices(indices, MeshTopology.Triangles, 0);
        mesh.RecalculateBounds();
        MeshUtility.SetMeshCompression(mesh, ModelImporterMeshCompression.Medium);
        EditorUtility.SetDirty(mesh);
        return mesh;
    }

    // ---------- helpers ----------

    // From the axes of the mock-ups (z towards the viewer) to Unity.
    static Vector3 At(Vector3 p) => new(p.x, p.y, -p.z);

    static Transform New(string name, Transform parent)
    {
        var thing = new GameObject(name);
        SceneManager.MoveGameObjectToScene(thing, _scene);
        if (parent != null) thing.transform.SetParent(parent, false);
        return thing.transform;
    }

    static Transform Thing(string name, Transform parent, Vector3 place, Mesh mesh, Material material)
    {
        Transform thing = New(name, parent);
        thing.localPosition = At(place);
        thing.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        thing.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
        return thing;
    }

    /// <summary>An empty object that moves, with the twins' meshes inside: they come half a turn round and twice as large.</summary>
    static Transform Joint(string name, Transform parent, Vector3 pivot, Material material, params string[] parts)
    {
        Transform joint = New(name, parent);
        joint.localPosition = At(pivot);
        foreach (string part in parts)
        {
            (Mesh mesh, Quaternion turn, Vector3 size) = _parts[part];
            Transform body = Thing(part + " Mesh", joint, Vector3.zero, mesh, material);
            body.localRotation = Quaternion.Euler(0f, 180f, 0f) * turn;
            body.localScale = size * 0.5f;
        }
        return joint;
    }

    static ClaySausage Sausage(string name, Transform parent, Material material)
    {
        var sausage = New(name, parent).gameObject.AddComponent<ClaySausage>();
        sausage.GetComponent<MeshRenderer>().sharedMaterial = material;
        return sausage;
    }

    static void ReadParts()
    {
        _parts = new Dictionary<string, (Mesh, Quaternion, Vector3)>();
        _pivots = new Dictionary<string, Vector3>();
        foreach (MeshFilter part in Load<GameObject>(Motion + "SM_TwinsMotion.fbx").GetComponentsInChildren<MeshFilter>(true))
            _parts[part.name.Replace("SM_Motion_", "").Replace('_', ' ')] = (part.sharedMesh, part.transform.rotation, part.transform.lossyScale);
        foreach (MeshFilter part in Load<GameObject>(Twins + "SM_Twin.fbx").GetComponentsInChildren<MeshFilter>(true))
        {
            string name = part.name.Replace("SM_Twin_", "").Replace('_', ' ');
            _parts[name] = (part.sharedMesh, part.transform.rotation, part.transform.lossyScale);
            Vector3 p = part.transform.position / 2f;
            _pivots[name] = new Vector3(-p.x, p.y, p.z);
        }
    }

    static Mesh Sculpted(string name, bool optional = false)
    {
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>($"{Meshes}SM_{name.Replace(" ", "")}.asset");
        return mesh != null || optional ? mesh : throw new Exception($"No mesh {name}: run Models.cs first");
    }

    static T Load<T>(string path) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        return asset != null ? asset : throw new Exception("No asset " + path);
    }

    static Material Saved(string name, Func<Material> create)
    {
        string path = $"{Materials}/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null) AssetDatabase.CreateAsset(material = create(), path);
        return material;
    }

    static Material Tinted(string hex) => Clay("Clay_" + hex.Substring(1), hex);

    static Material Clay(string name, string hex)
    {
        Material m = Saved(name, () => new Material(_clay));
        m.CopyPropertiesFromMaterial(_clay);
        m.SetFloat("_UseTint", 1f);
        m.EnableKeyword("_TINT");
        m.SetColor("_Tint", Hex(hex)[0]);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Color[] Hex(params string[] hex) => hex.Select(h => ColorUtility.TryParseHtmlString(h, out Color c) ? c : Color.magenta).ToArray();

    static void Set(Object target, params (string name, object value)[] fields)
    {
        var data = new SerializedObject(target);
        foreach ((string name, object value) in fields)
        {
            SerializedProperty field = data.FindProperty(name) ?? throw new Exception($"{target.GetType().Name} has no field {name}");
            if (value is Array list)
            {
                field.arraySize = list.Length;
                for (int i = 0; i < list.Length; i++) Set(field.GetArrayElementAtIndex(i), list.GetValue(i));
            }
            else Set(field, value);
        }
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    static void Set(SerializedProperty field, object value)
    {
        switch (value)
        {
            case int number: field.intValue = number; break;
            case float number: field.floatValue = number; break;
            case string words: field.stringValue = words; break;
            case Vector3 point: field.vector3Value = point; break;
            case Color colour: field.colorValue = colour; break;
            case Object thing: field.objectReferenceValue = thing; break;
            default: throw new Exception($"{field.propertyPath}: nothing to set");
        }
    }
}
