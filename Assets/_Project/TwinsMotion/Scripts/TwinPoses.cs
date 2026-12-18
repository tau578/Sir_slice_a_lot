using UnityEngine;

namespace SliceALot.TwinsMotion
{
    /// <summary>What went wrong, if anything. The limits are a proposal: nobody has agreed on them.</summary>
    enum Verdict { Even, Slight, Big }

    /// <summary>The approved poses of order 1, frame by frame. See docs/art/animation.md for the tables.</summary>
    static class TwinPoses
    {
        /// <summary>A loop of 72 frames. The twins are three frames apart, so they never move in step.</summary>
        public static TwinPose Waiting(int side, int frame)
        {
            int f = (frame + (side > 0 ? 3 : 0)) % 72;
            TwinPose p = TwinPose.Standing(side, 0f);
            float breath = f % 12 < 6 ? 0f : 0.022f;
            p.HeadShift = new Vector3(0f, breath, 0f);
            if (side < 0)
            {
                bool drums = f is >= 8 and < 30;
                float tall = Film.Hold(f, 0f, (38, -0.08f), (40, 0.2f), (41, 0.3f), (52, 0.12f), (53, -0.04f), (54, 0f));
                p.Look = drums ? new(-0.3f, 0.85f) : f is >= 40 and < 52 ? new(0.9f, -0.75f) : new(0.75f, -0.3f);
                p.Dy = tall;
                p.HeadYaw = drums ? -0.12f : 0f;
                p.HeadRoll = drums ? 0.09f : 0f;
                p.HeadPitch = f is >= 41 and < 52 ? 0.15f : 0f;
                p.BrowTilt = drums ? 0.05f : -0.2f;
                p.Mood = drums ? 0 : 1;
                p.Blink = f is 34 or 35 or 62 or 63;
                p.Finger = drums && f % 4 < 3 ? f % 4 : -1;
                if (tall > 0.1f)
                    (p.Left, p.Right) = Both(s => new(new(s * 0.62f, -2.02f - tall, 0.86f), new(s * 0.95f, -1.8f - tall * 0.5f, 0.3f)));
                return p;
            }
            float nose = Film.Hold(f, 0f, (14, 0.14f), (15, 0.34f), (16, 0.46f), (30, 0.25f), (31, 0.08f), (32, 0f));
            bool rubs = f is >= 44 and < 62;
            p.Look = f is >= 34 and < 44 ? new(0f, -0.1f) : new(-0.8f, -0.25f);
            p.Dx = -nose;
            p.Lean = nose * 0.42f;
            p.HeadShift = new Vector3(0f, breath, nose * 0.3f);
            p.HeadPitch = nose > 0.4f && f % 6 < 3 ? -0.07f : 0f;
            p.Blink = f is >= 20 and < 28 or 65 or 66;
            p.BrowTilt = -0.35f;
            p.Tongue = f is >= 36 and < 42;
            p.Eyes = rubs ? 1.12f : 1f;
            if (rubs)
                (p.Left, p.Right) = Both(s => new(new(s * 0.1f, -1.55f + s * (f % 4 < 2 ? 0.07f : -0.07f), 0.98f), new(s * 0.95f, -1.6f, 0.45f)));
            return p;
        }

        /// <summary>The gaze of a twin at the side to a point in the scene, in mock-up units.</summary>
        static Vector2 GazeTo(int side, Vector2 point) => new(
            Mathf.Clamp((point.x - side * 2.25f) * 0.36f, -0.9f, 0.9f),
            Mathf.Clamp((point.y - 2.5f) * 0.6f, -0.9f, 0.85f));

        public static TwinPose WatchKnife(int side, Vector2 knife)
        {
            TwinPose p = TwinPose.Standing(side, 0f);
            p.Look = GazeTo(side, knife);
            p.HeadYaw = -side * 0.12f;
            p.HeadPitch = -p.Look.y * 0.12f;
            p.BrowTilt = -0.35f;
            p.Eyes = 1.08f;
            p.Mood = 0;
            return p;
        }

        public static TwinPose Strain(int side, Vector2 knife, int frame)
        {
            TwinPose p = TwinPose.Standing(side, 0f);
            p.Look = GazeTo(side, knife);
            p.HeadYaw = -side * 0.16f;
            p.Dx = side * 0.06f * (1f + frame % 2 * 0.35f);
            p.Lean = -side * 0.07f;
            p.BrowTilt = -0.55f;
            p.BrowLeft = p.BrowRight = 0.08f;
            p.Eyes = 1.24f;
            p.Mood = -1;
            return p;
        }

        /// <summary>The knife is out: both gape.</summary>
        public static TwinPose Gape(int side)
        {
            TwinPose p = TwinPose.Standing(side, 0f);
            p.Look = new(-side * 0.6f, -0.5f);
            p.Dx = side * 0.14f;
            p.Dy = 0.05f;
            p.Lean = -side * 0.11f;
            p.BrowTilt = -0.5f;
            p.BrowLeft = p.BrowRight = 0.12f;
            p.Eyes = 1.3f;
            p.Gape = 1.1f;
            return p;
        }

