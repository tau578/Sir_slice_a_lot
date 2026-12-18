using System;
using System.Linq;
using NUnit.Framework;
using SliceALot.Core;

namespace SliceALot.Tests
{
    public class BestGamesTests
    {
        static readonly DateTime Day = new(2026, 12, 18);

        [Test]
        public void KeepsTheFiveBestInOrder()
        {
            var best = new BestGames();
            foreach (int points in new[] { 300, 500, 100, 400, 200, 600 }) best.Add(points, Day, out _);
            Assert.That(best.Games.Select(g => g.points), Is.EqualTo(new[] { 600, 500, 400, 300, 200 }));
        }

        [Test]
        public void TellsThePlaceOfTheNewGame()
        {
            var best = new BestGames();
            foreach (int points in new[] { 500, 400, 300, 200 }) best.Add(points, Day, out _);
            Assert.That(best.Add(350, Day, out _), Is.EqualTo(2));
            Assert.That(best.Add(100, Day, out _), Is.EqualTo(-1));
            Assert.That(best.Games, Has.Count.EqualTo(5));
        }

        [Test]
        public void AmongEqualGamesTheOlderOneIsAbove()
        {
            var best = new BestGames();
            best.Add(400, Day, out _);
            Assert.That(best.Add(400, Day.AddDays(1), out bool record), Is.EqualTo(1));
            Assert.That(record, Is.False);
            Assert.That(best.Games[0].date, Is.EqualTo(Day));
        }

        [Test]
        public void TheFirstGameIsNotARecord()
        {
            var best = new BestGames();
            best.Add(400, Day, out bool first);
            best.Add(401, Day, out bool second);
            Assert.That(first, Is.False);
            Assert.That(second, Is.True);
        }

        [Test]
        public void ReadsWhatItWrote()
        {
            var best = new BestGames();
            best.Add(5099, Day, out _);
            best.Add(0, Day.AddYears(1), out _);
            Assert.That(BestGames.Read(best.Write()).Games, Is.EqualTo(best.Games));
        }

        [TestCase(null, 0)]
        [TestCase("", 0)]
        [TestCase("rubbish;5:", 0)]
        [TestCase("-5:20261218;400:20261341;300:20261218", 1)]
        public void SkipsWhatItCannotRead(string text, int games) => Assert.That(BestGames.Read(text).Games, Has.Count.EqualTo(games));
    }
}
