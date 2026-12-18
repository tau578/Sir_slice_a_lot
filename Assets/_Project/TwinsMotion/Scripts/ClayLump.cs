using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.TwinsMotion
{
    /// <summary>Small words that come and go as one piece.</summary>
    public sealed class ClayLump
    {
        readonly Label _root;
        readonly bool _flows;
        int _in = ClayLine.Never, _out = ClayLine.Never;

        public ClayLump(Label root, bool flows = false)
        {
            (_root, _flows) = (root, flows);
            if (!flows) ClayPose.KeepCentred(root);
        }

        public string Text { set => _root.text = value; }

        public void Show(string text, int at)
        {
            _root.text = text;
            (_in, _out) = (at, ClayLine.Never);
        }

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