        /// <summary>The button was released inside the cheese: the twins breathe out.</summary>
        public static TwinPose Relief(int side, int frame)
        {
            TwinPose p = TwinPose.Standing(side, 0f);
            p.Look = frame < 9 ? new(-side * 0.75f, -0.3f) : new(-side * 0.95f, 0.05f);
            p.HeadYaw = frame < 9 ? 0f : -side * 0.2f;
            p.Eyes = frame < 9 ? 1.15f : 1f;
            p.BrowTilt = frame < 9 ? -0.4f : -0.2f;
            p.Mood = 0;
            return p;
        }

        /// <summary>Small steps to the middle or back.</summary>
        /// <param name="middle">How much of the way is done, 0..1.</param>
        public static TwinPose Stroll(int side, float middle, int frame)
        {
            TwinPose p = TwinPose.Standing(side, middle);
            bool walks = middle is > 0f and < 1f;
            p.Dy = walks ? 0.07f * Mathf.Abs(Mathf.Sin(middle * 4f * Mathf.PI)) : 0f;
            p.Lean = walks ? side * 0.05f * (Mathf.FloorToInt(middle * 4f) % 2 == 1 ? 1f : -1f) : 0f;
            p.Look = frame < 8 ? new(-side * 0.5f, -0.35f) : frame < 19 ? new(-side * 0.55f, -0.5f) : new(side * 0.3f, -0.45f);
            p.HeadYaw = frame < 19 ? -side * 0.1f : side * 0.06f;
            p.Mood = frame < 8 ? 0 : 1;
            p.BrowTilt = -0.22f;
            p.Eyes = 1.08f;
            p.Blink = frame is 9 or 10;
            return p;
        }

        /// <summary>The scale swings: the heads follow the lower pan; from frame 34 both lean in and stare.</summary>
        /// <param name="tilt">Tilt of the beam in radians, to the right if positive.</param>
        public static TwinPose FollowScale(int side, int frame, float tilt)
        {
            TwinPose p = TwinPose.Standing(side, 1f);
            p.Mood = 0;
            if (frame >= 34)
            {
                bool gulps = frame is 40 or 41;
                p.Look = new(-side * 0.25f, -0.95f);
                p.Dx = -side * 0.06f;
                p.Lean = side * 0.06f;
                p.HeadShift = new Vector3(0f, gulps ? 0.05f : -0.04f, 0.12f);
                p.HeadPitch = 0.16f;
                p.Eyes = 1.15f;
                p.BrowTilt = -0.2f;
                p.BrowLeft = p.BrowRight = 0.07f;
                return p;
            }
            float s = Mathf.Clamp(tilt * 9f, -1f, 1f);
            p.Look = new(s * 0.75f, -0.55f - 0.2f * Mathf.Abs(s));
            p.HeadYaw = s * 0.24f;
            p.HeadPitch = 0.08f;
            p.HeadShift = new Vector3(s * 0.04f, 0f, 0f);
            p.Eyes = 1.1f;
            p.BrowTilt = -0.2f;
            return p;
        }

        /// <summary>The scale has stopped, half a second of silence.</summary>
        public static TwinPose Still(int side)
        {
            TwinPose p = TwinPose.Standing(side, 1f);
            p.Look = new(-side * 0.5f, -0.8f);
            p.Eyes = 1.1f;
            p.BrowTilt = -0.35f;
            p.Mood = 0;
            return p;
        }

        /// <param name="frame">Frames 0-5 are the silence.</param>
        /// <param name="lessOnTheLeft">The mock-ups give the smaller piece to the left twin; otherwise everything is mirrored.</param>
        public static TwinPose React(int side, int frame, Verdict verdict, bool lessOnTheLeft)
        {
            if (frame < 6) return Still(side);
            if (verdict == Verdict.Even) return Nod(side, frame);
            int role = lessOnTheLeft ? side : -side;
            TwinPose p = verdict == Verdict.Slight ? role < 0 ? Reach(frame) : Cover(frame) : role < 0 ? Despair(frame) : Laugh(frame);
            return lessOnTheLeft ? p : p.Mirrored();
        }

        static TwinPose Nod(int side, int f)
        {
            TwinPose p = TwinPose.Standing(side, 1f);
            float nod = Film.Hold(f, 0f, (16, -0.07f), (18, 0.02f), (20, -0.07f), (22, 0f));
            p.Look = f < 9 ? new(0f, -0.1f) : f < 27 ? new(-side * 0.95f, 0f) : new(side * 0.4f, -0.85f);
            p.HeadYaw = f is >= 9 and < 27 ? -side * 0.32f : 0f;
            p.HeadShift = new Vector3(0f, nod, 0f);
            p.HeadPitch = nod < 0f ? 0.16f : 0f;
            p.Mood = f < 11 ? 0 : 1;
            p.BrowTilt = f < 11 ? -0.5f : -0.2f;
            p.Eyes = f < 9 ? 1.2f : 1f;
            p.BrowLeft = p.BrowRight = f < 9 ? 0.07f : 0f;
            p.Blink = f is 24 or 25;
            return p;
        }

