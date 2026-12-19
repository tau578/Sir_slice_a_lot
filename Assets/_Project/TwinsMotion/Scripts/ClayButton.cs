using UnityEngine.UIElements;

namespace SliceALot.TwinsMotion
{
    /// <summary>The red lump with the main action. It is made in steps, but answers to the mouse at once.</summary>
    public sealed class ClayButton
    {
        readonly Button _root;
        readonly VisualElement _caption;
        int _in = ClayLine.Never, _out = ClayLine.Never;

        public ClayButton(Button root) => (_root, _caption) = (root, root.Q("caption"));

        /// <summary>The words of a button with a caption are modelled letter by letter.</summary>
        public string Text
        {
            set
            {
                if (_caption == null) _root.text = value;
                else ClayLine.Spell(_caption, value);
            }
        }

        public void Show(string text, int at)
        {
            Text = text;
            (_in, _out) = (at, ClayLine.Never);
        }

        public void Squash(int at) => _out = at;

        public void Hide() => (_in, _out) = (ClayLine.Never, ClayLine.Never);

        public void Pose(int frame)
        {
            int made = frame - _in, left = frame - _out;
            _root.style.display = made >= 0 && left < 3 ? DisplayStyle.Flex : DisplayStyle.None;
            _root.EnableInClassList("blank", made < 2 || left >= 1);
            _root.pickingMode = left < 0 ? PickingMode.Position : PickingMode.Ignore;
            // Once the button is made, its size belongs to the style sheet: that is how it answers at once.
            _root.style.scale = left == 0 ? ClayPose.Size(1.05f, 0.7f) : left == 1 ? ClayPose.Size(1.1f, 0.3f) : left >= 2 ? ClayPose.Size(0.5f, 0.16f)
                : made == 0 ? ClayPose.Size(0.28f, 1f) : made == 1 ? ClayPose.Size(1.12f, 0.6f) : made == 2 ? ClayPose.Size(0.95f, 1.12f) : new StyleScale(StyleKeyword.Null);
        }
    }
}
