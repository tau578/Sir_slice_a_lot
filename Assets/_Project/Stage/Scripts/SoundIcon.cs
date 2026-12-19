using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.Stage
{
    /// <summary>The loudspeaker in the main menu: with waves when the sound is on, crossed out when it is off.</summary>
    [UxmlElement]
    public partial class SoundIcon : Button
    {
        // The icon was drawn in a square of this size.
        const float Drawn = 28f;

        public SoundIcon() => generateVisualContent += Draw;

        void Draw(MeshGenerationContext context)
        {
            float k = contentRect.width / Drawn;
            Vector2 P(float x, float y) => contentRect.position + new Vector2(x, y) * k;
            Painter2D pen = context.painter2D;
            (pen.fillColor, pen.strokeColor, pen.lineWidth, pen.lineCap, pen.lineJoin) = (resolvedStyle.color, resolvedStyle.color, 2.6f * k, LineCap.Round, LineJoin.Round);
            pen.BeginPath();
            pen.MoveTo(P(4f, 11f));
            pen.LineTo(P(4f, 17f));
            pen.LineTo(P(9f, 17f));
            pen.LineTo(P(15f, 22f));
            pen.LineTo(P(15f, 6f));
            pen.LineTo(P(9f, 11f));
            pen.ClosePath();
            pen.Fill();
            pen.Stroke();

            pen.BeginPath();
            if (SoundSwitch.On)
            {
                pen.MoveTo(P(19.5f, 10.5f));
                pen.QuadraticCurveTo(P(22.5f, 14f), P(19.5f, 17.5f));
                pen.MoveTo(P(23f, 7.5f));
                pen.QuadraticCurveTo(P(28f, 14f), P(23f, 20.5f));
            }
            else
            {
                pen.MoveTo(P(19.5f, 11f));
                pen.LineTo(P(25.5f, 17f));
                pen.MoveTo(P(25.5f, 11f));
                pen.LineTo(P(19.5f, 17f));
            }
            pen.Stroke();
        }
    }
}
