using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>
    /// Morning, day, evening, night: the sky, the far hill and the tint of the light, from docs/art/palette.md, the Blue column.
    /// The direction of the light never changes, and the cheese has its own light: judging by eye stays fair.
    /// </summary>
    public sealed class TimeOfDay : MonoBehaviour
    {
        static readonly int Sky = Shader.PropertyToID("_Sky"), Tint = Shader.PropertyToID("_Tint");
        // The strength of the shadow side in the mock-ups.
        const float ShadowStrength = 0.992f;

        [SerializeField] Light sun;
        [SerializeField] Renderer sky;
        [SerializeField] Renderer hill;
        [Header("Morning, day, evening, night")]
        [SerializeField] Color[] skies;
        [SerializeField] Color[] hills;
        [Tooltip("Linear"), SerializeField] Vector3[] lights;
        [Tooltip("Linear"), SerializeField] Vector3[] shadows;

        // Copies, so that Play Mode does not change the assets.
        readonly Dictionary<Material, Material> _clay = new();

        void Awake()
        {
            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
                foreach (Renderer each in root.GetComponentsInChildren<Renderer>(true))
                {
                    Material[] materials = each.sharedMaterials;
                    for (int i = 0; i < materials.Length; i++) materials[i] = Copy(materials[i]);
                    each.sharedMaterials = materials;
                }
        }

        /// <summary>The copy of a clay material that follows the time of day; anything else is returned as it is.</summary>
        public Material Copy(Material material)
        {
            if (material == null || !material.HasColor(Sky) || _clay.ContainsValue(material)) return material;
            if (!_clay.TryGetValue(material, out Material copy)) _clay.Add(material, copy = new Material(material));
            return copy;
        }

        /// <param name="time">0 is morning, 3 is night; a fraction is in between.</param>
        public void Show(float time)
        {
            int from = Mathf.Clamp(Mathf.FloorToInt(time), 0, 3), to = Mathf.Min(from + 1, 3);
            float k = time - from;
            sun.color = Linear(Vector3.Lerp(lights[from], lights[to], k));
            Color shadow = Linear(Vector3.Lerp(shadows[from], shadows[to], k) * ShadowStrength);
            foreach (Material each in _clay.Values) each.SetColor(Sky, shadow);
            sky.sharedMaterial.SetColor(Tint, Color.Lerp(skies[from], skies[to], k));
            hill.sharedMaterial.SetColor(Tint, Color.Lerp(hills[from], hills[to], k));
        }

        static Color Linear(Vector3 c) => new Color(c.x, c.y, c.z).gamma;

        void OnDestroy()
        {
            foreach (Material copy in _clay.Values) Destroy(copy);
        }
    }
}
