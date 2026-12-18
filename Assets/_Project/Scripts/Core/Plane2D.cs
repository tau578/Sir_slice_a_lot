using UnityEngine;

namespace SliceALot.Core
{
    static class Plane2D
    {
        /// <summary>Больше нуля, если точка слева от направления a → b. Удвоенная площадь треугольника.</summary>
        public static double Side(Vector2 a, Vector2 b, Vector2 p) =>
            ((double)b.x - a.x) * ((double)p.y - a.y) - ((double)b.y - a.y) * ((double)p.x - a.x);
    }
}
