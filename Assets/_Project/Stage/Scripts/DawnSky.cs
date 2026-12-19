using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>The striped sky behind the main menu. It stands in front of the plain one and turns into the morning: docs/art/palette.md.</summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class DawnSky : MonoBehaviour
    {
        // Where the four colours lie, in mock-up units.
        static readonly float[] Heights = { 0.9f, 1.7f, 2.7f, 3.6f };

        Mesh _mesh;
        float[] _heights;
        Color32[] _colours;

        /// <param name="left">1 is the dawn, 0 is the morning: the plain sky takes over.</param>
        public void Show(float left)
        {
            gameObject.SetActive(left > 0f);
            if (left <= 0f) return;
            if (_mesh == null) Build();
            Palette palette = Palette.Current;
            for (int i = 0; i < _colours.Length; i++)
            {
                _colours[i] = Color.Lerp(palette.Skies[0], At(palette.Dawn, _heights[i]), left);
                _colours[i].a = 0;
            }
            _mesh.colors32 = _colours;
        }

        static Color At(Color[] dawn, float height)
        {
            for (int i = 1; i < dawn.Length; i++)
                if (height < Heights[i]) return Color.Lerp(dawn[i - 1], dawn[i], Mathf.InverseLerp(Heights[i - 1], Heights[i], height));
            return dawn[^1];
        }

        void Build()
        {
            var filter = GetComponent<MeshFilter>();
            filter.sharedMesh = _mesh = Instantiate(filter.sharedMesh);
            Vector3[] vertices = _mesh.vertices;
            _heights = System.Array.ConvertAll(vertices, v => v.y + transform.localPosition.y);
            _colours = new Color32[vertices.Length];
        }

        void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
        }
    }
}
