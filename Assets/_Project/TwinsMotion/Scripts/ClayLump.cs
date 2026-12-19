using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.TwinsMotion
{
    /// <summary>Words that come and go as one piece: a label, or an element that gets its letters one by one. Or a group with words of its own.</summary>
    public sealed class ClayLump
    {
        readonly VisualElement _root;
        readonly bool _flows;
        int _in = ClayLine.Never, _out = ClayLine.Never;

        public ClayLump(VisualElement root, bool flows = false)
        {
            (_root, _flows) = (root, flows);
            if (!flows) ClayPose.KeepCentred(root);
        }

        public string Text
        {
            set
            {
                if (_root is Label label) label.text = value;
                else ClayLine.Spell(_root, value);
            }
        }

        public void Show(string text, int at)
        {
            Text = text;
            Show(at);
        }

        public void Show(int at) => (_in, _out) = (at, ClayLine.Never);

        public void Squash(int at) => _out = Mathf.Min(_out, at);

        public void Hide() => (_in, _out) = (ClayLine.Never, ClayLine.Never);

        /// <summary>The words hit the counter on this step.</summary>
        public bool Lands(int frame) => frame == _in;

        public void Pose(int frame)
        {
            int n = frame - _in, gone = frame - _out;
            ClayPose.Set(_root, n >= 0 && gone < 1, gone == 0 ? new(1.1f, 0.4f) : n == 0 ? new(1.12f, 0.6f) : n == 1 ? new(0.96f, 1.08f) : Vector2.one, 0f, _flows);
        }
    }
}
