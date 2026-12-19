using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>
    /// Dawn in the menu, then morning, day, evening, night: the sky, the far hill and the tint of the light, from docs/art/palette.md.
    /// The skies and the hills come from the chosen palette, the light is the same in all of them.
    /// The direction of the light never changes, and the cheese has its own light: judging by eye stays fair.
    /// </summary>
    public sealed class TimeOfDay : MonoBehaviour
    {
        static readonly int Sky = Shader.PropertyToID("_Sky"), Tint = Shader.PropertyToID("_Tint");
        // The strength of the shadow side in the mock-ups.
        const float ShadowStrength = 0.992f;
        /// <summary>The time of the main menu; from here to zero the morning comes.</summary>
        public const float Dawn = -1f;
        static readonly Vector3 DawnShadow = new(0.62f, 0.56f, 0.78f);

        [SerializeField] Light sun;
        [SerializeField] Renderer sky;
        [SerializeField] Renderer hill;
        [SerializeField] DawnSky dawn;
        [Header("Morning, day, evening, night")]
        [Tooltip("Linear"), SerializeField] Vector3[] lights;
        [Tooltip("Linear"), SerializeField] Vector3[] shadows;

        // Copies, so that Play Mode does not change the assets.
        readonly Dictionary<Material, Material> _clay = new();
        float _time;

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

        void OnEnable() => Palette.Changed += Repaint;
        void OnDisable() => Palette.Changed -= Repaint;
        void Repaint() => Show(_time);

        /// <param name="time">0 is morning, 3 is night; a fraction is in between. Below zero it is the dawn.</param>
        public void Show(float time)
        {
            _time = time;
            dawn.Show(-time);
            Vector3 morning = Vector3.Lerp(shadows[0], DawnShadow, -time);
            time = Mathf.Max(time, 0f);
            Color[] skies = Palette.Current.Skies, hills = Palette.Current.Hills;
            int from = Mathf.Clamp(Mathf.FloorToInt(time), 0, 3), to = Mathf.Min(from + 1, 3);
            float k = time - from;
            sun.color = Linear(Vector3.Lerp(lights[from], lights[to], k));
            Color shadow = Linear(Vector3.Lerp(from == 0 ? morning : shadows[from], shadows[to], k) * ShadowStrength);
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
