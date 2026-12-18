using System;

namespace SliceALot.Core
{
    /// <summary>The needle of a kitchen scale. The mark at the top of the dial is the share its customer is owed.</summary>
    public static class Dial
    {
        // The needle never gets here, so a bigger mistake always shows as a bigger angle.
        const double LimitAngle = 150;
        // A mistake of this share turns the needle halfway to the limit.
        const double HalfwayError = 0.15;

        /// <summary>
        /// Degrees from the mark: negative is to the left (too little), positive is to the right (too much).
        /// Shares are from 0 to 1. Small mistakes are exaggerated: one percentage point gives about 9 degrees.
        /// </summary>
        public static double Angle(double share, double fair)
        {
            double error = share - fair;
            return LimitAngle * error / (Math.Abs(error) + HalfwayError);
        }
    }
}
