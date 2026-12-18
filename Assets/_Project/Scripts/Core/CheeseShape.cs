using System;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>Настройки формы сыра. Значения и их смысл описаны в docs/design.md.</summary>
    [Serializable]
    public struct CheeseShape
    {
        [Range(2, 6)] public int subdivisions;
        [Tooltip("Высота относительно ширины"), Range(0.4f, 1f)] public float flattening;
        [Tooltip("Широкие выступы в случайные стороны"), Range(0, 5)] public int lobes;
        [Tooltip("Высота самого большого выступа относительно радиуса"), Range(0f, 1.5f)] public float lobeHeight;
        [Tooltip("Насколько один конец тоньше другого"), Range(0f, 0.8f)] public float taper;
        [Tooltip("Крупные бугры"), Range(0f, 0.4f)] public float lumpiness;
        [Range(0, 12)] public int dents;
        [Range(0f, 0.5f)] public float dentDepth;
        [Tooltip("Общий объём: у всех форм одинаковый")] public float volume;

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
