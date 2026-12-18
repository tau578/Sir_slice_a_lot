using UnityEngine;

namespace SliceALot.TwinsMotion
{
    /// <summary>One held pose of a twin. Names and numbers are those of the mock-ups; angles are in radians.</summary>
    public struct TwinPose
    {
        /// <summary>Where the head of a standing twin is.</summary>
        public Vector2 At;
        /// <summary>Shift of the whole figure and its lean to the side.</summary>
        public float Dx, Dy, Lean;
        public Vector3 HeadShift;
        public float HeadPitch, HeadYaw, HeadRoll;
        /// <summary>Gaze: -1..1 to the right and up.</summary>
        public Vector2 Look;
        public float Eyes, Lid;
        public bool Blink;
        public float BrowTilt, BrowLeft, BrowRight;
        /// <summary>1 smile, -1 sad, 0 straight.</summary>
        public int Mood;
        /// <summary>A round open mouth and a wide grin; above zero they replace the mood.</summary>
        public float Gape, Grin;
        public bool Tongue;
        /// <summary>Where the hands rest on the counter.</summary>
        public Vector2 Rest;
        /// <summary>Hand and elbow, if the arm is not resting.</summary>
        public Arm? Left, Right;
        /// <summary>The finger of the right hand that is lifted, or -1.</summary>
        public int Finger;

        public struct Arm
        {
            public Vector3 Hand, Elbow;

            public Arm(Vector3 hand, Vector3 elbow) => (Hand, Elbow) = (hand, elbow);
            public Arm Mirrored => new(Flip(Hand), Flip(Elbow));
            static Vector3 Flip(Vector3 v) => new(-v.x, v.y, v.z);
        }

        /// <param name="side">-1 is the left twin, 1 is the right one.</param>
        /// <param name="middle">0 at the sides of the cheese, 1 in the middle behind the scale.</param>
        public static TwinPose Standing(int side, float middle) => new()
        {
            At = new Vector2(side * Mathf.Lerp(2.25f, 1.02f, middle), Mathf.Lerp(2.42f, 2.95f, middle)),
            Rest = new Vector2(Mathf.Lerp(0.62f, 0.45f, middle), Mathf.Lerp(-2.02f, -2.6f, middle)),
            Eyes = 1f,
            BrowTilt = -0.15f,
            Mood = 1,
            Finger = -1
        };

        /// <summary>The same pose for the other twin.</summary>
        public TwinPose Mirrored()
        {
            TwinPose m = this;
            m.At.x = -At.x;
            m.Dx = -Dx;
            m.Lean = -Lean;
            m.HeadShift.x = -HeadShift.x;
            m.HeadYaw = -HeadYaw;
            m.HeadRoll = -HeadRoll;
            m.Look.x = -Look.x;
            (m.BrowLeft, m.BrowRight) = (BrowRight, BrowLeft);
            (m.Left, m.Right) = (Right?.Mirrored, Left?.Mirrored);
            return m;
        }
    }
}
