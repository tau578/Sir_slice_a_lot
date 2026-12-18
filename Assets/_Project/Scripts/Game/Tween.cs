using System;
using System.Collections;
using UnityEngine;

namespace SliceALot.Game
{
    static class Tween
    {
        /// <summary>Calls apply every frame with a smooth value from 0 to 1.</summary>
        public static IEnumerator Run(float duration, Action<float> apply)
        {
            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                apply(Mathf.SmoothStep(0f, 1f, time / duration));
                yield return null;
            }
            apply(1f);
        }
    }
}
