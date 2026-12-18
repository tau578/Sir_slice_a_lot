using System;
using System.IO;
using System.Linq;
using System.Text;
using SliceALot.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Puts the twins into a copy of the prototype scene. Runs in the open editor without compiling into the project:
/// unity command script run --file "Assets/_Project/ClayTwins/Source~/ClayTwins.cs" --entry ClayTwins.Build (or ClayTwins.Shoot)
/// Neither replaces the scene that is open in the editor.
/// </summary>
public static class ClayTwins
{
    const string Folder = "Assets/_Project/ClayTwins/";
    const string ModelPath = Folder + "SM_Twin.fbx", PrefabPath = Folder + "Twin.prefab", ScenePath = Folder + "ClayTwins.unity";
    const string Source = "Assets/_Project/Scenes/Prototype.unity";

    public static string Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "The editor is busy, try later";
        AssetDatabase.ImportAsset(Folder.TrimEnd('/'), ImportAssetOptions.ImportRecursive);
        Import();

        Material first = Clay("ClayTwinA", Vector3.zero), second = Clay("ClayTwinB", new Vector3(3.7f, 1.3f, 5.1f));
        Material cheese = Tinted("ClayRind", new Color(0.84f, 0.40f, 0.035f).gamma, true), flesh = Tinted("ClayFlesh", new Color(0.93f, 0.60f, 0.16f).gamma, true);
        Material counter = Tinted("ClayCounter", Hex("#A8643C"), false), scale = Tinted("ClayScale", Hex("#EFE6D8"), false);
        GameObject prefab = BuildPrefab(first);

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null) AssetDatabase.CopyAsset(Source, ScenePath);
        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        try
        {
            GameObject[] all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).ToArray();
            GameObject Find(string name) => all.First(g => g.name == name);
            foreach (GameObject old in scene.GetRootGameObjects().Where(g => g.name.StartsWith("Twin "))) UnityEngine.Object.DestroyImmediate(old);

            foreach (Renderer r in Find("Scale").GetComponentsInChildren<Renderer>(true)) r.sharedMaterial = scale;
            Find("Table").GetComponent<Renderer>().sharedMaterial = counter;
            foreach (MonoBehaviour part in Find("Game").GetComponents<MonoBehaviour>())
            {
                var data = new SerializedObject(part);
                if (data.FindProperty("rind") == null) continue;
                data.FindProperty("rind").objectReferenceValue = cheese;
                data.FindProperty("flesh").objectReferenceValue = flesh;
                data.FindProperty("cheeseRind").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>(Folder + "TwinsCheeseRind.mat");
                data.FindProperty("cheeseFlesh").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>(Folder + "TwinsCheeseFlesh.mat");
                data.ApplyModifiedPropertiesWithoutUndo();
            }

            // The same key light as in the approved mock-ups.
            var light = Find("Light").GetComponent<Light>();
            light.transform.rotation = new Quaternion(0.35630015f, 0.3081814f, -0.12576845f, 0.87307316f);
            light.color = new Color(1f, 0.95468706f, 0.8756056f);
            light.intensity = 3.3f;
            light.shadows = LightShadows.Soft;

            // The heads must stay in the frame at the scale, so this camera stands further back than in the prototype.
            Transform weigh = Find("Camera: Weigh").transform;
            weigh.SetPositionAndRotation(new Vector3(0f, 4.6f, -11.2f), Quaternion.Euler(8f, 0f, 0f));

            Vector3 target = Find("Cheese Anchor").transform.position;
            // Calm on the left, suspicious on the right: one model, only the parts are turned.
            Place(prefab, scene, "Twin A", -1f, first, target, -9f, 4f, false);
            Place(prefab, scene, "Twin B", 1f, second, target, 16f, -7f, true);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        finally { EditorSceneManager.CloseScene(scene, true); }
        AssetDatabase.SaveAssets();
        return "Built " + ScenePath;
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
        importer.isReadable = false;
        importer.SaveAndReimport();
    }

    static Color Hex(string text) => ColorUtility.TryParseHtmlString(text, out Color c) ? c : Color.magenta;

    static Material Load(string name)
    {
        var shader = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "ClayPart.shader");
        var material = AssetDatabase.LoadAssetAtPath<Material>(Folder + name + ".mat");
        if (material != null) return material;
        material = new Material(shader);
        AssetDatabase.CreateAsset(material, Folder + name + ".mat");
        return material;
    }

    static Material Clay(string name, Vector3 seed)
    {
        Material m = Load(name);
        m.SetVector("_Seed", seed);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material Tinted(string name, Color colour, bool cheese)
    {
        Material m = Load(name);
        m.SetFloat("_UseTint", 1f);
        m.EnableKeyword("_TINT");
        m.SetColor("_Tint", colour);
        if (!cheese)
        {
            m.SetFloat("_BumpStrength", 0.3f);
            m.SetFloat("_Fingerprints", 0.6f);
        }
        else
        {
            // Almost smooth: the player would take bumps for dents. Gloss as in variant B of the cheese.
            m.SetFloat("_BumpStrength", 0.12f);
            m.SetFloat("_Fingerprints", 0f);
            m.SetFloat("_SpecStrength", 0.16f);
            m.SetFloat("_SpecWidth", 0.48f);
            m.SetFloat("_Wrap", 0.06f);
            // Agreed in docs/art/animation.md: the cheese never casts a shadow on the customers.
            m.SetShaderPassEnabled("ShadowCaster", false);
            m.SetColor("_Glow", new Color(0.16f, 0.06f, 0f).gamma);
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    /// <summary>The model comes as separate parts; everything on the face hangs on the head.</summary>
    static GameObject BuildPrefab(Material clay)
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        Transform[] parts = model.GetComponentsInChildren<MeshFilter>().Select(f => f.transform).ToArray();
        GameObject Make(string name) => EditorUtility.CreateGameObjectWithHideFlags(name, HideFlags.HideInHierarchy);

        Scene stage = EditorSceneManager.NewPreviewScene();
        try
        {
            GameObject root = Make("Twin");
            SceneManager.MoveGameObjectToScene(root, stage);
            Transform head = null;
            foreach (Transform source in parts.OrderBy(p => p.name == "SM_Twin_Head" ? 0 : 1))
            {
                string name = source.name.Replace("SM_Twin_", "").Replace('_', ' ');
                GameObject part = Make(name);
                SceneManager.MoveGameObjectToScene(part, stage);
                part.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
                part.AddComponent<MeshRenderer>().sharedMaterial = clay;
                part.transform.SetParent(root.transform, false);
                part.transform.SetPositionAndRotation(source.position, source.rotation);
                part.transform.localScale = source.lossyScale;
                if (name == "Head") head = part.transform;
                else if (name != "Body" && name != "Bow" && !name.StartsWith("Hand")) part.transform.SetParent(head, true);
            }
            head.Find("Mouth Sad").gameObject.SetActive(false);
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.hideFlags = HideFlags.None;
            return PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }
        finally { EditorSceneManager.ClosePreviewScene(stage); }
    }

    static void Place(GameObject prefab, Scene scene, string name, float side, Material clay, Vector3 target, float browTilt, float headTilt, bool frown)
    {
        var twin = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        twin.name = name;
        Transform Part(string part) => twin.GetComponentsInChildren<Transform>(true).First(t => t.name == part);
        foreach (Renderer r in twin.GetComponentsInChildren<Renderer>(true)) r.sharedMaterial = clay;

        // The way the nose points is the way the twin looks, whatever the axes of the import are.
        Vector3 forward = Vector3.ProjectOnPlane(Part("Nose").GetComponent<Renderer>().bounds.center - Part("Head").position, Vector3.up).normalized;
        float turn = Vector3.SignedAngle(forward, Vector3.back, Vector3.up);
        twin.transform.SetPositionAndRotation(new Vector3(side * 3.75f, -0.48f, 3.6f), Quaternion.Euler(0f, turn + side * 14f, 0f));

        Transform head = Part("Head");
        Vector3 ahead = Quaternion.Euler(0f, side * 14f, 0f) * Vector3.back;
        head.rotation = Quaternion.AngleAxis(headTilt, ahead) * Quaternion.AngleAxis(side * 10f, Vector3.up) * head.rotation;
        ahead = Quaternion.Euler(0f, side * 10f, 0f) * ahead;
        Part("Mouth Happy").gameObject.SetActive(!frown);
        Part("Mouth Sad").gameObject.SetActive(frown);
        foreach (string eye in new[] { "L", "R" })
        {
            Transform pupil = Part("Pupil " + eye), brow = Part("Brow " + eye);
            Vector3 now = pupil.GetComponent<Renderer>().bounds.center - pupil.position, wanted = target - pupil.position;
            pupil.rotation = Quaternion.FromToRotation(now, Vector3.RotateTowards(now, wanted, 34f * Mathf.Deg2Rad, 0f)) * pupil.rotation;
            float inner = Mathf.Sign(Vector3.Dot(brow.position - head.position, Vector3.Cross(Vector3.up, ahead)));
            brow.rotation = Quaternion.AngleAxis(inner * browTilt, ahead) * brow.rotation;
        }
    }

    /// <summary>Takes pictures of the saved scene without opening it. Arguments: folder, number of the cheese.</summary>
    public static string Shoot(string folder, int seed)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "The editor is busy, try later";
        bool wasAsync = ShaderUtil.allowAsyncCompilation;
        ShaderUtil.allowAsyncCompilation = false;
        Scene scene = EditorSceneManager.OpenPreviewScene(ScenePath);
        var log = new StringBuilder();
        try
        {
            GameObject[] all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).ToArray();
            GameObject Find(string name) => all.First(g => g.name == name);
            GameObject cheese = Cheese(scene, seed, Find("Cheese Anchor").transform.position);
            Camera camera = Find("Camera").GetComponent<Camera>();
            camera.scene = scene;
            camera.fieldOfView = 35f;

            void Take(string name, Vector3 position, Quaternion rotation, float fov)
            {
                camera.transform.SetPositionAndRotation(position, rotation);
                camera.fieldOfView = fov;
                var target = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                var picture = new Texture2D(1600, 900, TextureFormat.RGB24, false);
                picture.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0);
                RenderTexture.active = null;
                camera.targetTexture = null;
                File.WriteAllBytes(Path.Combine(folder, name + ".png"), picture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(picture);
                UnityEngine.Object.DestroyImmediate(target);
                log.AppendLine(name);
            }

            Transform inspect = Find("Camera: Inspect").transform, weigh = Find("Camera: Weigh").transform;
            Take("1-inspect", inspect.position, inspect.rotation, 35f); // the first picture of a preview scene comes out empty
            Take("1-inspect", inspect.position, inspect.rotation, 35f);
            Vector3 face = all.First(g => g.name == "Twin A").GetComponentsInChildren<Transform>().First(t => t.name == "Nose").position;
            Take("3-face", face + new Vector3(0.9f, 0.1f, -7f), Quaternion.Euler(0f, -7f, 0f), 35f);
            Take("4-side", face + new Vector3(7f, 0f, -1.5f), Quaternion.LookRotation(new Vector3(-7f, -0.6f, 1.5f)), 35f);
            cheese.SetActive(false);
            // In the game PanScale hangs the pans when the round starts.
            Vector3 beam = Find("Beam").transform.position;
            Find("Left Pan").transform.position = beam + new Vector3(-1.9f, -1.2f, 0f);
            Find("Right Pan").transform.position = beam + new Vector3(1.9f, -1.2f, 0f);
            Take("2-weigh", weigh.position, weigh.rotation, 35f);
            foreach (MeshFilter f in all.First(g => g.name == "Twin A").GetComponentsInChildren<MeshFilter>())
                log.AppendLine($"{f.name}: {f.sharedMesh.vertexCount} vertices, bounds {f.GetComponent<Renderer>().bounds}");
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
            ShaderUtil.allowAsyncCompilation = wasAsync;
        }
        return log.ToString();
    }

    static GameObject Cheese(Scene scene, int seed, Vector3 position)
    {
        Solid solid = CheeseGenerator.Create(seed, CheeseShape.Default);
        var mesh = new Mesh { indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.HideAndDontSave };
        mesh.SetVertices(solid.Positions.ToArray());
        mesh.SetNormals(solid.RindNormals.ToArray());
        mesh.SetTriangles(solid.Triangles.ToArray(), 0);
        GameObject cheese = EditorUtility.CreateGameObjectWithHideFlags("Cheese", HideFlags.HideAndDontSave, typeof(MeshFilter), typeof(MeshRenderer));
        SceneManager.MoveGameObjectToScene(cheese, scene);
        cheese.GetComponent<MeshFilter>().sharedMesh = mesh;
        cheese.GetComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Folder + "ClayRind.mat");
        cheese.transform.position = position;
        return cheese;
    }
}
