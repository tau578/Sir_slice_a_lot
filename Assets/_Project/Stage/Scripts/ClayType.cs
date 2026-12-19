using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace SliceALot.Stage
{
    /// <summary>
    /// The big words, the buttons, the knives, the mice and the price tag as clay things in the scene: docs/art/clay-lettering.md. UI Toolkit still places them, moves them and
    /// answers to the mouse and the keyboard, but does not draw them: this puts a mesh where every one of them is.
    /// </summary>
    public sealed class ClayType : MonoBehaviour
    {
        // How far towards the viewer, in mock-up units: on the edge of the counter; in front of the customers and the scales.
        const float Counter = 1.97f, Air = 4f;
        // How unevenly the letters are put: degrees, then shares of the size of the font.
        const float Lean = 3.2f, Jump = 0.03f, Growth = 0.05f;
        // The letters on a button are thinner. The plate is behind its letter, the letters on a button stand on the lump.
        const float OnButton = 0.6f, OnLump = 0.5f;
        // Letters of the class "ink", on cream clay. The colour of the clay, not of the screen.
        static readonly Color32 Ink = new(74, 42, 80, 0);
        // Points of the page in one unit of SM_Hints.fbx.
        const float ThingUnit = 100f;

        [SerializeField] Camera view;
        [SerializeField] TimeOfDay time;
        [SerializeField] Material clay;
        [Tooltip("From SM_Letters.fbx and SM_Hints.fbx, found by their names"), SerializeField] Mesh[] meshes;
        [SerializeField] UIDocument[] pages;

        readonly Dictionary<string, Mesh> _byName = new();
        readonly Dictionary<char, (Mesh letter, Mesh plate)> _letters = new();
        readonly Dictionary<Mesh, Mesh> _inked = new();
        // The words are spelled out in letters; a thing has the name of its mesh.
        readonly List<VisualElement> _words = new(), _things = new();
        readonly List<ClayLumpButton> _buttons = new();
        readonly List<Piece> _pieces = new();
        int _used;

        sealed class Piece
        {
            public Transform Place;
            public MeshFilter Shape;
            public MeshRenderer Look;
        }

        void Awake()
        {
            clay = time.Copy(clay);
            foreach (Mesh mesh in meshes) _byName[mesh.name] = mesh;
        }

        // After the pages have made their lines in OnEnable.
        void Start()
        {
            foreach (UIDocument page in pages)
            {
                page.rootVisualElement.Query(className: "clay").ForEach(_words.Add);
                page.rootVisualElement.Query(className: "thing").ForEach(_things.Add);
                page.rootVisualElement.Query<Button>(className: "lump").ForEach(b => _buttons.Add(new ClayLumpButton(b, transform, _byName["Lump"], _byName["String"], clay)));
            }
        }

        void OnDestroy()
        {
            foreach (ClayLumpButton button in _buttons) button.Destroy();
            foreach (Mesh mesh in _inked.Values) Destroy(mesh);
        }

        void LateUpdate()
        {
            _used = 0;
            foreach (ClayLumpButton button in _buttons) button.Follow(this);
            foreach (VisualElement word in _words)
                if (IsShown(word)) Put(word);
            foreach (VisualElement thing in _things)
                if (IsShown(thing)) Put(thing, _byName[thing.name], ThingUnit, Counter, 0, 1f, 0f, true);
            for (int i = _used; i < _pieces.Count; i++) _pieces[i].Place.gameObject.SetActive(false);
        }

        /// <summary>Laid out, and neither it nor anything round it is hidden.</summary>
        public static bool IsShown(VisualElement e)
        {
            if (float.IsNaN(e.layout.width)) return false;
            for (; e != null; e = e.hierarchy.parent)
                if (e.resolvedStyle.display == DisplayStyle.None || e.resolvedStyle.opacity < 0.5f) return false;
            return true;
        }

        void Put(VisualElement word)
        {
            bool inAir = word.ClassListContains("label"), onButton = word.ClassListContains("caption"), inInk = word.ClassListContains("ink");
            if (onButton && word.parent.ClassListContains("blank")) return;
            for (int i = 0; i < word.childCount; i++)
            {
                VisualElement letter = word[i];
                if (letter.ClassListContains("space") || float.IsNaN(letter.layout.width)) continue;
                var glyph = (Label)letter[0];
                if (letter[1].resolvedStyle.opacity > 0.5f) Put(letter[1], _byName["Ball"], letter.resolvedStyle.fontSize, Counter, 0, 1f, 0f, !inAir);
                if (glyph.resolvedStyle.opacity < 0.5f || glyph.text.Length == 0) continue;
                (Mesh mesh, Mesh plate) = Find(glyph.text[0]);
                // A letter nobody has sculpted stays flat.
                if (mesh == null)
                {
                    glyph.style.visibility = Visibility.Visible;
                    continue;
                }
                float size = glyph.resolvedStyle.fontSize, lift = onButton ? word.parent.layout.height * OnLump * ClayLumpButton.Thickness(word.parent) : 0f;
                int seed = i * 7 + glyph.text[0];
                Put(glyph, inInk ? Inked(mesh) : mesh, size, inAir ? Air : Counter, seed, onButton ? OnButton : 1f, lift, !inAir);
                if (inAir && plate != null) Put(glyph, plate, size, Air, seed, 1f, 0f, false);
            }
        }

        (Mesh letter, Mesh plate) Find(char c)
        {
            if (_letters.TryGetValue(c, out (Mesh, Mesh) known)) return known;
            _byName.TryGetValue($"L {(int)c:X4}", out Mesh letter);
            _byName.TryGetValue($"B {(int)c:X4}", out Mesh plate);
            return _letters[c] = (letter, plate);
        }

        Mesh Inked(Mesh letter)
        {
            if (_inked.TryGetValue(letter, out Mesh known)) return known;
            Mesh mesh = Instantiate(letter);
            var colours = new Color32[mesh.vertexCount];
            System.Array.Fill(colours, Ink);
            mesh.colors32 = colours;
            return _inked[letter] = mesh;
        }

        void Put(VisualElement e, Mesh mesh, float size, float depth, int seed, float thick, float lift, bool shadow)
        {
            if (_used == _pieces.Count) _pieces.Add(NewPiece());
            Piece piece = _pieces[_used++];
            if (!piece.Place.gameObject.activeSelf) piece.Place.gameObject.SetActive(true);
            if (piece.Shape.sharedMesh != mesh) piece.Shape.sharedMesh = mesh;
            ShadowCastingMode casts = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
            if (piece.Look.shadowCastingMode != casts) piece.Look.shadowCastingMode = casts;
            float lean = 0f, jump = 0f, grown = 1f;
            if (seed != 0) (lean, jump, grown) = (Lean * Uneven(seed, 1), Jump * Uneven(seed, 2), 1f + Growth * Uneven(seed, 3));
            Place(piece.Place, e, size * grown, depth, lean, jump * size, thick, lift);
        }

        // From -1 to 1, always the same for the same letter in the same place.
        static float Uneven(int seed, int what) => Mathf.Repeat(Mathf.Sin(seed * 12.9898f + what * 78.233f) * 43758.547f, 2f) - 1f;

        Piece NewPiece()
        {
            GameObject made = New("Letter", transform, clay);
            return new Piece { Place = made.transform, Shape = made.GetComponent<MeshFilter>(), Look = made.GetComponent<MeshRenderer>() };
        }

        public static GameObject New(string name, Transform parent, Material material)
        {
            var made = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            made.transform.SetParent(parent, false);
            made.GetComponent<MeshRenderer>().sharedMaterial = material;
            return made;
        }

        /// <summary>Puts a thing where an element of the page is, with its size, its squash and its turn.</summary>
        /// <param name="size">Of one unit of the mesh, in points of the page.</param>
        /// <param name="jump">How much higher, in points.</param>
        /// <param name="lift">How much closer to the viewer, in points.</param>
        public void Place(Transform thing, VisualElement e, float size, float depth = Counter, float lean = 0f, float jump = 0f, float thick = 1f, float lift = 0f)
        {
            Rect page = e.panel.visualTree.layout;
            Vector2 middle = new(e.layout.width * 0.5f, e.layout.height * 0.5f), at = e.LocalToWorld(middle);
            Vector2 right = e.LocalToWorld(middle + Vector2.right) - at, down = e.LocalToWorld(middle + Vector2.up) - at;
            Ray ray = view.ViewportPointToRay(new Vector3(at.x / page.width, 1f - (at.y - jump) / page.height));
            float point = PointAt(depth, ray, page.height, out Vector3 place);
            if (lift > 0f)
            {
                depth += lift * point / transform.lossyScale.z;
                point = PointAt(depth, ray, page.height, out place);
            }
            float turn = Mathf.Atan2(-right.y, right.x) * Mathf.Rad2Deg;
            // The models come with their backs to the viewer.
            thing.SetPositionAndRotation(place, transform.rotation * Quaternion.Euler(0f, 0f, turn + lean) * Quaternion.Euler(0f, 180f, 0f));
            thing.localScale = new Vector3(right.magnitude, down.magnitude, thick) * (size * point / transform.lossyScale.x);
        }

        // The size of one point of the page at this depth, in the units of the scene.
        float PointAt(float depth, Ray ray, float height, out Vector3 place)
        {
            var wall = new Plane(transform.forward, transform.TransformPoint(0f, 0f, -depth));
            wall.Raycast(ray, out float distance);
            place = ray.GetPoint(distance);
            return 2f * Vector3.Dot(place - view.transform.position, view.transform.forward) * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad) / height;
        }
    }
}
