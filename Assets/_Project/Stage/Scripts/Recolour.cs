using System;
using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>
    /// Puts the chosen palette on the shop, the twins, their scale and the Sir's sleeves. The models have the Blue colours in their
    /// vertices; a shade of a colour stays the same shade of the new one. Everything else keeps its colours: docs/art/palette.md.
    /// </summary>
    public sealed class Recolour : MonoBehaviour
    {
        static readonly int Tint = Shader.PropertyToID("_Tint");
        // How far a colour may be from a shade of a known one, of 255.
        const float Near = 14f;

        [SerializeField] Transform shop;
        [Tooltip("Not wood of the shop"), SerializeField] Transform cuttingBoard;
        [SerializeField] Transform[] twins;
        [SerializeField] Transform scale;
        [Tooltip("The rest of the twins: one colour each"), SerializeField] Renderer[] jumpers;
        [SerializeField] Renderer[] sleeves;

        readonly List<(Mesh mesh, Color32[] colours, (Color32 from, Func<Palette, Color> to)[] rules)> _things = new();

        void Start()
        {
            Collect(shop, ("#D8452E", p => p.Awning), ("#F6F0E2", p => p.AwningOther), ("#8E4630", p => p.Post), ("#6B4134", p => p.Plank), ("#BC8350", p => p.Shelf), ("#8B5433", p => p.Counter));
            foreach (Transform twin in twins) Collect(twin, ("#5B3A5E", p => p.Twin), ("#D8452E", p => p.Bow));
            Collect(scale, ("#5B3A5E", p => p.Scale), ("#D8452E", p => p.Awning));
            Palette.Changed += Paint;
            Paint();
        }

        void OnDestroy()
        {
            Palette.Changed -= Paint;
            foreach (var thing in _things) Destroy(thing.mesh);
        }

        // Copies, so that Play Mode does not change the assets. The same mesh is copied once.
        void Collect(Transform root, params (string from, Func<Palette, Color> to)[] rules)
        {
            var parsed = Array.ConvertAll(rules, r => (ColorUtility.TryParseHtmlString(r.from, out Color c) ? (Color32)c : default, r.to));
            var copies = new Dictionary<Mesh, Mesh>();
            foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>(true))
            {
                Mesh mesh = filter.sharedMesh;
                if (mesh == null || filter.transform == cuttingBoard) continue;
                if (!copies.TryGetValue(mesh, out Mesh copy))
                {
                    Color32[] colours = mesh.colors32;
                    copies.Add(mesh, copy = Array.Exists(colours, c => Find(c, parsed, out _) >= 0) ? Instantiate(mesh) : null);
                    if (copy != null) _things.Add((copy, colours, parsed));
                }
                if (copy != null) filter.sharedMesh = copy;
            }
        }

        void Paint()
        {
            Palette palette = Palette.Current;
            foreach ((Mesh mesh, Color32[] colours, var rules) in _things)
            {
                Color[] targets = Array.ConvertAll(rules, r => r.to(palette));
                var painted = new Color32[colours.Length];
                for (int i = 0; i < painted.Length; i++)
                {
                    painted[i] = colours[i];
                    int rule = Find(colours[i], rules, out float shade);
                    if (rule < 0) continue;
                    painted[i] = targets[rule] * shade;
                    painted[i].a = colours[i].a;
                }
                mesh.colors32 = painted;
            }
            foreach (Renderer jumper in jumpers) jumper.sharedMaterial.SetColor(Tint, palette.Twin);
            foreach (Renderer sleeve in sleeves) sleeve.sharedMaterial.SetColor(Tint, palette.Sleeve);
        }

        /// <param name="shade">1 is the colour itself, less is darker.</param>
        static int Find(Color32 c, (Color32 from, Func<Palette, Color> to)[] rules, out float shade)
        {
            int best = -1;
            float nearest = Near;
            shade = 1f;
            // The alpha is the kind of surface: an eye keeps its colour.
            if (c.a > 127) return best;
            var colour = new Vector3(c.r, c.g, c.b);
            for (int i = 0; i < rules.Length; i++)
            {
                var from = new Vector3(rules[i].from.r, rules[i].from.g, rules[i].from.b);
                float k = Mathf.Clamp(Vector3.Dot(colour, from) / from.sqrMagnitude, 0.65f, 1.12f), distance = (colour - from * k).magnitude;
                if (distance >= nearest) continue;
                (best, nearest, shade) = (i, distance, k);
            }
            return best;
        }
    }
}
