using SliceALot.TwinsMotion;
using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.Stage
{
    /// <summary>One cut still to be made: a small knife pressed into the counter. After the cut it is pulled out and its dent stays. See docs/art/hints-and-cuts.md.</summary>
    public sealed class ClayKnife
    {
        static readonly float[] Leans = { 5f, 8f, 4f };
        const int Pulled = 4, Closed = 3;

        // ClayType shows the meshes with these names.
        readonly VisualElement _knife = new() { name = "Knife" }, _dent = new() { name = "Dent" };
        readonly float _lean;
        int _in = ClayLine.Never, _out = ClayLine.Never, _gone = ClayLine.Never;

        /// <param name="number">From the left; the last one goes first.</param>
        public ClayKnife(VisualElement row, int number)
        {
            _lean = Leans[number % Leans.Length];
            Slot.AddToClassList("knife-slot");
            foreach (VisualElement e in new[] { Slot, _dent, _knife })
            {
                e.pickingMode = PickingMode.Ignore;
                if (e == Slot) continue;
                e.AddToClassList("thing");
                Slot.Add(e);
            }
            row.Add(Slot);
        }

        /// <summary>Its place in the line.</summary>
        public VisualElement Slot { get; } = new();

        public void Show(int at) => (_in, _out, _gone) = (at, ClayLine.Never, ClayLine.Never);
        /// <summary>The cut is made.</summary>
        public void Pull(int at) => _out = Mathf.Min(_out, at);
        /// <summary>The task goes, and the dent or the knife with it.</summary>
        public void Squash(int at) => _gone = Mathf.Min(_gone, at);
        public void Hide() => (_in, _out, _gone) = (ClayLine.Never, ClayLine.Never, ClayLine.Never);

        public void Pose(int frame)
        {
            int n = frame - _in, pulled = frame - _out, gone = frame - _gone;
            // Towards the viewer and up, off the counter.
            float up = Film.Hold(pulled, 0f, (0, 8f), (1, 34f), (2, 92f), (3, 176f)), turn = Film.Hold(pulled, 0f, (1, 8f), (2, 22f), (3, 42f)), near = Film.Hold(pulled, 1f, (0, 1.08f), (1, 1.2f), (2, 1.14f), (3, 0.86f));
            Vector2 size = n == 0 ? new(1.36f, 1.3f) : n == 1 ? new(1.1f, 0.92f) : n == 2 ? new(0.97f, 1.04f) : Vector2.one;
            Set(_knife, n >= 0 && pulled < Pulled && gone < 0, size * near, _lean + turn, up);
            // The clay closes over the dent from the sides.
            Set(_dent, n >= 0 && pulled >= 1 && gone < Closed, new(Film.Hold(gone, 1f, (0, 0.75f), (1, 0.45f), (2, 0.18f)), 1f), _lean, 0f);
        }

        static void Set(VisualElement e, bool visible, Vector2 size, float lean, float up)
        {
            e.style.opacity = visible ? 1f : 0f;
            e.style.scale = new Scale(size);
            e.style.rotate = new Rotate(lean);
            e.style.translate = new Translate(Length.Percent(-50f), Length.Percent(-50f - up / 0.92f));
        }
    }
}
