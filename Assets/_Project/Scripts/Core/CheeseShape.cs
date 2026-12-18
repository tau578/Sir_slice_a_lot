using System;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>Cheese shape settings. The values and their meaning are described in docs/design.md.</summary>
    [Serializable]
    public struct CheeseShape
    {
        [Range(2, 6)] public int subdivisions;
        [Tooltip("Height relative to width"), Range(0.4f, 1f)] public float flattening;
        [Tooltip("Wide bulges in random directions"), Range(0, 5)] public int lobes;
        [Tooltip("Height of the largest bulge relative to the radius"), Range(0f, 1.5f)] public float lobeHeight;
        [Tooltip("How much thinner one end is than the other"), Range(0f, 0.8f)] public float taper;
        [Tooltip("Large bumps"), Range(0f, 0.4f)] public float lumpiness;
        [Range(0, 12)] public int dents;
        [Range(0f, 0.5f)] public float dentDepth;
        [Tooltip("Total volume: the same for all shapes")] public float volume;

        public static CheeseShape Default => new()
        {
            subdivisions = 5,
            flattening = 0.75f,
            lobes = 3,
            lobeHeight = 1.1f,
            taper = 0.6f,
            lumpiness = 0.2f,
            dents = 5,
            dentDepth = 0.22f,
            volume = 4.2f
        };
    }
}
