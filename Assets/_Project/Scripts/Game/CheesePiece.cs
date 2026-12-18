using System.Collections.Generic;
using SliceALot.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace SliceALot.Game
{
    /// <summary>A piece in the scene: the whole item or what is left after a cut.</summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class CheesePiece : MonoBehaviour
    {
        Mesh _mesh;

        public Solid Solid { get; private set; }

        /// <summary>The centre of mass in the solid's coordinates; the object's pivot is here.</summary>
        public Vector3 Center { get; private set; }

        /// <summary>Where to move the piece so that it leaves its neighbours: away from all its cuts.</summary>
        public Vector3 Away { get; private set; }

        public static CheesePiece Create(string name, Solid solid, Material rind, Material flesh)
        {
            var piece = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)).AddComponent<CheesePiece>();
            piece.GetComponent<MeshRenderer>().sharedMaterials = new[] { rind, flesh };
            piece.Show(solid);
            return piece;
        }

        /// <summary>How far the piece reaches below its centre at this rotation.</summary>
        public float DepthBelowPivot(Quaternion rotation)
        {
            float lowest = float.PositiveInfinity;
            foreach (Vector3 p in Solid.Positions) lowest = Mathf.Min(lowest, (rotation * (p - Center)).y);
            return -lowest;
        }

        /// <summary>How far the piece reaches to either side of its centre at this rotation.</summary>
        public float HalfWidth(Quaternion rotation)
        {
            float farthest = 0f;
            foreach (Vector3 p in Solid.Positions) farthest = Mathf.Max(farthest, Mathf.Abs((rotation * (p - Center)).x));
            return farthest;
        }

        void Show(Solid solid)
        {
            Solid = solid;
            Center = solid.Centroid();
            foreach (Vector3 normal in solid.CutNormals) Away -= normal;
            var vertices = new List<Vector3>(solid.Positions.Count);
            foreach (Vector3 p in solid.Positions) vertices.Add(p - Center);
            var normals = new List<Vector3>(solid.RindNormals);
            var rind = new List<int>(solid.Triangles.Count);
            var flesh = new List<int>();
            // The cut has its own vertices: the edge with the rind stays sharp while the cut itself is smooth.
            var fleshVertices = new Dictionary<(int vertex, int face), int>();

            for (int t = 0; t < solid.TriangleCount; t++)
            {
                int face = solid.Faces[t];
                Vector3 a = solid.Positions[solid.Triangles[t * 3]];
                Vector3 area = Vector3.Cross(solid.Positions[solid.Triangles[t * 3 + 1]] - a, solid.Positions[solid.Triangles[t * 3 + 2]] - a);
                for (int k = 0; k < 3; k++)
                {
                    int vertex = solid.Triangles[t * 3 + k];
                    if (face == Solid.Rind)
                    {
                        rind.Add(vertex);
                        continue;
                    }
                    if (!fleshVertices.TryGetValue((vertex, face), out int index))
                    {
                        index = vertices.Count;
                        vertices.Add(vertices[vertex]);
                        normals.Add(Vector3.zero);
                        fleshVertices.Add((vertex, face), index);
                    }
                    normals[index] += area;
                    flesh.Add(index);
                }
            }

            for (int i = solid.Positions.Count; i < normals.Count; i++) normals[i] = normals[i].normalized;

            _mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32, subMeshCount = 2 };
            _mesh.SetVertices(vertices);
            _mesh.SetNormals(normals);
            if (solid.Body != null) DescribeCheese(solid, vertices);
            _mesh.SetTriangles(rind, 0);
            _mesh.SetTriangles(flesh, 1);
            GetComponent<MeshFilter>().sharedMesh = _mesh;
        }

        // For the cheese shader: the pattern stays in place when the cheese is cut, and the rind shows on the cut.
        void DescribeCheese(Solid solid, List<Vector3> vertices)
        {
            var inside = new List<Vector4>(vertices.Count);
            var open = new List<Vector2>(vertices.Count);
            for (int i = 0; i < vertices.Count; i++)
            {
                Vector3 p = vertices[i] + Center;
                inside.Add(new Vector4(p.x, p.y, p.z, solid.Body.Depth(p)));
                // A cut is open to the light; only the outside has eyes to look into.
                open.Add(new Vector2(i < solid.Positions.Count ? solid.Openness[i] : 1f, 0f));
            }
            _mesh.SetUVs(0, inside);
            _mesh.SetUVs(1, open);
        }

        void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
        }
    }
}
