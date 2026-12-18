using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// Глаз игрока в координатах тела. Точка вида — наклон луча: (вправо, вверх) на единицу глубины.
    /// Прямая на экране остаётся прямой в этих координатах, а в пространстве это плоскость через глаз.
    /// Всё тело должно быть перед глазом.
    /// </summary>
    public readonly struct Viewpoint
    {
        readonly Vector3 _eye, _right, _up, _forward;

        public Viewpoint(Vector3 eye, Quaternion rotation)
        {
            _eye = eye;
            _right = rotation * Vector3.right;
            _up = rotation * Vector3.up;
            _forward = rotation * Vector3.forward;
        }

        public Vector2 Project(Vector3 position, out float depth)
        {
            Vector3 p = position - _eye;
            depth = Vector3.Dot(p, _forward);
            return new Vector2(Vector3.Dot(p, _right), Vector3.Dot(p, _up)) / depth;
        }

        public Vector3 PointAt(Vector2 view, float depth) =>
            _eye + (_forward + _right * view.x + _up * view.y) * depth;
    }
}
