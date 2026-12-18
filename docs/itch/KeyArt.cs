using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using SliceALot.Core;
using SliceALot.Game;
using SliceALot.Stage;
using SliceALot.TwinsMotion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Key art drafts. Works only in a preview copy of Game.unity and never saves anything.
public static class Art
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    static Scene _s; static Transform _stage; static TimeOfDay _time; static Camera _cam; static readonly List<Object> _made = new(); static float _cheese;
    static object Get(object o, string f) => o.GetType().GetField(f, Any).GetValue(o);
    static void Put(object o, string f, object v) => o.GetType().GetField(f, Any).SetValue(o, v);
    static object Call(object o, string m, params object[] a) => o.GetType().GetMethods(Any).First(x => x.Name == m && x.GetParameters().Length == a.Length).Invoke(o, a);
    static T[] All<T>() where T : Component => _s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();

    static void With(Action work)
    {
        bool was = ShaderUtil.allowAsyncCompilation; ShaderUtil.allowAsyncCompilation = false;
        _s = EditorSceneManager.OpenPreviewScene("Assets/_Project/Stage/Game.unity");
        try
        {
            _stage = _s.GetRootGameObjects().First(g => g.name == "Stage").transform;
            _cam = All<Camera>().First(); _cam.scene = _s;
            _time = All<TimeOfDay>().First(); Call(_time, "Awake");
            foreach (var p in All<TwinPuppet>()) Call(p, "Awake");
            _cheese = (float)Get(All<SwipeBoard>().First(), "size");
            foreach (var g in All<CustomerGroup>()) { g.gameObject.SetActive(true); g.ShowBody(1f); foreach (var c in g.Customers) c.Show(default, 0f, 1f); }
            foreach (var d in All<ClayDial>()) d.Hide();
            foreach (var d in All<ClayScale>()) d.Hide();
            foreach (var h in All<SirHand>()) h.Hide();
            foreach (var h in All<KnifeHand>()) h.Hide();
            foreach (string n in new[] { "Cheese Squash", "Cheese Anchor" }) foreach (var t in All<Transform>().Where(t => t.name == n)) t.gameObject.SetActive(false);
            work();
        }
        finally
        {
            foreach (var m in All<ClaySausage>()) if (Get(m, "_mesh") is Mesh mesh && mesh != null) Object.DestroyImmediate(mesh);
            foreach (Material m in ((Dictionary<Material, Material>)Get(_time, "_clay")).Values) Object.DestroyImmediate(m);
            EditorSceneManager.ClosePreviewScene(_s);
            foreach (var o in _made) if (o != null) Object.DestroyImmediate(o);
            _made.Clear(); ShaderUtil.allowAsyncCompilation = was;
        }
    }

    static void Off(params string[] names) { foreach (var t in All<Transform>().Where(t => names.Contains(t.name))) t.gameObject.SetActive(false); }

    static Customer Who(string order, int i) => All<CustomerGroup>().First(g => g.Order == order).Customers[i];

    static TwinPose Pose(int side, Vector2 look, int mood, float brows = -0.2f, float eyes = 1f)
    {
        TwinPose p = TwinPose.Standing(side, 0f);
        p.Look = look; p.Mood = mood; p.BrowTilt = brows; p.Eyes = eyes;
        return p;
    }

    static void Stand(Customer c, Vector3 at, float size, TwinPose pose, Vector3? neck = null, Stance? stance = null)
    {
        Put(c, "waiting", at); Put(c, "size", size);
        if (stance.HasValue) Put(c, "stance", stance.Value);
        if (neck.HasValue) Put(c, "neckRoot", neck.Value);
        c.Show(pose, 0f);
    }

    static Vector2 Gaze(Vector3 from, Vector3 to) => new(Mathf.Clamp((to.x - from.x) * 0.36f, -0.95f, 0.95f), Mathf.Clamp((to.y - from.y) * 0.6f, -0.9f, 0.85f));

    static Transform Item(ItemKind kind, int seed, Vector3 at, float size, Quaternion turn)
    {
        var day = All<Day>().First();
        Solid solid = ItemGenerator.Create(kind, seed);
        bool cheese = kind is ItemKind.EvenCheese or ItemKind.CrookedCheese;
        var clay = _time.Copy((Material)Get(day, "clay"));
        var piece = CheesePiece.Create("Art Item", solid, cheese ? (Material)Get(day, "cheeseRind") : clay, cheese ? (Material)Get(day, "cheeseFlesh") : clay);
        if (!cheese) ItemPaint.Paint(piece, kind, seed, 0.8f);
        _made.Add(piece.GetComponent<MeshFilter>().sharedMesh);
        SceneManager.MoveGameObjectToScene(piece.gameObject, _s);
        piece.transform.SetParent(_stage, false);
        piece.transform.localPosition = Film.Place(at); piece.transform.localRotation = turn; piece.transform.localScale = Vector3.one * size;
        return piece.transform;
    }

    static void Knife(Vector3 at, Vector3 x, Vector3 y, Vector3? elbowShift = null)
    {
        var h = All<KnifeHand>().First(); Quaternion r = Film.Basis(x.normalized, y.normalized);
        Call(h, "Pull", at, r, 0f, 0.0001f);
        var knife = (Transform)Get(h, "knife"); var glove = (Transform)Get(h, "glove"); var sleeve = (ClaySausage)Get(h, "sleeve");
        for (Transform t = knife; t != null; t = t.parent) t.gameObject.SetActive(true);
        Film.Put(knife, at, r); knife.localScale = Vector3.one * KnifeHand.Size; glove.localRotation = Film.Turn((Quaternion)Get(h, "_turn"));
        Vector3 wrist = (Vector3)Get(h, "_wrist"), cuff = (Vector3)Get(h, "_cuff");
        sleeve.Show(wrist + cuff * 0.14f, (Vector3)Get(h, "_elbow") + (elbowShift ?? Vector3.zero), (Vector3)Get(h, "_shoulder") + (elbowShift ?? Vector3.zero), 0.25f, 0.33f, 0.46f, cuff);
    }

    static void Shoot(string file, int w, int h, Vector3 from, Vector3 to, float fov)
    {
        _cam.transform.SetParent(null); _cam.transform.position = _stage.TransformPoint(Film.Place(from));
        _cam.transform.LookAt(_stage.TransformPoint(Film.Place(to))); _cam.fieldOfView = fov;
        var big = new RenderTexture(w * 2, h * 2, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 2 };
        var small = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        _cam.targetTexture = big; _cam.aspect = (float)w / h; _cam.Render(); _cam.Render(); _cam.targetTexture = null;
        Graphics.Blit(big, small); RenderTexture.active = small;
        var pic = new Texture2D(w, h, TextureFormat.RGB24, false); pic.ReadPixels(new Rect(0, 0, w, h), 0, 0); RenderTexture.active = null;
        File.WriteAllBytes(file, pic.EncodeToPNG());
        foreach (Object o in new Object[] { big, small, pic }) Object.DestroyImmediate(o);
    }

    public static void Run()
    {
        string f = Environment.GetEnvironmentVariable("ART_OUT");
        File.WriteAllText(f + "/log.txt", Draft(f) + Backs(f));
    }

    static void OnlyCounter() { foreach (Transform t in All<Transform>().First(t => t.name == "Shop")) if (t.name != "Counter") t.gameObject.SetActive(false); Off("Goods"); }

    public static string Draft(string folder)
    {
        // C. The dragon quarrels with itself.
        With(() =>
        {
            _time.Show(0.6f); Off("Cutting Board"); All<Shelves>().First().Hang(false);
            var group = All<CustomerGroup>().First(g => g.Order == "dragon2"); group.ShowBody(0f);
            Item(ItemKind.CrookedCheese, 7, new(0f, 1.5f, 0.5f), _cheese * 1.05f, Order.Cheese);
            TwinPose l = Pose(-1, new(0.95f, 0f), -1, 0.5f, 1.15f), r = Pose(1, new(-0.95f, 0f), 0, 0.5f, 1.15f);
            l.HeadYaw = 0.45f; r.HeadYaw = -0.45f; l.HeadRoll = -0.1f; r.HeadRoll = 0.1f; r.Gape = 1.5f;
            Stand(Who("dragon2", 0), new(-1.6f, 3.2f, -0.9f), 1.15f, l); Stand(Who("dragon2", 1), new(1.6f, 3.2f, -0.9f), 1.15f, r);
            Shoot(folder + "/c_wide.png", 1920, 1080, new(0f, 2.9f, 14f), new(0f, 1.85f, 0f), 24.5f);
            Shoot(folder + "/c_cover.png", 1260, 1000, new(0f, 2.9f, 14f), new(0f, 1.85f, 0f), 24.5f);
        });
        // B. The lion got a crumb, the mouse the rest.
        With(() =>
        {
            _time.Show(1f); Off("Cutting Board"); All<Shelves>().First().Hang(false);
            var pans = All<ClayScale>().First(); pans.Show(0.3f, 0f, 0f);
            TwinPose l = Pose(-1, new(0.05f, -0.95f), -1, -0.45f, 1.1f), m = Pose(1, new(-0.2f, -0.6f), 1, -0.3f, 1.25f);
            l.HeadPitch = 0.2f; m.Grin = 1.5f; m.HeadPitch = 0.1f;
            Stand(Who("lion", 0), new(-2.0f, 3.72f, -1.2f), 1.15f, l);
            Stand(Who("lion", 1), new(2.0f, 2.85f, -0.5f), 0.85f, m);
            Vector3 left = Film.Place(_stage.InverseTransformPoint(pans.LeftPan.position)), right = Film.Place(_stage.InverseTransformPoint(pans.RightPan.position));
            Item(ItemKind.CrookedCheese, 12, left + new Vector3(0f, 0.24f, 0f), _cheese * 0.3f, Order.Cheese);
            Item(ItemKind.CrookedCheese, 7, right + new Vector3(0f, 0.75f, 0.1f), _cheese * 0.85f, Quaternion.Euler(-20f, 0f, 0f));
            Shoot(folder + "/b_wide.png", 1920, 1080, new(0f, 2.8f, 14f), new(0f, 2.0f, 0f), 24.5f);
            Shoot(folder + "/b_cover.png", 1260, 1000, new(0f, 2.8f, 14f), new(0f, 2.0f, 0f), 24.5f);
        });
        // A. Everybody wants it.
        With(() =>
        {
            _time.Show(1f); Off("Cutting Board"); OnlyCounter(); foreach (var t in All<Transform>().Where(t => t.name == "Counter")) t.localScale = Vector3.Scale(t.localScale, new Vector3(1.5f, 1f, 1f));
            Item(ItemKind.EvenCheese, 3, new(0f, 1.22f, 0.5f), _cheese * 1.12f, Order.Cheese);
            var look = new Vector3(0f, 1.5f, 0f);
            void P(string order, int i, float x, float y, float z, float size, int mood, float brows = -0.25f, float gape = 0f, bool tongue = false, float grin = 0f, Vector2? gaze = null)
            {
                var at = new Vector3(x, y, z); TwinPose p = Pose(x < 0 ? -1 : 1, gaze ?? Gaze(at, look), mood, brows, 1.1f);
                p.HeadYaw = -x * 0.06f; p.HeadPitch = 0.08f; p.Gape = gape; p.Tongue = tongue; p.Grin = grin;
                Stand(Who(order, i), at, size, p, new Vector3(x * 1.2f, y - 3f, z - 0.7f), Stance.OnTheBelly);
            }
            P("twins", 0, -2.25f, 1.95f, -1.15f, 0.8f, 1, tongue: true); P("twins", 1, 2.25f, 1.95f, -1.15f, 0.8f, 0, 0.35f);
            P("couple", 1, -3.65f, 1.9f, -1.2f, 0.78f, 1); P("couple", 0, 3.65f, 1.9f, -1.2f, 0.78f, -1);
            P("kings", 3, -4.95f, 1.75f, -1.2f, 0.7f, 1); P("kings", 5, 4.95f, 1.75f, -1.2f, 0.7f, 0, 0.3f);
            P("lion", 1, -0.55f, 2.72f, -0.75f, 0.62f, 1, grin: 1.4f);
            P("musketeers", 0, -3.0f, 3.25f, -2.3f, 0.8f, 0, 0.3f); P("robbers", 0, 2.95f, 3.3f, -2.3f, 0.8f, 0, 0.35f);
            P("kings", 2, -1.65f, 3.3f, -2.2f, 0.72f, 1); P("kings", 4, 1.45f, 3.3f, -2.2f, 0.72f, -1);
            P("musketeers", 3, 4.4f, 3.15f, -2.4f, 0.75f, 1); P("kings", 0, -4.4f, 3.15f, -2.4f, 0.75f, 1);
            P("lion", 0, 0f, 4.4f, -3.0f, 1.15f, 0, -0.3f, 1.2f);
            P("dragon2", 0, -2.95f, 4.95f, -3.2f, 1.0f, 1, 0.2f, gaze: new(0.8f, -0.5f)); P("dragon2", 1, 2.95f, 4.95f, -3.2f, 1.0f, 0, 0.4f, gaze: new(-0.8f, -0.5f));
            Knife(new(1.3f, 1.5f, 1.75f), new(0.9f, -0.2f, 0.42f), new(0.2f, 0.95f, 0.05f));
            Shoot(folder + "/a_wide.png", 1920, 1080, new(0f, 3.6f, 15f), new(0f, 2.35f, 0f), 25f);
            Shoot(folder + "/a_cover.png", 1260, 1000, new(0f, 3.6f, 15f), new(0f, 2.35f, 0f), 25f);
        });
        return "ok ";
    }

    static void Flat(string file, int w, int h, float height, Vector3 at)
    {
        _cam.orthographic = true; _cam.orthographicSize = height / 2f; _cam.transform.SetParent(null);
        Vector3 from = _stage.TransformPoint(Film.Place(at + new Vector3(0f, 0f, 12f)));
        Shoot(file, w, h, at + new Vector3(0f, 0f, 12f), at, 20f);
        _cam.orthographic = false;
    }

    public static string Backs(string folder)
    {
        // 1. The shop itself: the page stands where the counter is.
        With(() =>
        {
            _time.Show(0f); Off("Cutting Board"); All<Shelves>().First().Show(4);
            Vector3 p = _cam.transform.position; Vector3 f = _cam.transform.forward;
            Vector3 from = Film.Place(_stage.InverseTransformPoint(p)), to = Film.Place(_stage.InverseTransformPoint(p + f * 10f));
            Shoot(folder + "/bg1.png", 1920, 1080, from, to, _cam.fieldOfView);
        });
        // 2. The clay sky over the town, nothing else.
        With(() =>
        {
            _time.Show(0f); Off("Cutting Board", "Shop", "Goods");
            Shoot(folder + "/bg2.png", 1920, 1080, new(0f, 3.2f, 13f), new(0f, 3.0f, -4f), 24f);
        });
        // 3. Wrapping paper: the gifts of the customers and bits of cheese on the clay.
        With(() =>
        {
            _time.Show(0f); Off("Cutting Board", "Shop", "Hill", "Road", "Tower", "Cloud Left", "Cloud Right", "House 1", "House 2", "House 3", "House 4", "House 5", "House 6");
            Transform sky = All<Transform>().First(t => t.name == "Sky"); sky.localScale *= 1.6f; Bounds sb = sky.GetComponent<Renderer>().bounds;
            Vector3 wall = _stage.TransformPoint(Film.Place(new(0f, 0f, -1.1f))); sky.position += new Vector3(wall.x - sb.center.x, wall.y - sb.center.y, wall.z - sb.min.z);
            var shelves = All<Shelves>().First(); var gifts = (GameObject[])Get(shelves, "gifts");
            foreach (Transform t in shelves.transform) t.gameObject.SetActive(false);
            int n = 0; var random = new System.Random(5);
            for (int row = -4; row <= 4; row++)
                for (int col = -6; col <= 6; col++)
                {
                    float x = (col + (row % 2 == 0 ? 0f : 0.5f)) * 1.75f, y = row * 1.5f, turn = (float)random.NextDouble() * 50f - 25f;
                    if (n++ % 3 == 1) { Item(ItemKind.CrookedCheese, 20 + n % 7, new(x, y, 0f), _cheese * 0.36f, Quaternion.Euler(0f, 0f, turn) * Order.Cheese); continue; }
                    GameObject gift = Object.Instantiate(gifts[n % gifts.Length], _stage); gift.SetActive(true);
                    foreach (Transform c in gift.GetComponentsInChildren<Transform>(true)) c.gameObject.SetActive(true);
                    Bounds b = gift.GetComponentInChildren<Renderer>().bounds; foreach (var r in gift.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);
                    float k = 1.2f / Mathf.Max(b.size.x, b.size.y, 0.01f);
                    gift.transform.localScale *= k; gift.transform.localRotation = Quaternion.Euler(0f, 0f, turn) * gift.transform.localRotation;
                    b = gift.GetComponentInChildren<Renderer>().bounds; foreach (var r in gift.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);
                    gift.transform.position += _stage.TransformPoint(Film.Place(new(x, y, 0f))) - b.center;
                }
            Flat(folder + "/bg3.png", 1920, 1080, 9f, new(0f, 0f, 0f));
        });
        return "backs done";
    }
}
