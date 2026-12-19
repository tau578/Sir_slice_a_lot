using System;
using System.Collections.Generic;
using System.Linq;
using SliceALot.Game;
using SliceALot.TwinsMotion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

/// <summary>
/// Builds the test scene of the agreed motion from the twins' model and the extra parts. Runs in the open editor:
/// unity command script run --file "Assets/_Project/TwinsMotion/Source~/TwinsMotion.cs" --entry TwinsMotion.Build
/// The scene that is open in the editor stays open; if it is TwinsMotion.unity, the new one takes its place. Manual changes in it are lost.
/// </summary>
public static class TwinsMotion
{
    const string Folder = "Assets/_Project/TwinsMotion/", Twins = "Assets/_Project/ClayTwins/";
    const string ScenePath = Folder + "TwinsMotion.unity", ModelPath = Folder + "SM_TwinsMotion.fbx";
    // The centre of the head in the model; poses are counted from it.
    static readonly Vector3 HeadCentre = new(0f, 2.43f, 0f);

    static Scene _scene;
    static Dictionary<string, (Mesh mesh, Quaternion turn, Vector3 size)> _parts;
    static Dictionary<string, Vector3> _pivots;

    public static string Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "The editor is busy, try later";
        AssetDatabase.ImportAsset(Folder.TrimEnd('/'), ImportAssetOptions.ImportRecursive);
        Import();
        ReadParts();
        Material jumper = Tinted("MotionJumper", "#5B3A5E"), sleeve = Tinted("MotionSleeve", "#2B2440"), cheese = Tinted("MotionThread", "#E8C878"), metal = Tinted("MotionString", "#8C86A0");
        Material clayA = Load(Twins + "ClayTwinA.mat"), clayB = Load(Twins + "ClayTwinB.mat"), wood = Load(Twins + "ClayCounter.mat");

        Scene opened = SceneManager.GetActiveScene();
        bool replaces = opened.path == ScenePath;
        if (replaces && opened.isDirty) return "TwinsMotion.unity is open with unsaved changes";
        _scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        try
        {
            // The surrounding light belongs to the active scene.
            SceneManager.SetActiveScene(_scene);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.45f, 0.45f);
            RenderSettings.skybox = null;
            SceneManager.SetActiveScene(opened);

            Transform stage = New("Stage", null);
            stage.localScale = Vector3.one * 2f;
            Camera camera = Surroundings(stage, wood);

            var twins = new[] { Twin("Twin Left", stage, -1, clayA, jumper), Twin("Twin Right", stage, 1, clayB, jumper) };

            Transform squash = New("Cheese Squash", stage), anchor = New("Cheese Anchor", squash);
            KnifeHand knifeHand = HandWithKnife(stage, clayA, sleeve);
            var scaleHands = new[] { -1, 1 }.Select(side => Hand(side < 0 ? "Scale Hand Left" : "Scale Hand Right", stage, side, clayA, sleeve, new[] { "Glove Hold" }, new[] { "Glove Open" })).ToArray();
            ClayScale scale = Scale(stage, clayA, metal);
            Transform extras = New("Threads And Crumbs", stage);
            ClaySausage[] threads = Enumerable.Range(1, 3).Select(i => Sausage("Thread " + i, extras, cheese)).ToArray();
            Transform[] crumbs = new[] { 0.06f, 0.05f, 0.045f, 0.04f }.Select((r, i) =>
            {
                Transform crumb = Primitive(PrimitiveType.Sphere, "Crumb " + (i + 1), extras, cheese);
                crumb.localScale = new Vector3(2f, 1.6f, 2f) * r;
                return crumb;
            }).ToArray();

            var line = New("Cut Line", null).gameObject.AddComponent<LineRenderer>();
            line.sharedMaterial = Load("Assets/_Project/Materials/CutLine.mat");
            line.widthMultiplier = 0.075f;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.numCornerVertices = 2;
            var cutLine = line.gameObject.AddComponent<CutLine>();
            Set(cutLine, ("view", camera), ("depth", 15.8f), ("dashPeriod", 0.018f));

            var gap = New("Gap Behind The Blade", null).gameObject.AddComponent<LineRenderer>();
            gap.sharedMaterial = Unlit("MotionGap", new Color(0.23f, 0.12f, 0.03f));
            gap.shadowCastingMode = ShadowCastingMode.Off;
            gap.receiveShadows = false;
            gap.enabled = false;

