using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.TwinsMotion
{
    /// <summary>One cut still to be made: a dash pressed into the counter, which breaks in two.</summary>
    public sealed class ClayDash
    {
        readonly VisualElement _root, _a, _b;
        readonly bool _flows;
        int _in = ClayLine.Never, _out = ClayLine.Never;

        public ClayDash(VisualElement root, bool flows = false) => (_root, _a, _b, _flows) = (root, root[0], root[1], flows);

        public void Show(int at) => (_in, _out) = (at, ClayLine.Never);
        public void Break(int at) => _out = Mathf.Min(_out, at);
        public void Hide() => (_in, _out) = (ClayLine.Never, ClayLine.Never);

        public void Pose(int frame)
        {
            int pressed = frame - _in, broken = frame - _out;
            ClayPose.Set(_root, pressed >= 0 && broken < 4, pressed == 0 ? new(1.8f, 0.45f) : pressed == 1 ? new(0.85f, 1.2f) : Vector2.one, 0f, _flows);
            float angle = Film.Hold(broken, 0f, (0, 10f), (1, 35f), (2, 60f), (3, 80f)), fall = Film.Hold(broken, 0f, (1, 8f), (2, 28f), (3, 60f));
            Break(_a, angle, fall);
            Break(_b, -angle, fall);
        }

        static void Break(VisualElement part, float angle, float fall)
        {
            part.style.rotate = new Rotate(angle);
            part.style.translate = new Translate(angle * 0.2f, fall);
        }
    }
}
