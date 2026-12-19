using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.Stage
{
    /// <summary>The lump of clay behind one button: red for the main one, dark for the others. It answers to the mouse at once, not in steps.</summary>
    sealed class ClayLumpButton
    {
        // Normal, under the mouse, pressed. The colour of the clay, not of the screen: in the light of the shop it comes out as in docs/art/palette.md,
        // "Letters and the button".
        static readonly Color32[] Main = { new(184, 58, 48, 0), new(206, 72, 58, 0), new(137, 47, 39, 0) }, Quiet = { new(80, 57, 48, 0), new(95, 70, 58, 0), new(58, 41, 33, 0) };
        // How wide the model is in its heights, and how much of each end keeps its shape when the middle is stretched.
        const float ModelWidth = 4.8f, End = 0.7f;

        readonly Button _button;
        readonly Transform _lump, _string;
        readonly Mesh _lumpModel, _stringModel, _lumpMesh, _stringMesh;
        readonly Color32[] _colours;
        bool _over, _down, _focused;
        int _look = -1;
        float _width;

        public ClayLumpButton(Button button, Transform parent, Mesh lump, Mesh ring, Material clay)
        {
            (_button, _lumpModel, _stringModel) = (button, lump, ring);
            (_lumpMesh, _stringMesh) = (Object.Instantiate(lump), Object.Instantiate(ring));
            _colours = new Color32[lump.vertexCount];
            _lump = Make("Lump of " + button.name, parent, _lumpMesh, clay);
            _string = Make("String round " + button.name, parent, _stringMesh, clay);
            button.RegisterCallback<PointerEnterEvent>(_ => _over = true);
            button.RegisterCallback<PointerLeaveEvent>(_ => _over = _down = false);
            button.RegisterCallback<PointerDownEvent>(_ => _down = true, TrickleDown.TrickleDown);
            button.RegisterCallback<PointerUpEvent>(_ => _down = false, TrickleDown.TrickleDown);
            button.RegisterCallback<PointerCaptureOutEvent>(_ => _down = false);
            button.RegisterCallback<FocusInEvent>(_ => _focused = true);
            button.RegisterCallback<FocusOutEvent>(_ => _focused = false);
            // A button that goes away under the mouse gets no farewell.
            button.RegisterCallback<GeometryChangedEvent>(_ => { if (button.resolvedStyle.display == DisplayStyle.None) _over = _down = false; });
            button.userData = this;
        }

        static Transform Make(string name, Transform parent, Mesh mesh, Material clay)
        {
            GameObject made = ClayType.New(name, parent, clay);
            made.GetComponent<MeshFilter>().sharedMesh = mesh;
            return made.transform;
        }

        /// <summary>How thick the lump is now, against its usual thickness.</summary>
        public static float Thickness(VisualElement button) => button.userData is ClayLumpButton lump ? lump.Thick : 1f;

        float Thick => _down ? 0.5f : _over ? 1.12f : 1f;

        public void Follow(ClayType type)
        {
            bool shown = ClayType.IsShown(_button), focused = shown && _focused && !_over && !_button.ClassListContains("blank");
            if (_lump.gameObject.activeSelf != shown) _lump.gameObject.SetActive(shown);
            if (_string.gameObject.activeSelf != focused) _string.gameObject.SetActive(focused);
            if (!shown) return;
            float height = _button.layout.height, width = _button.layout.width / height;
            if (Mathf.Abs(width - _width) > 0.01f)
            {
                _width = width;
                Stretch(_lumpModel, _lumpMesh, width);
                Stretch(_stringModel, _stringMesh, width);
            }
            int look = _down ? 2 : _over ? 1 : 0;
            if (look != _look)
            {
                _look = look;
                System.Array.Fill(_colours, (_button.ClassListContains("quiet") ? Quiet : Main)[look]);
                _lumpMesh.colors32 = _colours;
            }
            type.Place(_lump, _button, height, thick: Thick);
            if (focused) type.Place(_string, _button, height);
        }

        // Only the middle gets longer or shorter: the round ends stay round.
        static void Stretch(Mesh model, Mesh mesh, float width)
        {
            Vector3[] points = model.vertices;
            float middle = ModelWidth * 0.5f - End, wanted = width * 0.5f - End;
            for (int i = 0; i < points.Length; i++)
            {
                float x = Mathf.Abs(points[i].x);
                points[i].x = Mathf.Sign(points[i].x) * (x < middle ? x * wanted / middle : x - middle + wanted);
            }
            mesh.vertices = points;
            mesh.RecalculateBounds();
        }

        public void Destroy()
        {
            Object.Destroy(_lumpMesh);
            Object.Destroy(_stringMesh);
        }
    }
}
