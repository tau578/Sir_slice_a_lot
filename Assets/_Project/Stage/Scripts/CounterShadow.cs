using SliceALot.Game;
using UnityEngine;
using UnityEngine.Rendering;

namespace SliceALot.Stage
{
    /// <summary>A shadow that darkens the counter and never the customers.</summary>
    static class CounterShadow
    {
        public static void Cast(CheesePiece piece, Material material)
        {
            piece.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            var shadow = new GameObject("Shadow on the Counter", typeof(MeshFilter), typeof(MeshRenderer));
            shadow.transform.SetParent(piece.transform, false);
            shadow.GetComponent<MeshFilter>().sharedMesh = piece.GetComponent<MeshFilter>().sharedMesh;
            var look = shadow.GetComponent<MeshRenderer>();
            look.sharedMaterials = new[] { material, material };
            look.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
        }
    }
}
