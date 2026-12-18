using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using SliceALot.Core;
using SliceALot.Game;
using SliceALot.Stage;
using SliceALot.Stage.Editor;
using SliceALot.TwinsMotion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// The pictures of the itch.io page: key art A, cover C, background 3. Works only in a preview copy of Game.unity and never saves anything.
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
        // The cheese shader casts no shadow of its own here, so it gets the same helper as in Day.Dress.
        var shadow = new GameObject("Shadow on the Counter", typeof(MeshFilter), typeof(MeshRenderer)); shadow.transform.SetParent(piece.transform, false);
        shadow.GetComponent<MeshFilter>().sharedMesh = piece.GetComponent<MeshFilter>().sharedMesh; var dark = (Material)Get(day, "counterShadow");
        shadow.GetComponent<MeshRenderer>().sharedMaterials = new[] { dark, dark }; shadow.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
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
        string f = Environment.GetEnvironmentVariable("ART_OUT"), what = Environment.GetEnvironmentVariable("ART_WHAT") ?? "kcb";
        _log = "";
        if (what.Contains("k")) KeyArt(f);
        if (what.Contains("c")) Cover(f);
        if (what.Contains("b")) Background(f);
        File.WriteAllText(f + "/log.txt", _log + "done");
    }

    static string _log;

    // ---------- The title: letters of cheese ----------

    static float Bar(Vector2 p, float ax, float ay, float bx, float by, float half)
    {
        Vector2 a = new(ax, ay), d = new Vector2(bx, by) - a; float len = d.magnitude; d /= len;
        Vector2 q = p - a; var l = new Vector2(Mathf.Abs(Vector2.Dot(q, d) - len / 2f) - len / 2f, Mathf.Abs(q.x * d.y - q.y * d.x) - half);
        return Vector2.Max(l, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(l.x, l.y), 0f);
    }

    static float Round(Vector2 p, float cx, float cy, float hx, float hy, float r)
    {
        var q = new Vector2(Mathf.Abs(p.x - cx) - hx + r, Mathf.Abs(p.y - cy) - hy + r);
        return Vector2.Max(q, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - r;
    }

    static float Min(params float[] d) => Mathf.Min(d);

    static readonly Dictionary<char, float> Width = new() { ['F'] = 0.66f, ['A'] = 0.92f, ['I'] = 0.32f, ['R'] = 0.78f, ['S'] = 0.74f, ['H'] = 0.8f, ['E'] = 0.68f };

    // Heavy letters one unit high, x from 0 to their width.
    static float Letter(char c, Vector2 p)
    {
        float w = Width[c];
        switch (c)
        {
            case 'I': return Bar(p, 0.16f, 0f, 0.16f, 1f, 0.16f);
            case 'F': return Min(Bar(p, 0.16f, 0f, 0.16f, 1f, 0.16f), Bar(p, 0f, 0.86f, w, 0.86f, 0.14f), Bar(p, 0f, 0.46f, w - 0.07f, 0.46f, 0.13f));
            case 'E': return Min(Bar(p, 0.16f, 0f, 0.16f, 1f, 0.16f), Bar(p, 0f, 0.87f, w, 0.87f, 0.13f), Bar(p, 0f, 0.5f, w - 0.06f, 0.5f, 0.115f), Bar(p, 0f, 0.13f, w, 0.13f, 0.13f));
            case 'H': return Min(Bar(p, 0.16f, 0f, 0.16f, 1f, 0.16f), Bar(p, w - 0.16f, 0f, w - 0.16f, 1f, 0.16f), Bar(p, 0.1f, 0.5f, w - 0.1f, 0.5f, 0.135f));
            case 'A': return Mathf.Max(Min(Bar(p, 0.13f, -0.1f, 0.4f, 1.05f, 0.15f), Bar(p, w - 0.13f, -0.1f, w - 0.4f, 1.05f, 0.15f), Bar(p, 0.2f, 0.27f, w - 0.2f, 0.27f, 0.1f)), Mathf.Max(-p.y, p.y - 1f));
            case 'R':
            {
                float bowl = Mathf.Max(Round(p, 0.36f, 0.67f, 0.4f, 0.33f, 0.28f), -Round(p, 0.4f, 0.67f, 0.12f, 0.085f, 0.08f));
                return Min(Mathf.Max(bowl, -p.x), Bar(p, 0.16f, 0f, 0.16f, 1f, 0.16f), Mathf.Max(Bar(p, 0.4f, 0.42f, w - 0.14f, -0.1f, 0.16f), -p.y));
            }
            default: // S
            {
                float d = 10f; var path = new[] { new Vector2(0.68f, 0.79f), new(0.5f, 0.87f), new(0.33f, 0.865f), new(0.2f, 0.8f), new(0.17f, 0.7f), new(0.24f, 0.6f), new(0.38f, 0.535f), new(0.5f, 0.475f), new(0.57f, 0.38f), new(0.56f, 0.25f), new(0.46f, 0.15f), new(0.32f, 0.13f), new(0.17f, 0.15f), new(0.05f, 0.22f) };
                for (int i = 0; i + 1 < path.Length; i++)
                {
                    Vector2 a = path[i], b = path[i + 1] - a; d = Mathf.Min(d, (p - a - b * Mathf.Clamp01(Vector2.Dot(p - a, b) / b.sqrMagnitude)).magnitude);
                }
                return Mathf.Max(d - 0.145f, Mathf.Max(p.x - 0.72f, -p.x));
            }
        }
    }

    // Letter c as a mesh in the axes of the film, one unit high, the back at z = 0.
    static Mesh Cheesy(char c, int seed, float thick)
    {
        float w = Width[c]; const float cell = 0.0155f, soft = 0.035f;
        var random = new System.Random(seed); float R(float a, float b) => Mathf.Lerp(a, b, (float)random.NextDouble());
        var eyes = new List<Vector4>();
        for (int i = 0; i < 400 && eyes.Count < 2 + w * 4.2f; i++)
        {
            // Never through a thin place: the word must stay easy to read.
            var at = new Vector2(R(0f, w), R(0f, 1f)); float r = R(0.045f, 0.1f), edge = Letter(c, at);
            if (edge > 0.01f || edge < -0.02f && edge > -r * 0.72f) continue;
            var eye = new Vector4(at.x, at.y, thick + r * 0.25f, edge > -0.02f ? r * 0.8f : r);
            if (edge > -0.02f) eye.z = R(0.3f, 0.8f) * thick;
            if (eyes.Any(e => Vector2.Distance(e, eye) < e.w + eye.w + 0.02f)) continue;
            eyes.Add(eye);
        }
        Vector3 Bent(Vector3 p) => p + 0.009f * new Vector3(Mathf.Sin(p.y * 6f + seed), Mathf.Sin(p.x * 7f + seed * 2f), 0f) + 0.0035f * new Vector3(Mathf.Sin(p.y * 23f + p.z * 11f), Mathf.Sin(p.x * 21f + seed), Mathf.Sin(p.x * 17f + p.y * 19f));
        float Whole(Vector3 p)
        {
            p = Bent(p); var q = new Vector2(Letter(c, p) + soft, Mathf.Abs(p.z - thick / 2f) - thick / 2f + soft);
            return Vector2.Max(q, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - soft;
        }
        float At(Vector3 p)
        {
            float d = Whole(p);
            foreach (Vector4 e in eyes)
            {
                float hole = e.w - ((Vector3)e - p).magnitude, k = 0.018f, h = Mathf.Max(k - Mathf.Abs(d - hole), 0f) / k;
                d = Mathf.Max(d, hole) + h * h * k * 0.25f;
            }
            return d;
        }
        Vector3 Slope(Vector3 p) { const float e = 0.004f; return new Vector3(At(p + Vector3.right * e) - At(p - Vector3.right * e), At(p + Vector3.up * e) - At(p - Vector3.up * e), At(p + Vector3.forward * e) - At(p - Vector3.forward * e)).normalized; }

        Vector3 low = new(-0.05f, -0.05f, -0.05f); int nx = Mathf.CeilToInt((w + 0.1f) / cell) + 1, ny = Mathf.CeilToInt(1.1f / cell) + 1, nz = Mathf.CeilToInt((thick + 0.1f) / cell) + 1;
        int N(int x, int y, int z) => x + nx * (y + ny * z);
        var v = new float[nx * ny * nz];
        System.Threading.Tasks.Parallel.For(0, nz, z => { for (int y = 0; y < ny; y++) for (int x = 0; x < nx; x++) v[N(x, y, z)] = At(low + new Vector3(x, y, z) * cell); });
        var index = new int[v.Length]; var points = new List<Vector3>(); var normals = new List<Vector3>(); var inside = new List<Vector4>(); var open = new List<Vector2>(); var tris = new List<int>();
        for (int z = 0; z + 1 < nz; z++) for (int y = 0; y + 1 < ny; y++) for (int x = 0; x + 1 < nx; x++)
        {
            int below = 0; for (int m = 0; m < 8; m++) if (v[N(x + (m & 1), y + (m >> 1 & 1), z + (m >> 2))] < 0f) below++;
            if (below is 0 or 8) continue;
            Vector3 p = low + (new Vector3(x, y, z) + Vector3.one * 0.5f) * cell;
            for (int i = 0; i < 5; i++) p -= Slope(p) * Mathf.Clamp(At(p), -cell * 0.6f, cell * 0.6f);
            Vector3 n = Slope(p); float free = 1f, weight = 1f;
            for (int i = 1; i <= 5; i++) { float h = 0.014f * i * i * 0.55f + 0.008f; free -= weight * Mathf.Max(h - At(p + n * h), 0f) * 5f; weight *= 0.72f; }
            index[N(x, y, z)] = points.Count; points.Add(Film.Place(p)); normals.Add(Film.Place(n));
            inside.Add(new Vector4(p.x + seed, p.y, p.z, Mathf.Max(0f, -Whole(p)) * 1.4f)); open.Add(new Vector2(Mathf.Clamp(free, 0.15f, 1f), 0f));
        }
        void Quad(bool turn, int a, int b, int d, int e) { if (turn) (b, e) = (e, b); tris.AddRange(new[] { a, b, d, a, d, e }); }
        for (int z = 1; z + 1 < nz; z++) for (int y = 1; y + 1 < ny; y++) for (int x = 1; x + 1 < nx; x++)
        {
            bool s = v[N(x, y, z)] < 0f;
            if (s != v[N(x + 1, y, z)] < 0f) Quad(s, index[N(x, y - 1, z - 1)], index[N(x, y, z - 1)], index[N(x, y, z)], index[N(x, y - 1, z)]);
            if (s != v[N(x, y + 1, z)] < 0f) Quad(s, index[N(x - 1, y, z - 1)], index[N(x - 1, y, z)], index[N(x, y, z)], index[N(x, y, z - 1)]);
            if (s != v[N(x, y, z + 1)] < 0f) Quad(s, index[N(x - 1, y - 1, z)], index[N(x, y - 1, z)], index[N(x, y, z)], index[N(x - 1, y, z)]);
        }
        var mesh = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        mesh.SetVertices(points); mesh.SetNormals(normals); mesh.SetUVs(0, inside); mesh.SetUVs(1, open); mesh.SetTriangles(tris, 0); mesh.RecalculateBounds();
        return mesh;
    }

    // A dark board behind the letters: yellow on the brown counter is hard to read in a small picture.
    static void Sign(Vector3 at, float halfWidth, float halfHeight)
    {
        ClaySculptor.Things.Clear(); ClaySculptor.World(); ClaySculptor.Begin("Art", "Sign", at, 0.05f);
        ClaySculptor.Add(ClaySculptor.Kind.Box, at, new(halfWidth - 0.1f, halfHeight - 0.1f, 0.03f), "#4A1F2B", 0.1f);
        var thing = ClaySculptor.Things[0]; var mesh = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; ClaySculptor.Fill(mesh, ClaySculptor.Sculpt(thing, thing.Lumps), at); _made.Add(mesh);
        var go = new GameObject("Sign", typeof(MeshFilter), typeof(MeshRenderer)); SceneManager.MoveGameObjectToScene(go, _s); go.transform.SetParent(_stage, false);
        go.transform.localPosition = Film.Place(at); go.GetComponent<MeshFilter>().sharedMesh = mesh; go.GetComponent<MeshRenderer>().sharedMaterial = All<Transform>().First(t => t.name == "Counter").GetComponent<Renderer>().sharedMaterial;
        ClaySculptor.Things.Clear();
    }

    // at is the middle of the bottom edge, on the back of the letters.
    static void Title(Vector3 at, float height, float thick = 0.3f)
    {
        const string word = "FAIR SHARE"; const float gap = 0.055f, space = 0.34f;
        float total = -gap; foreach (char c in word) total += c == ' ' ? space : Width[c] + gap;
        float x = -total / 2f; int n = 0;
        var cheese = new Material((Material)Get(All<Day>().First(), "cheeseRind")); _made.Add(cheese);
        cheese.SetColor("_Rind", new Color(1f, 0.83f, 0.27f)); cheese.SetColor("_RindDark", new Color(0.99f, 0.74f, 0.18f)); cheese.SetFloat("_LightStrength", 1.15f);
        Sign(at + new Vector3(0f, height * 0.5f, -0.04f), total * height / 2f + 0.2f, height * 0.5f + 0.1f);
        foreach (char c in word)
        {
            n++; if (c == ' ') { x += space; continue; }
            var go = new GameObject("Letter " + c, typeof(MeshFilter), typeof(MeshRenderer)); SceneManager.MoveGameObjectToScene(go, _s); go.transform.SetParent(_stage, false);
            Mesh mesh = Cheesy(c, n * 7 + 3, thick); _made.Add(mesh); go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterial = cheese;
            float tilt = (n % 3 - 1) * 1.6f, hop = (n * 5 % 4 - 1.5f) * 0.012f;
            go.transform.localPosition = Film.Place(at + new Vector3(x * height, hop * height, 0f)); go.transform.localRotation = Quaternion.Euler(0f, 0f, tilt); go.transform.localScale = Vector3.one * height;
            x += Width[c] + gap;
        }
    }

    // ---------- Helpers ----------

    static void OnlyCounter() { foreach (Transform t in All<Transform>().First(t => t.name == "Shop")) if (t.name != "Counter") t.gameObject.SetActive(false); Off("Goods"); }

    static Bounds Box(GameObject g) { Bounds b = default; bool any = false; foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (!any) b = r.bounds; else b.Encapsulate(r.bounds); any = true; } return b; }

    static void Wider(string name, float k) { foreach (var t in All<Transform>().Where(t => t.name == name)) t.localScale = Vector3.Scale(t.localScale, new Vector3(k, 1f, 1f)); }

    // Puts the thing down on the counter.
    static Transform Land(Transform t, float y) { float low = float.PositiveInfinity; foreach (Vector3 v in t.GetComponent<MeshFilter>().sharedMesh.vertices) low = Mathf.Min(low, t.TransformPoint(v).y); t.position += Vector3.up * (_stage.position.y + y - low); return t; }

    // The round one with his pupils, as Day puts them in.
    static void Round1(Vector3 at, float size, Vector2 look)
    {
        Transform body = Item(ItemKind.RoundOne, 1, at, size, Quaternion.identity);
        var piece = body.GetComponent<CheesePiece>();
        foreach ((Vector3 centre, Vector3 radii) in RoundOne.Eyes(1))
        {
            GameObject made = Object.Instantiate((GameObject)Get(All<Day>().First(), "pupil"), body); made.SetActive(true);
            made.transform.localPosition = centre - piece.Center + new Vector3(look.x, look.y, 0f); made.transform.localScale = radii / 0.18f;
        }
        _log += $"round {Box(body.gameObject)}\n";
    }

    // ---------- The pictures ----------

    // A. Everybody wants this cheese.
    static void KeyArt(string folder) => With(() =>
    {
        _time.Show(1f); OnlyCounter(); All<Transform>().First(t => t.name == "Cutting Board").gameObject.SetActive(true); Wider("Sky", 1.3f);
        foreach (var t in All<Transform>().Where(t => t.name == "Counter")) { t.localScale = Vector3.Scale(t.localScale, new Vector3(1.6f, 1f, 1f)); _log += $"counter {t.GetComponent<Renderer>().bounds}\n"; }
        Land(Item(ItemKind.EvenCheese, 3, new(0f, 1.22f, 0.55f), _cheese * 1.05f, Order.Cheese), 0.43f);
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
        P("lion", 1, -0.55f, 2.8f, -0.75f, 0.62f, 1, grin: 1.4f);
        P("musketeers", 0, -3.0f, 3.25f, -2.3f, 0.8f, 0, 0.3f); P("robbers", 0, 2.95f, 3.3f, -2.3f, 0.8f, 0, 0.35f);
        P("kings", 2, -1.65f, 3.3f, -2.2f, 0.72f, 1); P("kings", 4, 1.45f, 3.3f, -2.2f, 0.72f, -1);
        P("musketeers", 3, 4.4f, 3.15f, -2.4f, 0.75f, 1); P("kings", 0, -4.4f, 3.15f, -2.4f, 0.75f, 1);
        P("musketeers", 1, -4.75f, 4.75f, -3.3f, 0.78f, 0, 0.2f); P("musketeers", 2, 4.75f, 4.75f, -3.3f, 0.78f, 1);
        P("lion", 0, 0f, 4.4f, -3.0f, 1.15f, 0, -0.3f, 1.2f);
        P("dragon2", 0, -2.85f, 5.0f, -3.2f, 1.0f, 1, 0.2f, gaze: new(0.8f, -0.5f)); P("dragon2", 1, 2.85f, 5.0f, -3.2f, 1.0f, 0, 0.4f, gaze: new(-0.8f, -0.5f));
        P("robbers", 1, -5.7f, 2.9f, -2.5f, 0.75f, 0, 0.2f);
        Round1(new(5.8f, 1.5f, -2.0f), 1.0f, new(-0.05f, -0.03f));
        Knife(new(1.3f, 1.5f, 1.75f), new(0.9f, -0.2f, 0.42f), new(0.2f, 0.95f, 0.05f));
        Title(new(-0.6f, -0.68f, 1.95f), 0.8f);
        Shoot(folder + "/key.png", 1920, 1080, new(0f, 3.6f, 15f), new(0f, 2.1f, 0f), 26.6f);
    });

    // C. The dragon quarrels with itself.
    static void Cover(string folder) => With(() =>
    {
        _time.Show(0.8f); Off("Tower"); All<Shelves>().First().Hang(false);
        All<CustomerGroup>().First(g => g.Order == "dragon2").ShowBody(0f);
        Land(Item(ItemKind.CrookedCheese, 7, new(0f, 1.5f, 0.75f), _cheese * 0.95f, Order.Cheese), 0.4f);
        TwinPose l = Pose(-1, new(0.95f, 0f), -1, 0.5f, 1.2f), r = Pose(1, new(-0.95f, 0f), 0, 0.5f, 1.2f);
        l.HeadYaw = 0.4f; r.HeadYaw = -0.4f; l.HeadRoll = -0.12f; r.HeadRoll = 0.12f; r.Gape = 1.5f;
        Stand(Who("dragon2", 0), new(-1.5f, 3.3f, -0.8f), 1.3f, l); Stand(Who("dragon2", 1), new(1.5f, 3.3f, -0.8f), 1.3f, r);
        Title(new(0f, -0.62f, 1.95f), 0.74f);
        Shoot(folder + "/cover.png", 1260, 1000, new(0f, 2.9f, 14f), new(0f, 1.69f, 0f), 24.2f);
    });

    // 3. Wrapping paper. Everything repeats every Wide x High units, so the picture can be tiled; the seam of the wall itself is blended later.
    const float Wide = 12f, High = 9f; const int Columns = 8, Rows = 8, Margin = 120;

    static void Background(string folder) => With(() =>
    {
        _time.Show(0.5f); Off("Cutting Board", "Shop", "Hill", "Road", "Tower", "Cloud Left", "Cloud Right", "House 1", "House 2", "House 3", "House 4", "House 5", "House 6");
        Transform sky = All<Transform>().First(t => t.name == "Sky"); sky.localScale *= 1.6f; Bounds sb = sky.GetComponent<Renderer>().bounds;
        const float wall = -0.6f; Vector3 to = _stage.TransformPoint(Film.Place(new(0f, 0f, wall))); sky.position += new Vector3(to.x - sb.center.x, to.y - sb.center.y, to.z - sb.min.z);
        float s = _stage.lossyScale.x; // the stage is larger than the units of the film
        foreach (Light sun in All<Light>().Where(l => l.type == LightType.Directional)) sun.transform.rotation = Quaternion.LookRotation(new Vector3(0.35f, -0.5f, 1f));
        var shelves = All<Shelves>().First();
        var things = ((GameObject[])Get(shelves, "gifts")).Concat(((GameObject[])Get(shelves, "sold")).Where(g => g != null)).Concat((GameObject[])Get(shelves, "hanging")).Distinct().ToList();
        _log += "things: " + string.Join(", ", things.Select(t => t.name)) + "\n";
        foreach (var r in All<Renderer>().Where(r => r.transform != sky)) { r.enabled = false; }
        var random = new System.Random(11); float R(float a, float b) => Mathf.Lerp(a, b, (float)random.NextDouble());
        int next = 0;
        GameObject One(int n, bool cheesy, float turn)
        {
            if (cheesy)
            {
                Transform cheese = Item(n % 2 == 0 ? ItemKind.CrookedCheese : ItemKind.EvenCheese, 20 + n, Vector3.zero, _cheese * 0.36f, Quaternion.Euler(0f, 0f, turn) * Order.Cheese);
                return cheese.gameObject;
            }
            GameObject made = Object.Instantiate(things[next++ * 5 % things.Count], _stage);
            foreach (var r in made.GetComponentsInChildren<Renderer>(true)) r.enabled = true;
            foreach (Transform c in made.GetComponentsInChildren<Transform>(true)) c.gameObject.SetActive(true);
            made.transform.localRotation = Quaternion.Euler(0f, 0f, turn) * Quaternion.Euler(-14f, 0f, 0f) * made.transform.localRotation;
            return made;
        }
        for (int row = 0; row < Rows; row++)
            for (int col = 0; col < Columns; col++)
            {
                int n = row * Columns + col; float turn = R(-28f, 28f);
                GameObject made = One(n, (col + row) % 3 == 0, turn); foreach (var each in made.GetComponentsInChildren<Renderer>(true)) if (each.name != "Shadow on the Counter" && each.name != "Art Item") each.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                Bounds b = Box(made);
                made.transform.localScale *= s * R(1.02f, 1.2f) / Mathf.Max(b.size.x, b.size.y, 0.01f); b = Box(made);
                var at = new Vector3((col + (row % 2) * 0.5f + 0.25f) * Wide / Columns - Wide / 2f + R(-0.08f, 0.08f), (row + 0.5f) * High / Rows - High / 2f + R(-0.06f, 0.06f), 0f);
                Vector3 place = _stage.TransformPoint(Film.Place(at)); made.transform.position += new Vector3(place.x - b.center.x, place.y - b.center.y, to.z + 0.1f - b.max.z);
                foreach (int dx in new[] { -1, 0, 1 }) foreach (int dy in new[] { -1, 0, 1 })
                {
                    if (dx == 0 && dy == 0) continue;
                    float x = at.x + dx * Wide, y = at.y + dy * High; if (Mathf.Abs(x) > Wide / 2f + 2.5f || Mathf.Abs(y) > High / 2f + 2.5f) continue;
                    Object.Instantiate(made, _stage).transform.position = made.transform.position + new Vector3(dx * Wide, dy * High, 0f) * s;
                }
            }
        // A margin on every side for the blend; 120 pixels are one unit.
        _cam.orthographic = true; _cam.orthographicSize = s * (High + 2f * Margin / 120f) / 2f;
        Shoot(folder + "/back_raw.png", (int)(Wide * 120) + 2 * Margin, (int)(High * 120) + 2 * Margin, new(0f, 0f, 12f), new(0f, 0f, 0f), 20f);
        _cam.orthographic = false;
    });
}
