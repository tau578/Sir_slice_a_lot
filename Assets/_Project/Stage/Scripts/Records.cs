using System;
using SliceALot.Core;
using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>The player's best games, kept in this browser only.</summary>
    public static class Records
    {
        const string Saved = "games";

        public static BestGames Best => BestGames.Read(PlayerPrefs.GetString(Saved, ""));

        /// <summary>Returns the list with the new game in it and its place, or -1 if it is not among the best.</summary>
        public static (BestGames best, int place, bool record) Add(int points)
        {
            BestGames best = Best;
            int place = best.Add(points, DateTime.Now, out bool record);
            PlayerPrefs.SetString(Saved, best.Write());
            PlayerPrefs.Save();
            return (best, place, record);
        }
    }
}
