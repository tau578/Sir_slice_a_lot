using UnityEngine;

namespace SliceALot.Core
{
    static class Plane2D
    {
        /// <summary>Greater than zero if the point is to the left of a → b. Twice the area of the triangle.</summary>
        public static double Side(Vector2 a, Vector2 b, Vector2 p) =>
            ((double)b.x - a.x) * ((double)p.y - a.y) - ((double)b.y - a.y) * ((double)p.x - a.x);
    }
}
