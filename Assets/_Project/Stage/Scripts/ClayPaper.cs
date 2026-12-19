using SliceALot.TwinsMotion;
using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.Stage
{
    /// <summary>A sheet or a board in the scene with letters in UI Toolkit on it. They move together: the camera looks almost straight at them.</summary>
    public sealed class ClayPaper
    {
        // Points of a 1920 x 1080 screen in a mock-up unit one unit away from the camera, and where the camera stands.
        const float Scale = 2181f, Eye = 10.6f;

        readonly Transform _thing;
        readonly VisualElement _letters;
        readonly Vector3 _place;

        public ClayPaper(Transform thing, VisualElement letters) => (_thing, _letters, _place) = (thing, letters, thing.localPosition);

        /// <param name="away">How far from its place it is, to the right and up, in mock-up units.</param>
        public void Show(Vector2 away)
        {
            _thing.gameObject.SetActive(true);
            _thing.localPosition = _place + (Vector3)away;
            _letters.style.display = DisplayStyle.Flex;
            float points = Scale / (Eye - Film.Place(_place).z);
            _letters.style.translate = new Translate(away.x * points, -away.y * points);
        }

        public void Show(float up) => Show(new Vector2(0f, up));

        public void Hide()
        {
            _thing.gameObject.SetActive(false);
            _letters.style.display = DisplayStyle.None;
        }
    }
}
