using System.Collections.Generic;
using SliceALot.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace SliceALot.Game
{
    /// <summary>Кусок сыра на сцене: целая головка или то, что осталось после разреза.</summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class CheesePiece : MonoBehaviour
    {
        Mesh _mesh;

        public Solid Solid { get; private set; }

        public static CheesePiece Create(string name, Solid solid, Material rind, Material flesh)
        {
            var piece = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)).AddComponent<CheesePiece>();
            piece.GetComponent<MeshRenderer>().sharedMaterials = new[] { rind, flesh };
            piece.Show(solid);
            return piece;
        }

        /// <summary>Насколько кусок опускается ниже своего центра при таком повороте.</summary>
        public float DepthBelowPivot(Quaternion rotation)
        {
            float lowest = float.PositiveInfinity;
            foreach (Vector3 p in Solid.Positions) lowest = Mathf.Min(lowest, (rotation * p).y);
            return -lowest;
        }

        void Show(Solid solid)
        {
            Solid = solid;
            var vertices = new List<Vector3>(solid.Positions);
            var normals = new List<Vector3>(solid.RindNormals);
            var rind = new List<int>(solid.Triangles.Count);
            var flesh = new List<int>();
            // Вершины среза отдельные: на кромке с коркой остаётся резкая грань, а сам срез гладкий.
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
                        vertices.Add(solid.Positions[vertex]);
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
            _mesh.SetTriangles(rind, 0);
            _mesh.SetTriangles(flesh, 1);
            GetComponent<MeshFilter>().sharedMesh = _mesh;
        }

        void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
        }
    }
}