        // Has a little less: reaches for the other piece, twice.
        static TwinPose Reach(int f)
        {
            TwinPose p = TwinPose.Standing(-1, 1f);
            float lean = Film.Hold(f, 0f, (10, 0.25f), (11, 0.55f), (12, 0.8f), (17, 0.45f), (18, 0.2f), (22, 0.5f), (23, 0.75f), (27, 0.3f), (28, 0.05f));
            p.Dx = lean;
            p.Lean = -lean * 0.28f;
            p.Look = f < 7 ? new(0f, 0f) : f < 29 ? new(0.95f, -0.6f) : new(0.1f, 0f);
            p.HeadYaw = lean * 0.3f;
            p.Mood = f < 8 ? 0 : -1;
            p.BrowTilt = f is < 8 or >= 29 ? -0.3f : 0.4f;
            p.Lid = f is >= 12 and < 17 ? 0.35f : 0f;
            p.Eyes = 1.1f;
            if (lean > 0.4f) p.Right = new(new(1.35f + 0.1f * (f % 2), -0.95f, 1.5f), new(1f, -1.15f, 0.8f));
            return p;
        }

        // Has a little more: covers the piece with both hands and slaps.
        static TwinPose Cover(int f)
        {
            TwinPose p = TwinPose.Standing(1, 1f);
            bool covers = f >= 12;
            p.Dx = covers ? 0.28f : 0f;
            p.Dy = covers ? -0.12f : 0f;
            p.Lean = covers ? -0.16f : 0f;
            p.Look = f < 8 ? new(0.5f, -0.85f) : new(-0.95f, -0.1f);
            p.HeadYaw = covers ? -0.3f : 0f;
            p.Mood = f < 8 ? 0 : f < 14 ? 1 : -1;
            p.BrowTilt = f >= 13 ? 0.4f : -0.3f;
            p.Eyes = covers ? 1.12f : 1f;
            if (f < 13) return p;
            float slap = f is >= 23 and < 27 ? 0.08f : 0f;
            p.Left = new(new(0.55f, -1.1f + slap, 1.65f), new(0.2f, -1.25f, 0.8f));
            p.Right = new(new(1.25f, -1.1f + slap, 1.65f), new(1.3f, -1.25f, 0.8f));
            return p;
        }

        // Has much less: clutches at the head, sinks behind the counter and comes up glaring.
        static TwinPose Despair(int f)
        {
            TwinPose p = TwinPose.Standing(-1, 1f);
            p.Dy = Film.Hold(f, 0f, (6, 0.1f), (11, -0.35f), (12, -0.85f), (13, -1.3f), (14, -1.42f), (15, -1.36f), (23, -1.1f), (25, -0.8f), (27, -0.5f), (29, -0.3f));
            p.Look = f < 11 ? new(-0.4f, -0.8f) : f < 15 ? new(0f, 0.8f) : new(0.95f, f < 23 ? 0.5f : 0.1f);
            p.Eyes = f < 11 ? 1.3f : 1.12f;
            p.Gape = f < 14 ? 1.5f : 0f;
            p.Mood = -1;
            p.BrowTilt = f < 14 ? -0.55f : 0.55f;
            p.BrowLeft = p.BrowRight = f < 14 ? 0.08f : 0f;
            p.Lid = f >= 23 ? 0.32f : 0f;
            p.HeadYaw = f >= 15 ? 0.28f : 0f;
            if (f < 14) (p.Left, p.Right) = Both(s => new(new(s * 0.62f, 0.12f, 0.25f), new(s * 1.15f, -0.45f, 0.1f)));
            return p;
        }

        // Has much more: laughs to the end.
        static TwinPose Laugh(int f)
        {
            TwinPose p = TwinPose.Standing(1, 1f);
            bool laughs = f >= 10, up = f % 4 < 2;
            p.Dy = laughs && up ? 0.1f : 0f;
            p.Lean = laughs ? -0.1f : 0f;
            p.Look = f < 8 ? new(0.5f, -0.85f) : new(-0.9f, -0.2f);
            p.HeadPitch = laughs ? -0.16f : 0f;
            p.HeadYaw = laughs ? -0.2f : 0f;
            p.Mood = f < 8 ? 0 : 1;
            p.Grin = laughs ? up ? 1.15f : 0.8f : 0f;
            p.BrowTilt = -0.45f;
            p.BrowLeft = p.BrowRight = 0.05f;
            p.Blink = f is >= 12 and < 30 && f % 12 > 3;
            if (laughs) p.Left = new(new(-0.35f, -1.35f, 0.75f), new(-0.95f, -1.45f, 0.4f));
            return p;
        }

        static (TwinPose.Arm, TwinPose.Arm) Both(System.Func<int, TwinPose.Arm> arm) => (arm(-1), arm(1));
    }
}
