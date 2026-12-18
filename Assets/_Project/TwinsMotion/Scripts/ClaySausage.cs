using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.TwinsMotion
{
    /// <summary>
    /// A bent sausage of clay through a few points: arms, sleeves and threads of cheese. It is rebuilt for every held pose,
    /// so no skeleton is needed. Points are in the mock-up units of the parent.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class ClaySausage : MonoBehaviour
    {
        const int Around = 14, Along = 26, Cap = 4;

        readonly List<Vector3> _vertices = new(), _normals = new();
        Mesh _mesh;

        /// <param name="first">The direction in which it starts, as a sleeve out of a cuff. Without it the bend is even.</param>
        public void Show(Vector3 a, Vector3 middle, Vector3 b, float radiusA, float radiusMiddle, float radiusB, Vector3? first = null)
        {
            if (_mesh == null) Build();
            gameObject.SetActive(true);
            a = Film.Place(a);
            middle = Film.Place(middle);
            b = Film.Place(b);
            // The curve passes through the middle point.
            Vector3 pull = 2f * middle - (a + b) / 2f;
            Vector3 start = first.HasValue ? Film.Place(first.Value) * (middle - a).magnitude : default;
            Vector3 through = ((middle - a).normalized + (b - middle).normalized).normalized;
            Vector3 Point(float t) => !first.HasValue ? (1 - t) * (1 - t) * a + 2 * t * (1 - t) * pull + t * t * b
                : t < 0.5f ? Hermite(a, start, middle, through * (middle - a).magnitude, t * 2f)
                : Hermite(middle, through * (b - middle).magnitude, b, b - middle, t * 2f - 1f);
            Vector3 side = Vector3.Cross(b - a, middle - a);
            if (side.sqrMagnitude < 1e-6f) side = Vector3.Cross(b - a, Mathf.Abs((b - a).normalized.y) < 0.9f ? Vector3.up : Vector3.right);

            _vertices.Clear();
            _normals.Clear();
            for (int i = -Cap; i <= Along + Cap; i++)
            {
                float t = Mathf.Clamp01(i / (float)Along);
                Vector3 centre = Point(t);
                Vector3 along = (Point(Mathf.Min(1f, t + 0.02f)) - Point(Mathf.Max(0f, t - 0.02f))).normalized;
                // Carried from ring to ring, or a curve that bends twice would twist the skin.
                side = Vector3.ProjectOnPlane(side, along).normalized;
                float radius = (1 - t) * (1 - 2 * t) * radiusA + 4 * t * (1 - t) * radiusMiddle + t * (2 * t - 1) * radiusB;
                // Round ends: the last rings shrink along a half circle.
                float end = i < 0 ? -i / (float)Cap : i > Along ? (i - Along) / (float)Cap : 0f;
                float lift = Mathf.Sin(end * Mathf.PI / 2f) * (i < 0 ? -1f : 1f), narrow = Mathf.Cos(end * Mathf.PI / 2f);
                Vector3 up = Vector3.Cross(along, side).normalized;
                for (int j = 0; j <= Around; j++)
                {
                    float angle = j * 2f * Mathf.PI / Around;
                    Vector3 out_ = side * Mathf.Cos(angle) + up * Mathf.Sin(angle);
                    Vector3 normal = (out_ * narrow + along * lift).normalized;
                    _vertices.Add(centre + normal * radius);
                    _normals.Add(normal);
                }
            }
            _mesh.SetVertices(_vertices);
            _mesh.SetNormals(_normals);
            if (_mesh.GetIndexCount(0) == 0) _mesh.SetTriangles(Triangles(), 0);
            _mesh.RecalculateBounds();
        }

        static Vector3 Hermite(Vector3 a, Vector3 fromA, Vector3 b, Vector3 toB, float t) =>
            a * ((2 * t - 3) * t * t + 1) + fromA * (((t - 2) * t + 1) * t) + b * ((3 - 2 * t) * t * t) + toB * ((t - 1) * t * t);

        public void Hide() => gameObject.SetActive(false);

        void Build()
        {
            _mesh = new Mesh { name = name };
            _mesh.MarkDynamic();
            GetComponent<MeshFilter>().sharedMesh = _mesh;
        }

        static List<int> Triangles()
        {
            var triangles = new List<int>();
            const int row = Around + 1;
            for (int i = 0; i < Along + 2 * Cap; i++)
                for (int j = 0; j < Around; j++)
                {
                    int p = i * row + j;
                    triangles.AddRange(new[] { p, p + 1, p + row, p + 1, p + row + 1, p + row });
                }
            return triangles;
        }

        void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
        }
    }
}
