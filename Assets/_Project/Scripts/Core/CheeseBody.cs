using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// What a cheese is made of, as a formula: a wheel with a rind, sides sliced off with a knife and round eyes. The pieces keep it
    /// after a cut, so any point of a new cut knows how deep under the rind it lies.
    /// </summary>
    public sealed class CheeseBody : IRind
    {
        // Blunted edges: a razor-sharp one would come out jagged on the mesh.
        const float EdgeSoftness = 0.035f;
        const float Rounding = 0.16f;
        const int HarmonicCount = 3;
        const int SwellingCount = 3;
        const int OcclusionSteps = 4;
        const float FarOutside = 0.15f;
        // Thinner walls between an eye and its neighbours would come out torn.
        const float ThinnestWall = 0.05f;

        readonly float _half, _lean, _tilt;
        readonly Vector2 _thickSide;
        // Sliced sides: xy is the direction out of the cheese, z is the distance from the middle.
        readonly Vector3[] _sides;
        readonly Vector2[] _harmonics = new Vector2[HarmonicCount];
        readonly Vector4[] _swellings = new Vector4[SwellingCount * 2];
        Eye[] _eyes = System.Array.Empty<Eye>();
        Vector3 _offset;
        float _scale = 1f;
        // The last column: the part of the formula that does not depend on the height.
        float _columnX = float.NaN, _columnZ, _radius, _top, _bottom;

        public CheeseBody(System.Random random, CheeseShape shape)
        {
            _half = shape.flattening;
            // The first sliced side looks at the player, so that the flesh is seen at once; the second one is next to it.
            // Flat sides keep the cheese convex: a missing wedge would leave a gap in the silhouette, and the knife would stop there.
            _sides = new Vector3[shape.sides];
            float facing = -Mathf.PI * 0.5f + Range(random, -0.6f, 0.6f), turn = random.Next(2) == 0 ? -1f : 1f, towards = facing;
            for (int i = 0; i < _sides.Length; i++)
            {
                Vector2 outwards = Along(towards);
                _sides[i] = new Vector3(outwards.x, outwards.y, Range(random, shape.nearestSide, shape.farthestSide));
                towards += turn * Range(random, 1.2f, 2f);
            }
            // Thicker along the first side, not behind it: there the slope could even the cheese out.
            _thickSide = Along(facing + Range(random, 1.1f, 2f) * (random.Next(2) == 0 ? -1f : 1f));
            _lean = shape.slope * _half * Range(random, 0.8f, 1.2f);
            // The base is closer to flat than the top, as a wheel that has been lying on a shelf.
            _tilt = _lean * Range(random, 0.1f, 0.4f);
            for (int i = 0; i < _harmonics.Length; i++)
                _harmonics[i] = new Vector2(shape.unevenness * Range(random, 0.5f, 1f) / (i + 1), Angle(random));
            for (int i = 0; i < _swellings.Length; i++)
            {
                Vector2 at = Along(Angle(random)) * Range(random, 0.1f, 0.8f);
                float height = shape.swelling * Range(random, -0.5f, 1f) * (i < SwellingCount ? 1f : 0.4f);
                _swellings[i] = new Vector4(at.x, at.y, height, Range(random, 0.08f, 0.25f));
            }


            AddEyes(random, shape);
        }

        /// <summary>How far under the rind a point lies. The sliced sides and the eyes do not count: their walls are flesh.</summary>
        public float Depth(Vector3 p) => -Wheel(p / _scale - _offset) * _scale;

        /// <summary>How much light reaches the surface: 1 in the open, less at the bottom of an eye.</summary>
        public float Openness(Vector3 p, Vector3 normal)
        {
            p = p / _scale - _offset;
            if (!IsSheltered(p)) return 1f;
            float closed = 0f, weight = 1f, total = 0f;
            for (int i = 1; i <= OcclusionSteps; i++)
            {
                float distance = 0.07f * i;
                closed += weight * Mathf.Clamp01(1f - Field(p + normal * distance) / distance);
                total += weight;
                weight *= 0.75f;
            }
            return 1f - closed / total;
        }

        // Most of the rind is far from any hollow: nothing to compute there.
        bool IsSheltered(Vector3 p)
        {
            const float reach = 0.12f;
            for (int i = 0; i < _eyes.Length; i++)
                if (_eyes[i].Reaches(p, reach)) return true;
            return false;
        }

        /// <summary>Negative inside the cheese, positive outside, in the units of the wheel.</summary>
        internal float Field(Vector3 p)
        {
            float field = Blank(p);
            // An eye only takes away: outside it has nothing to change.
            if (field > FarOutside) return field;
            for (int i = 0; i < _eyes.Length; i++)
                if (_eyes[i].Reaches(p, EdgeSoftness - field)) field = SmoothMax(field, -_eyes[i].Distance(p));
            return field;
        }

        /// <summary>The solid made from the field has been moved and scaled: from now on points are given in its coordinates.</summary>
        internal void Follow(Vector3 offset, float scale)
        {
            _offset = offset;
            _scale = scale;
        }

        float Blank(Vector3 p)
        {
            float wheel = Wheel(p);
            return _sides.Length == 0 ? wheel : SmoothMax(wheel, -ToSide(p));
        }

        /// <summary>The distance to the nearest sliced side. The knife went by hand, so a side is slightly wavy.</summary>
        float ToSide(Vector3 p)
        {
            float nearest = float.PositiveInfinity;
            foreach (Vector3 side in _sides) nearest = Mathf.Min(nearest, side.z - side.x * p.x - side.y * p.z);
            return nearest + 0.012f * Mathf.Sin(5f * p.y + 4f * p.x) + 0.01f * Mathf.Sin(4f * p.z - 3f * p.y);
        }

        float Wheel(Vector3 p)
        {
            if (p.x != _columnX || p.z != _columnZ) EnterColumn(p.x, p.z);
            float top = _top, bottom = _bottom;
            float halfHeight = Mathf.Max((top - bottom) * 0.5f, Rounding), fromMiddle = p.y - (top + bottom) * 0.5f;
            // The sides are barrel-shaped: a wheel sags under its own weight.
            float level = Mathf.Min(1f, Mathf.Abs(fromMiddle) / halfHeight);
            float across = _radius + 0.07f * level * level + Rounding, up = Mathf.Abs(fromMiddle) - halfHeight + Rounding;
            return new Vector2(Mathf.Max(across, 0f), Mathf.Max(up, 0f)).magnitude + Mathf.Min(Mathf.Max(across, up), 0f) - Rounding;
        }

        void EnterColumn(float x, float z)
        {
            _columnX = x;
            _columnZ = z;
            var ground = new Vector2(x, z);
            float angle = Mathf.Atan2(z, x), radius = 1f;
            for (int i = 0; i < _harmonics.Length; i++)
                radius += _harmonics[i].x * Mathf.Cos((i + 2) * angle + _harmonics[i].y);
            _radius = ground.magnitude - radius;
            float side = Vector2.Dot(ground, _thickSide);
            _top = _half + _lean * side;
            _bottom = -_half - _tilt * side;
            for (int i = 0; i < _swellings.Length; i++)
            {
                Vector4 s = _swellings[i];
                float dx = x - s.x, dz = z - s.y, height = s.z * Mathf.Exp(-(dx * dx + dz * dz) / s.w);
                if (i < SwellingCount) _top += height;
                else _bottom -= height;
            }
        }

        void AddEyes(System.Random random, CheeseShape shape)
        {
            var eyes = new List<Eye>();
            for (int attempt = 0; attempt < shape.eyes * 12 && eyes.Count < shape.eyes; attempt++)
            {
                // Many small eyes and a few large ones, the large ones first so that they find a place.
                float part = eyes.Count / (float)shape.eyes;
                float radius = Mathf.Lerp(shape.largestEye, shape.smallestEye, Mathf.Sqrt(part)) * Range(random, 0.85f, 1.1f);
                if (!FindSurface(random, out Vector3 surface, out Vector3 normal)) continue;
                // The centre is never deeper than this, so an eye always opens to the outside.
                var eye = new Eye(surface - normal * (radius * Range(random, 0f, 0.45f)), radius,
                    new Vector3(Range(random, 0.85f, 1.15f), Range(random, 0.75f, 1.05f), Range(random, 0.85f, 1.15f)));
                bool free = _sides.Length == 0 || IsClean(-Wheel(eye.Center), radius) && IsClean(ToSide(eye.Center), radius);
                foreach (Eye other in eyes) free &= (other.Center - eye.Center).magnitude > (other.Radius + radius) * 1.08f + ThinnestWall;
                if (free) eyes.Add(eye);
            }
            _eyes = eyes.ToArray();
        }

        // An eye either opens wide through a wall or stays well away from it.
        static bool IsClean(float toWall, float radius) => toWall < radius * 0.6f || toWall > radius * 1.1f + ThinnestWall;

        // Walks from the outside towards a random point near the middle until it meets the cheese.
        bool FindSurface(System.Random random, out Vector3 point, out Vector3 normal)
        {
            Vector3 from = Direction(random) * 2.2f;
            Vector3 target = Vector3.Scale(Direction(random), new Vector3(0.7f, _half * 0.6f, 0.7f));
            Vector3 step = (target - from).normalized;
            point = from;
            normal = Vector3.up;
            for (int i = 0; i < 60; i++)
            {
                float distance = Blank(point);
                if (distance < 0.004f)
                {
                    normal = Slope(point, Blank);
                    return true;
                }
                point += step * (distance * 0.7f);
                if (point.sqrMagnitude > 6f) break;
            }
            return false;
        }

        /// <summary>The direction out of the cheese, from four points around instead of six.</summary>
        internal static Vector3 Slope(Vector3 p, System.Func<Vector3, float> field)
        {
            const float e = 0.015f;
            float a = field(new Vector3(p.x + e, p.y - e, p.z - e)), b = field(new Vector3(p.x - e, p.y - e, p.z + e));
            float c = field(new Vector3(p.x - e, p.y + e, p.z - e)), d = field(new Vector3(p.x + e, p.y + e, p.z + e));
            return new Vector3(a - b - c + d, -a - b + c + d, -a + b - c + d).normalized;
        }

        static float SmoothMax(float a, float b)
        {
            float h = Mathf.Max(EdgeSoftness - Mathf.Abs(a - b), 0f) / EdgeSoftness;
            return Mathf.Max(a, b) + h * h * EdgeSoftness * 0.25f;
        }

        static float Range(System.Random random, float min, float max) => min + (max - min) * (float)random.NextDouble();

        static float Angle(System.Random random) => Range(random, 0f, Mathf.PI * 2f);

        static Vector2 Along(float angle) => new(Mathf.Cos(angle), Mathf.Sin(angle));

        static Vector3 Direction(System.Random random)
        {
            float y = Range(random, -1f, 1f), angle = Angle(random), r = Mathf.Sqrt(1f - y * y);
            return new Vector3(r * Mathf.Cos(angle), y, r * Mathf.Sin(angle));
        }

        /// <summary>A gas bubble: almost a ball.</summary>
        readonly struct Eye
        {
            public readonly Vector3 Center;
            public readonly float Radius;
            readonly Vector3 _stretch;
            readonly float _narrowest, _reach;

            public Eye(Vector3 center, float radius, Vector3 stretch)
            {
                Center = center;
                Radius = radius;
                _stretch = new Vector3(1f / stretch.x, 1f / stretch.y, 1f / stretch.z);
                _narrowest = Mathf.Min(stretch.x, Mathf.Min(stretch.y, stretch.z));
                _reach = radius * Mathf.Max(stretch.x, Mathf.Max(stretch.y, stretch.z));
            }

            /// <summary>Whether the wall of the eye can be nearer than this. Cheap and never wrong in saying no.</summary>
            public bool Reaches(Vector3 p, float distance)
            {
                float x = p.x - Center.x, y = p.y - Center.y, z = p.z - Center.z, reach = _reach + distance / _narrowest * 1.2f;
                return reach > 0f && x * x + y * y + z * z < reach * reach;
            }

            public float Distance(Vector3 p)
            {
                float x = (p.x - Center.x) * _stretch.x, y = (p.y - Center.y) * _stretch.y, z = (p.z - Center.z) * _stretch.z;
                return (Mathf.Sqrt(x * x + y * y + z * z) - Radius) * _narrowest;
            }
        }
    }
}
