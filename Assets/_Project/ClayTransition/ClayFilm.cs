using UnityEngine;

namespace SliceALot.ClayTransition
{
    /// <summary>Отснятый переход: каждый кадр — отдельно слепленная модель, как в кукольной съёмке.</summary>
    [PreferBinarySerialization]
    public sealed class ClayFilm : ScriptableObject
    {
        public float framesPerSecond = 12f;
        public Mesh stall;
        public Mesh cheese;
        [Tooltip("Одинаковые кадры ссылаются на одну и ту же модель")] public Mesh[] frames;

        public float Duration => frames == null ? 0f : frames.Length / framesPerSecond;
    }
}
