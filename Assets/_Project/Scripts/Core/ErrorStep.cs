namespace SliceALot.Core
{
    /// <summary>The steps of the customers' lines about the result: docs/art/verdicts.md.</summary>
    public static class ErrorStep
    {
        static readonly double[] Limits = { 0.01, 0.05, 0.1, 0.2, 0.3, 0.4, 0.5 };

        public static int Count => Limits.Length + 1;

        /// <summary>A lower limit belongs to its step: exactly 10% is already "10–20%".</summary>
        public static int Of(double error)
        {
            int step = 0;
            while (step < Limits.Length && error >= Limits[step]) step++;
            return step;
        }
    }
}
