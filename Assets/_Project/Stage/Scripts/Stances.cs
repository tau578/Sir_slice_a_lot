using SliceALot.TwinsMotion;
using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>What a customer does with the hands when they do not reach the counter.</summary>
    public enum Stance { OnTheBelly, HandsOnHips, ArmsCrossed }

    /// <summary>
    /// The poses of those who stand in the back row. The outer arm is the one away from the item: nobody in front hides it.
    /// </summary>
    public static class Stances
    {
        /// <summary>The twins' loop of 72 frames, but nothing in it leans on the counter.</summary>
        public static TwinPose Waiting(Stance stance, int side, int frame)
        {
            TwinPose p = TwinPoses.Waiting(side, frame);
            if (stance == Stance.OnTheBelly) return p;
            int f = (frame + (side > 0 ? 3 : 0)) % 72;
            (p.Left, p.Right, p.Finger, p.Eyes) = (null, null, -1, 1f);
            bool beat = f % 4 < 2;
            TwinPose.Arm? busy = null;
            if (stance == Stance.HandsOnHips && f is >= 8 and < 30)
                // Twirls the end of the moustache.
                busy = new(new(side * (beat ? 0.4f : 0.48f), beat ? -0.46f : -0.38f, 0.54f), new(side * 1.15f, -1.05f, 0.5f));
            if (stance == Stance.ArmsCrossed && f is >= 44 and < 60)
            {
                // Touches the hat and nods.
                busy = new(new(side * 0.74f, 0.42f, 0.22f), new(side * 1.3f, -0.45f, 0.15f));
                p.HeadPitch = f is >= 48 and < 55 ? 0.16f : 0f;
                p.Blink = f is >= 49 and < 54;
                p.Look = new(-side * 0.5f, -0.1f);
            }
            if (side < 0) p.Left = busy;
            else p.Right = busy;
            return p;
        }

        /// <summary>Where an arm is when it has nothing to do.</summary>
        /// <param name="arm">-1 is the left one, 1 is the right one.</param>
        public static TwinPose.Arm Idle(Stance stance, int side, int arm) => stance switch
        {
            Stance.HandsOnHips => new(new(arm * 0.72f, -1.92f, 0.2f), new(arm * 1.32f, -1.55f, 0.02f)),
            // The outer arm lies on top, its hand on the other sleeve; the hand of the inner one is tucked under it.
            Stance.ArmsCrossed => arm == side
                ? new(new(-arm * 0.5f, -1.36f, 0.62f), new(arm * 0.86f, -1.62f, 0.5f))
                : new(new(-arm * 0.45f, -1.56f, 0.42f), new(arm * 0.88f, -1.6f, 0.36f)),
            _ => new(new(arm * 0.3f, -1.42f, 0.72f), new(arm * 0.98f, -1.5f, 0.3f))
        };
    }
}
