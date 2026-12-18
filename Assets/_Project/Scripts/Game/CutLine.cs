using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Game
{
    /// <summary>The dashed knife trail. Points come in view coordinates: the slope of a ray per unit of depth.</summary>
    [RequireComponent(typeof(LineRenderer))]
    public sealed class CutLine : MonoBehaviour
    {
        static readonly int DashTiling = Shader.PropertyToID("_BaseMap_ST");
        // LineRenderer silently drops points that are too close together: without thinning, the trail is invisible.
        const int Stride = 3;

        [SerializeField] Camera view;
        [Tooltip("Distance from the camera: the line must be closer than the cheese."), SerializeField] float depth = 1f;
        [Tooltip("A dash together with its gap; the screen height is 0.63"), SerializeField] float dashPeriod = 0.022f;

        LineRenderer _line;
        MaterialPropertyBlock _properties;

        void Awake()
        {
            _line = GetComponent<LineRenderer>();
            _line.textureMode = LineTextureMode.Stretch;
            _properties = new MaterialPropertyBlock();
            Hide();
        }

        /// <param name="trimmed">Length of the tail that has gone: without it the dashes would crawl after the knife.</param>
        /// <param name="places">Where the points are in the world, when the line lies on something; otherwise it is in front of everything.</param>
        public void Show(IReadOnlyList<Vector2> points, float trimmed, IReadOnlyList<Vector3> places = null)
        {
            float length = 0f, start = 0f;
            Vector2 previous = default;
            int count = (points.Count - 1) / Stride + 1;
            _line.positionCount = count;
            for (int i = 0; i < count; i++)
            {
                // Counted from the knife: the end of the trail is always under the cursor.
                int index = points.Count - 1 - (count - 1 - i) * Stride;
                Vector2 p = points[index];
                if (i > 0) length += (p - previous).magnitude;
                else start = (p - points[0]).magnitude;
                previous = p;
                _line.SetPosition(i, places?[index] ?? view.transform.TransformPoint(new Vector3(p.x, p.y, 1f) * depth));
            }
            _properties.SetVector(DashTiling, new Vector4(length / dashPeriod, 1f, Mathf.Repeat((trimmed + start) / dashPeriod, 1f), 0f));
            _line.SetPropertyBlock(_properties);
            _line.enabled = count > 1;
        }

        public void Hide() => _line.enabled = false;
    }
}
