using UnityEngine;

namespace SliceALot.TwinsMotion
{
    /// <summary>
    /// Helpers for poses. All motion was agreed in the mock-ups (docs/art/animation.md), so it is written in their units:
    /// x right, y up, z towards the viewer, frames at 12 per second. Place and Turn convert to Unity.
    /// </summary>
    public static class Film
    {
        public const float FramesPerSecond = 12f;

        public static Vector3 Place(Vector3 p) => new(p.x, p.y, -p.z);
        public static Quaternion Turn(Quaternion q) => new(-q.x, -q.y, q.z, q.w);

        public static void Put(Transform t, Vector3 position, Quaternion rotation) =>
            t.SetLocalPositionAndRotation(Place(position), Turn(rotation));

        /// <summary>Radians. Right-handed, like the mock-ups.</summary>
        public static Quaternion About(Vector3 axis, float angle)
        {
            float s = Mathf.Sin(angle / 2f);
            return new Quaternion(axis.x * s, axis.y * s, axis.z * s, Mathf.Cos(angle / 2f));
        }

        public static Quaternion Euler(float x, float y, float z) =>
            About(Vector3.up, y) * About(Vector3.right, x) * About(Vector3.forward, z);

        /// <summary>The rotation that takes the x axis to the first vector and the y axis towards the second.</summary>
        public static Quaternion Basis(Vector3 x, Vector3 y)
        {
            y.Normalize();
            Vector3 z = Vector3.Cross(x, y).normalized;
            x = Vector3.Cross(y, z);
            float t = x.x + y.y + z.z;
            if (t > 0f)
            {
                float s = Mathf.Sqrt(t + 1f) * 2f;
                return new Quaternion((y.z - z.y) / s, (z.x - x.z) / s, (x.y - y.x) / s, s / 4f);
            }
            if (x.x > y.y && x.x > z.z)
            {
                float s = Mathf.Sqrt(1f + x.x - y.y - z.z) * 2f;
                return new Quaternion(s / 4f, (y.x + x.y) / s, (z.x + x.z) / s, (y.z - z.y) / s);
            }
            if (y.y > z.z)
            {
                float s = Mathf.Sqrt(1f + y.y - x.x - z.z) * 2f;
                return new Quaternion((y.x + x.y) / s, s / 4f, (z.y + y.z) / s, (z.x - x.z) / s);
            }
            else
            {
                float s = Mathf.Sqrt(1f + z.z - x.x - y.y) * 2f;
                return new Quaternion((z.x + x.z) / s, (z.y + y.z) / s, s / 4f, (x.y - y.x) / s);
            }
        }

        /// <summary>A value between keys, straight from one to the next.</summary>
        public static float Key(float frame, params (float at, float value)[] keys) => Between(frame, keys, false);

        /// <summary>The same, but slow at every key: for swinging.</summary>
        public static float Swing(float frame, params (float at, float value)[] keys) => Between(frame, keys, true);

        /// <summary>Held poses: the last key that has been reached, nothing in between.</summary>
        public static float Hold(float frame, float first, params (float at, float value)[] keys)
        {
            foreach ((float at, float value) in keys)
                if (frame >= at) first = value;
            return first;
        }

        /// <summary>From 0 to 1 between two frames, without jerks.</summary>
        public static float Soft(float frame, float from, float to) =>
            (1f - Mathf.Cos(Mathf.Clamp01((frame - from) / (to - from)) * Mathf.PI)) / 2f;

        /// <summary>A damped spring. The step must be short, up to 1/200 s.</summary>
        public static void Spring(ref float value, ref float speed, float goal, float hertz, float damping, float dt)
        {
            float w = hertz * 2f * Mathf.PI;
            speed += ((goal - value) * w * w - 2f * damping * w * speed) * dt;
            value += speed * dt;
        }

        public static void Spring(ref Vector3 value, ref Vector3 speed, Vector3 goal, float hertz, float damping, float dt)
        {
            float w = hertz * 2f * Mathf.PI;
            speed += ((goal - value) * (w * w) - speed * (2f * damping * w)) * dt;
            value += speed * dt;
        }

        /// <summary>Every value becomes closer to its neighbours, several times over.</summary>
        public static float[] Smooth(float[] values, int passes)
        {
            int last = values.Length - 1;
            for (int pass = 0; pass < passes; pass++)
            {
                var next = new float[values.Length];
                for (int i = 0; i <= last; i++) next[i] = (values[Mathf.Max(0, i - 1)] + 2f * values[i] + values[Mathf.Min(last, i + 1)]) / 4f;
                values = next;
            }
            return values;
        }

        static float Between(float frame, (float at, float value)[] keys, bool soft)
        {
            if (frame <= keys[0].at) return keys[0].value;
            for (int i = 1; i < keys.Length; i++)
            {
                if (frame > keys[i].at) continue;
                float t = (frame - keys[i - 1].at) / (keys[i].at - keys[i - 1].at);
                return Mathf.Lerp(keys[i - 1].value, keys[i].value, soft ? (1f - Mathf.Cos(t * Mathf.PI)) / 2f : t);
            }
            return keys[^1].value;
        }
    }
}
