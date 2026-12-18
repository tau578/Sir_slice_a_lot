using System.Collections.Generic;
using SliceALot.Core;
using UnityEngine;

namespace SliceALot.TwinsMotion
{
    /// <summary>How far the surface of a solid is from the eye, for any view point: a small depth picture, made once per cut.</summary>
    public sealed class Relief
    {
        // About 270 cells to the height of the screen.
        const float Cell = 0.0018f;

        readonly Vector2 _corner;
        readonly int _width, _height;
        readonly float[] _depth;

        public Relief(Solid solid, Viewpoint viewpoint)
        {
            var points = new Vector3[solid.Positions.Count];
            Vector2 min = Vector2.positiveInfinity, max = Vector2.negativeInfinity;
            for (int i = 0; i < points.Length; i++)
            {
                Vector2 p = viewpoint.Project(solid.Positions[i], out float depth);
                points[i] = new Vector3(p.x, p.y, depth);
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
            _corner = min;
            _width = Mathf.CeilToInt((max.x - min.x) / Cell) + 1;
            _height = Mathf.CeilToInt((max.y - min.y) / Cell) + 1;
            _depth = new float[_width * _height];
            System.Array.Fill(_depth, float.PositiveInfinity);

            List<int> triangles = solid.Triangles;
            for (int t = 0; t < triangles.Count; t += 3) Draw(points[triangles[t]], points[triangles[t + 1]], points[triangles[t + 2]]);
        }

        /// <summary>Infinity if there is nothing on this ray.</summary>
        public float Depth(Vector2 view)
        {
            int x = Mathf.FloorToInt((view.x - _corner.x) / Cell), y = Mathf.FloorToInt((view.y - _corner.y) / Cell);
            return x < 0 || y < 0 || x >= _width || y >= _height ? float.PositiveInfinity : _depth[y * _width + x];
        }

        void Draw(Vector3 a, Vector3 b, Vector3 c)
        {
            Vector2 ab = b - a, ac = c - a;
            float area = ab.x * ac.y - ab.y * ac.x;
            if (area == 0f) return;
            int left = Index(Mathf.Min(a.x, b.x, c.x) - _corner.x), right = Index(Mathf.Max(a.x, b.x, c.x) - _corner.x);
            int low = Index(Mathf.Min(a.y, b.y, c.y) - _corner.y), high = Index(Mathf.Max(a.y, b.y, c.y) - _corner.y);
            for (int y = low; y <= high; y++)
                for (int x = left; x <= right; x++)
                {
                    float px = _corner.x + (x + 0.5f) * Cell - a.x, py = _corner.y + (y + 0.5f) * Cell - a.y;
                    float u = (px * ac.y - py * ac.x) / area, v = (ab.x * py - ab.y * px) / area;
                    if (u < 0f || v < 0f || u + v > 1f) continue;
                    ref float depth = ref _depth[y * _width + x];
                    depth = Mathf.Min(depth, a.z + u * (b.z - a.z) + v * (c.z - a.z));
                }
        }

        static int Index(float offset) => Mathf.Max(0, (int)(offset / Cell));
    }
}
