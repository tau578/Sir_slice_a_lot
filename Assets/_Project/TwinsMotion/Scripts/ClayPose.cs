using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.TwinsMotion
{
    /// <summary>One held pose of an element on the counter.</summary>
    static class ClayPose
    {
        public static StyleScale Size(float x, float y) => new(new Scale(new Vector2(x, y)));

        /// <param name="flows">Placed by its parent; otherwise the element's left and top are its middle.</param>
        public static void Set(VisualElement e, bool visible, Vector2 scale, float down, bool flows = false)
        {
            e.style.opacity = visible ? 1f : 0f;
            e.style.scale = Size(scale.x, scale.y);
            e.style.translate = flows ? new Translate(0f, down) : new Translate(new Length(-50f, LengthUnit.Percent), new Length(-50f + down, LengthUnit.Percent));
        }
    }
}
