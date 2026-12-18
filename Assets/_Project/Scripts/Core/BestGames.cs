using System;
using System.Collections.Generic;
using System.Globalization;

namespace SliceALot.Core
{
    /// <summary>The player's five best finished games, the best first. Written to one line of text and read back from it.</summary>
    public sealed class BestGames
    {
        public const int Places = 5;
        const string DateFormat = "yyyyMMdd";

        readonly List<(int points, DateTime date)> _games = new();

        public IReadOnlyList<(int points, DateTime date)> Games => _games;

        /// <summary>Returns the place from 0 to 4, or -1 if five games are better. Among equal games the older one stays above.</summary>
        /// <param name="record">Better than everything before. The first game has nothing to beat.</param>
        public int Add(int points, DateTime date, out bool record)
        {
            record = _games.Count > 0 && points > _games[0].points;
            int place = _games.FindIndex(g => g.points < points);
            if (place < 0) place = _games.Count;
            if (place >= Places) return -1;
            _games.Insert(place, (points, date.Date));
            if (_games.Count > Places) _games.RemoveAt(Places);
            return place;
        }

        public string Write() => string.Join(";", _games.ConvertAll(g =>
            g.points.ToString(CultureInfo.InvariantCulture) + ":" + g.date.ToString(DateFormat, CultureInfo.InvariantCulture)));

        /// <summary>Anything that cannot be read is skipped: the text lives in the browser, and the player can change it.</summary>
        public static BestGames Read(string text)
        {
            var best = new BestGames();
            foreach (string game in (text ?? "").Split(';'))
            {
                string[] parts = game.Split(':');
                if (parts.Length == 2 && int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out int points)
                    && DateTime.TryParseExact(parts[1], DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    best.Add(points, date, out _);
            }
            return best;
        }
    }
}
