using System;
using System.Linq;
using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>The four sets of colours from docs/art/palette.md and docs/art.md. The choice is remembered in the browser.</summary>
    public sealed class Palette
    {
        const string Saved = "palette";

        public static readonly Palette[] All =
        {
            // Blue
            new("#D8452E #F6F0E2 #8E4630 #6B4134 #BC8350 #8B5433 #8E3140 #F3DFB4 #F0E8DA #2C3A66",
                "#8FA9C4 #5F9CC6 #5A4F86 #1C2348", "#A9C4B0 #7F9150 #4A4A68 #2B3350", "#E8B9A0 #C79BB0 #7E86B8 #3F5F9C"),
            // Plum
            new("#D8452E #F3DFB4 #7A4330 #5E3638 #BC8350 #8A5231 #2E7C80 #D8452E #EFE6D8 #2B2440",
                "#86688E #8A86B8 #664060 #241E42", "#6F7F6A #6E8560 #5A4560 #33304E", "#E0A9A0 #C088A8 #8A6AA0 #553F78"),
            // Brick
            new("#2F6B4F #F3DFB4 #2F5F49 #5A3A2A #B98A58 #7A4A34 #3D6FA8 #F3DFB4 #EFE6D8 #2F5F49",
                "#A0685C #7BA6A8 #7E463C #2B2030", "#7C8256 #8A6A48 #5E4438 #3B2C30", "#E3A98C #C97F6A #9C6470 #5A4A5E"),
            // Quiet
            new("#A65A52 #E6DDD0 #6E6478 #54474E #A58C76 #755A4B #56687C #A65A52 #EFE6D8 #3E3346",
                "#BDB3BC #A3AFBA #8E7684 #2E2E3E", "#8C918A #8A927F #675E6B #3A3A48", "#D9C3BA #BFAFB6 #9792A4 #6A6B80")
        };

        static int? _chosen;

        public readonly Color Awning, AwningOther, Post, Plank, Shelf, Counter, Twin, Bow, Scale, Sleeve;
        /// <summary>Morning, day, evening, night.</summary>
        public readonly Color[] Skies, Hills;
        /// <summary>The sky behind the main menu, from the horizon up.</summary>
        public readonly Color[] Dawn;

        Palette(string things, string skies, string hills, string dawn)
        {
            Color[] c = Read(things);
            (Awning, AwningOther, Post, Plank, Shelf, Counter, Twin, Bow, Scale, Sleeve) = (c[0], c[1], c[2], c[3], c[4], c[5], c[6], c[7], c[8], c[9]);
            (Skies, Hills, Dawn) = (Read(skies), Read(hills), Read(dawn));
        }

        public static event Action Changed;

        public static Palette Current => All[Chosen];

        static int Chosen => _chosen ??= Mathf.Clamp(PlayerPrefs.GetInt(Saved, 0), 0, All.Length - 1);

        /// <summary>Round and round.</summary>
        public static void Next()
        {
            _chosen = (Chosen + 1) % All.Length;
            PlayerPrefs.SetInt(Saved, Chosen);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        static Color[] Read(string hex) => hex.Split(' ').Select(h => ColorUtility.TryParseHtmlString(h, out Color c) ? c : Color.magenta).ToArray();

        // Play Mode may start without reloading the code, while static subscriptions remain.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => (_chosen, Changed) = (null, null);
    }
}
