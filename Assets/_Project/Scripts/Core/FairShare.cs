using System;
using System.Collections.Generic;

namespace SliceALot.Core
{
    public static class FairShare
    {
        /// <summary>
        /// What part of the cheese went to the wrong person: E = 1 − Σ min(share, goal).
        /// Extra pieces are crumbs that nobody gets.
        /// </summary>
        public static double Error(IReadOnlyList<double> volumes, IReadOnlyList<double> targets)
        {
            double total = Sum(volumes), targetTotal = Sum(targets);
            if (total <= 0 || targetTotal <= 0) throw new ArgumentException("The sum of the shares must be greater than zero");

            int[] given = Assign(volumes, targets);
            double matched = 0;
            for (int i = 0; i < given.Length; i++)
                if (given[i] >= 0) matched += Math.Min(volumes[given[i]] / total, targets[i] / targetTotal);
            return Math.Max(0, 1 - matched);
        }

        /// <summary>
        /// The number the player sees. What one person is missing somebody else has too much of, and both count: 60:40 instead of
        /// halves is 80%, not 90%. From an error of a half on it is zero.
        /// </summary>
        public static double Accuracy(double error) => Math.Clamp(1 - 2 * error, 0, 1);

        /// <summary>
        /// The number of the piece each person gets: the largest goes to whoever is owed most.
        /// If there are not enough pieces, somebody leaves empty-handed and gets -1.
        /// </summary>
        public static int[] Assign(IReadOnlyList<double> volumes, IReadOnlyList<double> targets)
        {
            int[] pieces = Descending(volumes), people = Descending(targets);
            var given = new int[people.Length];
            for (int i = 0; i < people.Length; i++) given[people[i]] = i < pieces.Length ? pieces[i] : -1;
            return given;
        }

        /// <summary>People owed the same get their pieces in the order of the pieces: from left to right if they are numbered so.</summary>
        public static void SortEqualShares(int[] given, IReadOnlyList<double> targets)
        {
            for (int i = 0; i < given.Length; i++)
                for (int j = i + 1; j < given.Length; j++)
                    if (targets[i] == targets[j] && given[j] >= 0 && given[j] < given[i])
                        (given[i], given[j]) = (given[j], given[i]);
        }

        static double Sum(IReadOnlyList<double> values)
        {
            double sum = 0;
            foreach (double value in values) sum += value;
            return sum;
        }

        /// <summary>Indices from the largest value to the smallest; equal values keep their order.</summary>
        static int[] Descending(IReadOnlyList<double> values)
        {
            var order = new int[values.Count];
            for (int i = 0; i < order.Length; i++) order[i] = i;
            Array.Sort(order, (a, b) => values[a] != values[b] ? values[b].CompareTo(values[a]) : a.CompareTo(b));
            return order;
        }
    }
}
