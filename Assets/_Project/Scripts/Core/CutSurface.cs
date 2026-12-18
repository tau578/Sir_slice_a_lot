using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// Поверхность разреза: линия на экране, протянутая вдоль взгляда. Развёрнута на плоскость:
    /// x — путь вдоль линии, y — глубина. Масштаб x выбран так, чтобы расстояния были похожи на настоящие.
    /// </summary>
    sealed class CutSurface
    {
        readonly Viewpoint _viewpoint;
        readonly IReadOnlyList<Vector2> _line;
        readonly float[] _along;
        readonly float _scale;

        public CutSurface(Viewpoint viewpoint, IReadOnlyList<Vector2> line, float meanDepth)
        {
            _viewpoint = viewpoint;
            _line = line;
            _scale = meanDepth;
            _along = new float[line.Count];
            for (int i = 1; i < _along.Length; i++)
                _along[i] = _along[i - 1] + (line[i] - line[i - 1]).magnitude * _scale;
        }

        public float Along(int segment, float part) => Mathf.Lerp(_along[segment], _along[segment + 1], part);

        public Vector3 PointAt(Vector2 flat)
        {
            int segment = System.Array.BinarySearch(_along, flat.x);
            if (segment < 0) segment = ~segment - 1;
            segment = Mathf.Clamp(segment, 0, _line.Count - 2);
            float part = Mathf.InverseLerp(_along[segment], _along[segment + 1], flat.x);
            return _viewpoint.PointAt(Vector2.Lerp(_line[segment], _line[segment + 1], part), flat.y);
        }
    }
}
