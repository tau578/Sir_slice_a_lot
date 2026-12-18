using UnityEngine;

namespace SliceALot.Game
{
    /// <summary>A damped swing towards a target angle, the same for the beam of the pans and the needles. In degrees.</summary>
    struct Swing
    {
        public float Angle, Velocity, Target;

        public void Advance(float time, float frequency, float damping)
        {
            // A small fixed step: the spring does not blow up after a frame drop.
            time = Mathf.Min(time, 0.1f);
            while (time > 0f)
            {
                float step = Mathf.Min(time, 1f / 120f);
                Velocity += (frequency * frequency * (Target - Angle) - 2f * damping * frequency * Velocity) * step;
                Angle += Velocity * step;
                time -= step;
            }
        }
    }
}
