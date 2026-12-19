using UnityEngine.UIElements;

namespace SliceALot.Stage
{
    /// <summary>Lines of the receipt and of the boards: labels side by side, the style sheet places them.</summary>
    static class Rows
    {
        public static VisualElement Add(VisualElement parent, string look, params string[] cells)
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList(look);
            for (int i = 0; i < cells.Length; i++)
            {
                var label = new Label(cells[i]) { pickingMode = PickingMode.Ignore };
                label.AddToClassList("cell");
                label.AddToClassList("cell-" + (i + 1));
                row.Add(label);
            }
            parent.Add(row);
            return row;
        }
    }
}
