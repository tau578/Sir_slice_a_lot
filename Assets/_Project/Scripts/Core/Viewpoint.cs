using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// The player's eye in the solid's coordinates. A view point is the slope of a ray: (right, up) per unit of depth.
    /// A straight line on the screen stays straight in these coordinates; in space it is a plane through the eye.
    /// The whole solid must be in front of the eye.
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
