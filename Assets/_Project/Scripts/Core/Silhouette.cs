using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// Силуэт тела с данной точки взгляда. Собирается один раз, после этого проверка точки
    /// почти бесплатна: нож проверяет след через каждые несколько пикселей.
    /// </summary>
    public sealed class Silhouette
    {
        const int Cells = 64;

        readonly Vector2[] _points;
        readonly List<int> _triangles;
        readonly List<int>[] _grid = new List<int>[Cells * Cells];
        readonly Rect _bounds;

        public Silhouette(Solid solid, Viewpoint viewpoint)
        {
            _triangles = solid.Triangles;
            _points = new Vector2[solid.Positions.Count];
            Vector2 min = Vector2.positiveInfinity, max = Vector2.negativeInfinity;
            for (int i = 0; i < _points.Length; i++)
            {
                _points[i] = viewpoint.Project(solid.Positions[i], out _);
                min = Vector2.Min(min, _points[i]);
                max = Vector2.Max(max, _points[i]);
            }
            _bounds = Rect.MinMaxRect(min.x, min.y, max.x, max.y);

            for (int t = 0; t < _triangles.Count; t += 3)
            {
                Vector2 a = _points[_triangles[t]], b = _points[_triangles[t + 1]], c = _points[_triangles[t + 2]];
                Vector2Int low = Cell(Vector2.Min(a, Vector2.Min(b, c))), high = Cell(Vector2.Max(a, Vector2.Max(b, c)));
                for (int y = low.y; y <= high.y; y++)
                    for (int x = low.x; x <= high.x; x++)
                        (_grid[y * Cells + x] ??= new List<int>()).Add(t);
            }
        }

        public bool Contains(Vector2 view)
        {
            if (view.x < _bounds.xMin || view.x > _bounds.xMax || view.y < _bounds.yMin || view.y > _bounds.yMax) return false;
            Vector2Int cell = Cell(view);
            List<int> near = _grid[cell.y * Cells + cell.x];
            if (near == null) return false;
            foreach (int t in near)
            {
                Vector2 a = _points[_triangles[t]], b = _points[_triangles[t + 1]], c = _points[_triangles[t + 2]];
                double ab = Plane2D.Side(a, b, view), bc = Plane2D.Side(b, c, view), ca = Plane2D.Side(c, a, view);
                if ((ab >= 0 && bc >= 0 && ca >= 0) || (ab <= 0 && bc <= 0 && ca <= 0)) return true;
            }
            return false;
        }

        Vector2Int Cell(Vector2 p) => new(
            Mathf.Clamp((int)((p.x - _bounds.xMin) / _bounds.width * Cells), 0, Cells - 1),
            Mathf.Clamp((int)((p.y - _bounds.yMin) / _bounds.height * Cells), 0, Cells - 1));
    }
}
