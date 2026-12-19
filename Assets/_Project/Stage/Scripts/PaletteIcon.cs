using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.Stage
{
    /// <summary>The painter's palette in the main menu. The dabs have the colours of the chosen palette.</summary>
    [UxmlElement]
    public partial class PaletteIcon : Button
    {
        // The icon was drawn in a square of this size.
        const float Drawn = 28f;

        public PaletteIcon() => generateVisualContent += Draw;

        void Draw(MeshGenerationContext context)
        {
            float k = contentRect.width / Drawn;
            Vector2 P(float x, float y) => contentRect.position + new Vector2(x, y) * k;
            Painter2D pen = context.painter2D;
            pen.fillColor = resolvedStyle.color;
            pen.BeginPath();
            pen.MoveTo(P(14f, 3f));
            pen.BezierCurveTo(P(7.4f, 3f), P(2f, 7.9f), P(2f, 14f));
            pen.BezierCurveTo(P(2f, 20.1f), P(7.2f, 25f), P(13.6f, 25f));
            pen.BezierCurveTo(P(15.6f, 25f), P(16.5f, 23.7f), P(16f, 22f));
            pen.BezierCurveTo(P(15.4f, 20f), P(16.6f, 18.6f), P(18.6f, 18.6f));
            pen.LineTo(P(22f, 18.6f));
            pen.BezierCurveTo(P(24.6f, 18.6f), P(26f, 16.9f), P(26f, 14f));
            pen.BezierCurveTo(P(26f, 7.5f), P(20.6f, 3f), P(14f, 3f));
            pen.ClosePath();
            pen.Fill();

            Palette palette = Palette.Current;
            void Dab(float x, float y, Color colour)
            {
                pen.fillColor = colour;
                pen.BeginPath();
                pen.Arc(P(x, y), 2.3f * k, 0f, 360f);
                pen.Fill();
            }
            Dab(7.3f, 14.5f, palette.Awning);
            Dab(10.6f, 8.6f, palette.Twin);
            Dab(17f, 7.7f, palette.Dawn[3]);
            Dab(21.6f, 12.4f, palette.Post);
        }
    }
}
