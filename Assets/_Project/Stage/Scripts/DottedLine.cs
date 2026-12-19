using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.Stage
{
    /// <summary>A row of dots across a receipt: borders in UI Toolkit are never dotted.</summary>
    [UxmlElement]
    public partial class DottedLine : VisualElement
    {
        const float Radius = 2.2f, Step = 8f;

        public DottedLine() => generateVisualContent += Draw;

        void Draw(MeshGenerationContext context)
        {
            Painter2D pen = context.painter2D;
            pen.fillColor = resolvedStyle.color;
            for (float x = Radius; x < contentRect.width; x += Step)
            {
                pen.BeginPath();
                pen.Arc(new Vector2(x, contentRect.height * 0.5f), Radius, 0f, 360f);
                pen.Fill();
            }
        }
    }
}
