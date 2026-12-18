using System;

namespace SliceALot.Core
{
    /// <summary>The points for one order: every 5 percentage points of error halve them. See docs/art/leaderboard.md.</summary>
    public static class Points
    {
        public const int Most = 1000;
        const double Halving = 0.05;

        /// <param name="error">The exact one from FairShare, not the rounded one on the screen.</param>
        public static int Of(double error) => (int)Math.Round(Most * Math.Pow(0.5, Math.Max(0, error) / Halving), MidpointRounding.AwayFromZero);
    }
}
