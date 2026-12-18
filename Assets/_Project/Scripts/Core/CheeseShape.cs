using System;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// Cheese shape settings: how far one cheese may differ from another. The values and their meaning are
    /// described in docs/design.md. Lengths are relative to the radius of the wheel before it is scaled to the volume.
    /// </summary>
    [Serializable]
    public struct CheeseShape
    {
        [Tooltip("Size of a mesh detail in the finished cheese"), Range(0.04f, 0.12f)] public float cell;
        [Tooltip("Height relative to width"), Range(0.2f, 1f)] public float flattening;
        [Tooltip("How far the outline is from a circle"), Range(0f, 0.3f)] public float unevenness;
        [Tooltip("How much thicker one side is than the other"), Range(0f, 0.8f)] public float slope;
        [Tooltip("Swellings of the top and the bottom"), Range(0f, 0.3f)] public float swelling;
        [Tooltip("Sides sliced off with a knife; 0 is a whole wheel"), Range(0, 3)] public int sides;
        [Tooltip("The closest a sliced side comes to the middle"), Range(0.1f, 1f)] public float nearestSide;
        [Range(0.1f, 1f)] public float farthestSide;
        [Tooltip("Round holes; all of them open to the outside"), Range(0, 60)] public int eyes;
        [Range(0.06f, 0.4f)] public float smallestEye;
        [Range(0.06f, 0.4f)] public float largestEye;
        [Tooltip("Total volume: the same for all shapes")] public float volume;

        public static CheeseShape Default => new()
        {
            cell = 0.055f,
            flattening = 0.4f,
            unevenness = 0.1f,
            slope = 0.7f,
            swelling = 0.12f,
            sides = 2,
            nearestSide = 0.2f,
            farthestSide = 0.6f,
            eyes = 30,
            smallestEye = 0.09f,
            largestEye = 0.24f,
            volume = 4.2f
        };

        /// <summary>An almost even wheel for the first order.</summary>
        public static CheeseShape Even => new()
        {
            cell = 0.055f,
            flattening = 0.42f,
            unevenness = 0.02f,
            slope = 0.05f,
            swelling = 0.04f,
            eyes = 26,
            smallestEye = 0.09f,
            largestEye = 0.2f,
            volume = 4.2f
        };
    }
}