            GameObject input = New("Board", null).gameObject;
            var knife = input.AddComponent<KnifeInput>();
            knife.enabled = false;
            var board = input.AddComponent<SwipeBoard>();
            // These two materials cast no shadow: the cheese must not darken the customers.
            Set(board, ("view", camera), ("stage", stage), ("squash", squash), ("anchor", anchor), ("knife", knife), ("hand", knifeHand), ("cutLine", cutLine), ("gap", gap),
                ("rind", Load(Twins + "TwinsCheeseRind.mat")), ("flesh", Load(Twins + "TwinsCheeseFlesh.mat")));

            var document = New("UI", null).gameObject.AddComponent<UIDocument>();
            document.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/_Project/UI/HudPanel.asset");
            document.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(Folder + "UI/Lettering.uxml");
            var lettering = document.gameObject.AddComponent<Lettering>();

            Set(stage.gameObject.AddComponent<TwinsOrder>(), ("board", board), ("lettering", lettering), ("twins", twins), ("scaleHands", scaleHands),
                ("scale", scale), ("threads", threads), ("crumbs", crumbs));
            // A scene cannot be saved over an open one.
            if (replaces) EditorSceneManager.CloseScene(opened, true);
            if (!EditorSceneManager.SaveScene(_scene, ScenePath)) throw new Exception("The scene was not saved");
        }
        finally { if (SceneManager.sceneCount > 1) EditorSceneManager.CloseScene(_scene, true); }
        AssetDatabase.SaveAssets();
        return "Built " + ScenePath;
    }

    // ---------- things in the scene ----------

    static Camera Surroundings(Transform stage, Material wood)
    {
        var light = New("Light", null).gameObject.AddComponent<Light>();
        light.type = LightType.Directional;
        // The same key light as in ClayTwins.unity.
        light.transform.rotation = new Quaternion(0.35630015f, 0.3081814f, -0.12576845f, 0.87307316f);
        light.color = new Color(1f, 0.95468706f, 0.8756056f);
        light.intensity = 3.3f;
        light.shadows = LightShadows.Soft;

        // The camera of the mock-ups. It never moves.
        var camera = New("Camera", null).gameObject.AddComponent<Camera>();
        camera.gameObject.tag = "MainCamera";
        camera.gameObject.AddComponent<AudioListener>();
        camera.transform.position = At(new Vector3(0f, 2.15f, 10.6f)) * 2f;
        camera.transform.LookAt(At(new Vector3(0f, 1.78f, 0f)) * 2f);
        camera.fieldOfView = 2f * Mathf.Atan(0.5f / 2.02f) * Mathf.Rad2Deg;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.72f, 0.72f, 0.72f);
        camera.farClipPlane = 60f;

        Transform top = Primitive(PrimitiveType.Cube, "Counter Top", stage, wood), front = Primitive(PrimitiveType.Cube, "Counter Front", stage, wood);
        top.localPosition = At(new Vector3(0f, 0.1f, 0.6f));
        top.localScale = new Vector3(8.7f, 0.14f, 2.56f);
        front.localPosition = At(new Vector3(0f, -1.2f, 0.55f));
        front.localScale = new Vector3(8.3f, 2.46f, 2.2f);
        return camera;
    }

    static TwinPuppet Twin(string name, Transform stage, int side, Material clay, Material jumper)
    {
        Transform twin = New(name, stage), head = New("Head", twin);
        Joint("Torso", twin, -HeadCentre, clay, "Torso");
        Joint("Bow", twin, _pivots["Bow"] - HeadCentre, clay, "Bow");
        Transform Face(string joint, Vector3 pivot, params string[] parts) => Joint(joint, head, pivot - HeadCentre, clay, parts);
        foreach (string part in new[] { "Head", "Hair", "Nose" }) Face(part, _pivots[part], part);

        Transform[] Pair(Func<string, Transform> make) => new[] { make("L"), make("R") };
        Transform[] eyes = Pair(e => Face("Eye " + e, _pivots["Eye " + e], "Eye " + e));
        Transform[] pupils = eyes.Select((eye, i) => Joint("Pupil", eye, Vector3.zero, clay, i == 0 ? "Pupil L" : "Pupil R")).ToArray();
        Transform[] hands = Pair(e => Joint("Hand " + e, twin, Vector3.zero, clay, "Palm " + e));
        Transform[] Fingers(Transform hand) => Enumerable.Range(0, 3).Select(i => Joint("Finger " + (i + 1), hand, new Vector3((i - 1) * 0.115f, -0.02f, 0.08f), clay, "Finger")).ToArray();
        Fingers(hands[0]);

        var puppet = twin.gameObject.AddComponent<TwinPuppet>();
        Set(puppet, ("side", side), ("head", head), ("brows", Pair(e => Face("Brow " + e, _pivots["Brow " + e], "Brow " + e))), ("eyes", eyes), ("pupils", pupils),
            ("shutEyes", Pair(e => Face("Shut Eye " + e, _pivots["Eye " + e], "Blink " + e))), ("lids", Pair(e => Face("Lid " + e, _pivots["Eye " + e], "Lid " + e))),
            ("smile", Face("Mouth Smile", _pivots["Mouth Happy"], "Mouth Happy").gameObject), ("sad", Face("Mouth Sad", _pivots["Mouth Sad"], "Mouth Sad").gameObject),
            ("flat", Face("Mouth Flat", new Vector3(0f, 2.03f, 0.46f), "Mouth Flat").gameObject), ("gape", Face("Mouth Round", new Vector3(0f, 2.01f, 0.45f), "Mouth Round").gameObject),
            ("grin", Face("Mouth Grin", new Vector3(0f, 2.06f, 0.43f), "Mouth Grin").gameObject), ("tongue", Face("Tongue", new Vector3(0.06f, 2.07f, 0.5f), "Tongue").gameObject),
            ("arms", Pair(e => Sausage("Arm " + e, twin, jumper).transform).Select(t => t.GetComponent<ClaySausage>()).ToArray()), ("hands", hands), ("fingers", Fingers(hands[1])));
        return puppet;
    }

    static SirHand Hand(string name, Transform stage, int side, Material clay, Material sleeve, params string[][] poses)
    {
        Transform root = New(name, stage), glove = New("Glove", root);
        var hand = root.gameObject.AddComponent<SirHand>();
        Set(hand, ("side", side), ("glove", glove), ("poses", poses.Select(parts => Joint(parts[0], glove, Vector3.zero, clay, parts).gameObject).ToArray()),
            ("sleeve", Sausage("Sleeve", root, sleeve)));
        return hand;
    }

    static KnifeHand HandWithKnife(Transform stage, Material clay, Material sleeve)
    {
        Transform root = New("Knife Hand", stage), knife = Joint("Knife", root, Vector3.zero, clay, "Knife Handle", "Knife Blade");
        // The glove turns round the handle, so its pivot is there.
        Transform glove = New("Glove", knife);
        glove.localPosition = At(KnifeHand.Grip);
        Joint("Glove Grip", glove, -KnifeHand.Grip, clay, "Glove Grip");
        var hand = root.gameObject.AddComponent<KnifeHand>();
        Set(hand, ("knife", knife), ("glove", glove), ("sleeve", Sausage("Sleeve", root, sleeve)));
        return hand;
    }

    static ClayScale Scale(Transform stage, Material clay, Material metal)
    {
        Transform root = New("Scale", stage);
        Joint("Stand", root, Vector3.zero, clay, "Scale Stand");
        Transform beam = Joint("Beam", root, new Vector3(0f, 2f, 0f), clay, "Scale Beam");
        Transform Pan(string name)
        {
            Transform pan = Joint(name, root, Vector3.zero, clay, "Scale Pan");
            foreach (float angle in new[] { 0.52f, 2.62f, 4.71f })
            {
                Vector3 rim = At(new Vector3(Mathf.Cos(angle), 0.05f, Mathf.Sin(angle))), top = new(0f, 1.5f, 0f);
                Transform thread = Primitive(PrimitiveType.Cylinder, "String", pan, metal);
                thread.localPosition = (rim + top) / 2f;
                thread.localRotation = Quaternion.FromToRotation(Vector3.up, top - rim);
                thread.localScale = new Vector3(0.04f, (top - rim).magnitude / 2f, 0.04f);
            }
            return pan;
        }
        var scale = root.gameObject.AddComponent<ClayScale>();
        Set(scale, ("beam", beam), ("leftPan", Pan("Left Pan")), ("rightPan", Pan("Right Pan")));
        return scale;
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

    /// <summary>An empty object that moves, with the meshes inside: they come half a turn round and twice as large.</summary>
    static Transform Joint(string name, Transform parent, Vector3 pivot, Material material, params string[] parts)
    {
        Transform joint = New(name, parent);
        joint.localPosition = At(pivot);
        foreach (string part in parts)
        {
            (Mesh mesh, Quaternion turn, Vector3 size) = _parts[part];
            Transform body = New(part + " Mesh", joint);
            body.localRotation = Quaternion.Euler(0f, 180f, 0f) * turn;
            body.localScale = size * 0.5f;
            body.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            body.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
        }
        return joint;
    }

    static Transform Primitive(PrimitiveType type, string name, Transform parent, Material material)
    {
        GameObject thing = GameObject.CreatePrimitive(type);
        thing.name = name;
        SceneManager.MoveGameObjectToScene(thing, _scene);
        Object.DestroyImmediate(thing.GetComponent<Collider>());
        thing.GetComponent<Renderer>().sharedMaterial = material;
        thing.transform.SetParent(parent, false);
        return thing.transform;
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
        foreach (MeshFilter part in AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath).GetComponentsInChildren<MeshFilter>(true))
            _parts[part.name.Replace("SM_Motion_", "").Replace('_', ' ')] = (part.sharedMesh, part.transform.rotation, part.transform.lossyScale);
        foreach (MeshFilter part in AssetDatabase.LoadAssetAtPath<GameObject>(Twins + "SM_Twin.fbx").GetComponentsInChildren<MeshFilter>(true))
        {
            string name = part.name.Replace("SM_Twin_", "").Replace('_', ' ');
            _parts[name] = (part.sharedMesh, part.transform.rotation, part.transform.lossyScale);
            Vector3 p = part.transform.position / 2f;
            _pivots[name] = new Vector3(-p.x, p.y, p.z);
        }
    }

    static void Import()
    {
        var importer = (ModelImporter)AssetImporter.GetAtPath(ModelPath);
        importer.materialImportMode = ModelImporterMaterialImportMode.None;
        importer.animationType = ModelImporterAnimationType.None;
        importer.importAnimation = importer.importCameras = importer.importLights = importer.importBlendShapes = false;
        importer.importNormals = ModelImporterNormals.Import;
        importer.importTangents = ModelImporterTangents.None;
        importer.meshCompression = ModelImporterMeshCompression.Off;
        // Recolour.cs reads the colours.
        importer.isReadable = true;
        importer.SaveAndReimport();
    }

    static Material Load(string path) => AssetDatabase.LoadAssetAtPath<Material>(path) ?? throw new Exception("No material " + path);

    static Material Make(string name, Shader shader)
    {
        string path = Folder + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        material = new Material(shader);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    static Material Tinted(string name, string colour)
    {
        Material m = Make(name, AssetDatabase.LoadAssetAtPath<Shader>(Twins + "ClayPart.shader"));
        m.SetFloat("_UseTint", 1f);
        m.EnableKeyword("_TINT");
        m.SetColor("_Tint", ColorUtility.TryParseHtmlString(colour, out Color c) ? c : Color.magenta);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material Unlit(string name, Color colour)
    {
        Material m = Make(name, Shader.Find("Universal Render Pipeline/Unlit"));
        m.SetColor("_BaseColor", colour);
        EditorUtility.SetDirty(m);
        return m;
    }

    static void Set(Object target, params (string name, object value)[] fields)
    {
        var data = new SerializedObject(target);
        foreach ((string name, object value) in fields)
        {
            SerializedProperty field = data.FindProperty(name) ?? throw new Exception($"{target.GetType().Name} has no field {name}");
            switch (value)
            {
                case int number: field.intValue = number; break;
                case float number: field.floatValue = number; break;
                case Object thing: field.objectReferenceValue = thing; break;
                case Array list:
                    field.arraySize = list.Length;
                    for (int i = 0; i < list.Length; i++) field.GetArrayElementAtIndex(i).objectReferenceValue = (Object)list.GetValue(i);
                    break;
                default: throw new Exception($"{target.GetType().Name}.{name}: nothing to set");
            }
        }
        data.ApplyModifiedPropertiesWithoutUndo();
    }
}
