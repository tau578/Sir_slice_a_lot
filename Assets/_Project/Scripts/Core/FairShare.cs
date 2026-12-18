using System;
using System.Collections.Generic;

namespace SliceALot.Core
{
    public static class FairShare
    {
        /// <summary>
        /// What part of the cheese went to the wrong person: E = 1 − Σ min(share, goal).
        /// The largest piece goes to whoever is owed more. Extra pieces are crumbs that nobody gets;
        /// if there are not enough pieces, somebody leaves empty-handed.
        /// </summary>
        public static double Error(IReadOnlyList<double> volumes, IReadOnlyList<double> targets)
        {
            double total = 0, targetTotal = 0;
            foreach (double v in volumes) total += v;
            foreach (double t in targets) targetTotal += t;
            if (total <= 0 || targetTotal <= 0) throw new ArgumentException("The sum of the shares must be greater than zero");

            double[] pieces = Descending(volumes);
            double[] goals = Descending(targets);
            double matched = 0;
            for (int i = 0; i < Math.Min(pieces.Length, goals.Length); i++)
                matched += Math.Min(pieces[i] / total, goals[i] / targetTotal);
            return Math.Max(0, 1 - matched);
        }

        static double[] Descending(IReadOnlyList<double> values)
        {
            var sorted = new double[values.Count];
            for (int i = 0; i < sorted.Length; i++) sorted[i] = values[i];
            Array.Sort(sorted);
            Array.Reverse(sorted);
            return sorted;
        }
    }
}
