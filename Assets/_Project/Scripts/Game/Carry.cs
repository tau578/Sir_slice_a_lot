using UnityEngine;

namespace SliceALot.Game
{
    /// <summary>Moves a piece onto its support.</summary>
    sealed class Carry
    {
        readonly Transform _piece, _support;
        readonly Vector3 _from, _offset;
        readonly Quaternion _fromRotation, _toRotation;
        readonly float _scale;

        public Carry(CheesePiece piece, Transform support, Vector3 offset, Quaternion rotation, float scale = 1f)
        {
            _piece = piece.transform;
            _support = support;
            _from = _piece.position;
            _fromRotation = _piece.rotation;
            _toRotation = rotation;
            _scale = scale;
            _offset = offset + Vector3.up * (piece.DepthBelowPivot(rotation) * scale);
        }

        /// <summary>The rotation that lays the piece on its last cut.</summary>
        public static Quaternion CutSideDown(CheesePiece piece)
        {
            Quaternion rotation = piece.transform.rotation;
            if (piece.Solid.CutNormals.Count == 0) return rotation;
            return Quaternion.FromToRotation(rotation * piece.Solid.CutNormals[^1], Vector3.down) * rotation;
        }

        public void Apply(float k)
        {
            _piece.SetPositionAndRotation(
                Vector3.Lerp(_from, _support.position + _offset, k),
                Quaternion.Slerp(_fromRotation, _toRotation, k));
            _piece.localScale = Vector3.one * Mathf.Lerp(1f, _scale, k);
        }

        public void Finish() => _piece.SetParent(_support, true);
    }
}
