using System;
using System.Collections.Generic;
using System.Globalization;
using SliceALot.Core;
using UnityEngine;

namespace SliceALot.Game
{
    /// <summary>All the game's texts in two languages. The choice is remembered in the browser.</summary>
    public static class Texts
    {
        const string SavedLanguage = "language";

        static readonly Dictionary<string, (string ru, string en)> Table = new()
        {
            ["task"] = ("Разрежьте пополам", "Cut it in half"),
            ["hint"] = ("Проведите ножом через весь сыр, от края до края: прямо или по кривой. Правой кнопкой поворачивайте.",
                        "Swipe the knife all the way across the cheese, straight or curved. Hold the right button to turn it."),
            ["error"] = ("Не тому досталось {0}", "{0} went to the wrong one"),
            ["again"] = ("Ещё раз", "Again"),
            ["language"] = ("English", "Русский"),

            ["number"] = ("Заказ {0} из {1}", "Order {0} of {1}"),
            ["epilogue"] = ("Эпилог", "Epilogue"),
            ["cuts"] = ("Осталось разрезов: {0}", "Cuts left: {0}"),
            ["cutsAndPieces"] = ("Осталось разрезов: {0}. Кусков: {1}, нужно: {2}", "Cuts left: {0}. Pieces: {1}, needed: {2}"),
            ["fewPieces"] = ("Кусков не хватает: {1} из {2}. Режьте ещё, крошки не в счёт",
                             "Not enough pieces: {1} of {2}. Keep cutting, crumbs do not count"),
            ["swipe"] = ("Левая кнопка: провести ножом от края до края. Правая: повернуть.",
                         "Left button: swipe the knife from edge to edge. Right button: turn."),
            ["fair"] = ("положено {0}", "owed {0}"),
            ["next"] = ("Дальше", "Next"),
            ["summary"] = ("Сколько досталось не тому", "How much went to the wrong one"),
            ["crumbs"] = ("Крошки", "Crumbs"),

            // The test scene of the agreed motion. The lines are approved in docs/art/ui.md.
            ["twins.task"] = ("Двоим поровну", "Equal shares for two"),
            ["dragon2.task"] = ("Каждой голове поровну", "The same for each head"),
            ["musketeers.task"] = ("Один на всех. Поровну.", "One for all. Equal shares."),
            ["lion.task"] = ("Льву вдвое больше", "Twice as much for the lion"),
            ["couple.task"] = ("Одеяло. Пополам.", "The blanket. In half."),
            ["dragon3.task"] = ("Теперь нас трое", "There are three of us now"),
            // Too long for one line: the small part stands below.
            ["round.task"] = ("Порежьте меня на четверых.", "Make four of me."),
            ["round.below"] = ("Три разреза, четыре куска", "Three cuts, four pieces"),
            ["robbers.task"] = ("На троих, пожалуйста.", "Three ways, please."),
            ["robbers.below"] = ("И без лишних вопросов.", "And no questions asked."),
            ["kings.task"] = ("Остров. На шестерых.", "The island. Six ways."),
            ["moon.task"] = ("Луну. Сколько не жалко.", "The Moon. Help yourself."),

            // What the customers say before their item falls, docs/story.md. Orders 2 to 4 have no such line.
            ["twins.intro"] = ("Нам сыра.", "Some cheese, please."),
            ["couple.intro"] = ("Мы не за сыром.", "We're not here for cheese."),
            ["couple.introBelow"] = ("Говорят, вы делите что угодно.", "We hear you can divide anything."),
            ["dragon3.intro"] = ("Это снова мы.", "It's us again."),
            ["round.intro"] = ("Мне скучно.", "I'm bored."),
            ["robbers.intro"] = ("Мы тоже не за сыром.", "We're not here for cheese either."),
            ["kings.intro"] = ("О вас говорят при дворе.", "They speak of you at court."),
            ["kings.introBelow"] = ("При всех шести.", "At all six."),
            ["moon.intro"] = ("А правда, что Луна", "Is it true the Moon"),
            ["moon.introBelow"] = ("тоже сделана из сыра?", "is made of cheese too?"),

            ["notEnough"] = ("Не всем хватило", "Not enough for everyone"),
            ["piecesOf"] = ("{0} {1} из {2}", "{0} {1} of {2}"),
            ["hint.cut"] = ("Режьте", "Cut"),
            ["hint.turn"] = ("Вращайте", "Turn"),
            ["exact"] = ("точно", "fair"),
            ["nextPlease"] = ("Следующие", "Next, please"),

            // The main menu, the receipt and the Wall of Fame: docs/art/main-menu.md and docs/art/leaderboard.md.
            ["title"] = ("Поровну", "Fair Share"),
            ["menu.start"] = ("Режьте, чтобы начать", "Slice to start"),
            ["fame"] = ("Доска почёта", "Wall of Fame"),
            ["fame.empty"] = ("Сыр ещё цел", "The cheese is still whole"),
            ["back"] = ("Назад", "Back"),
            ["toMenu"] = ("Главное меню", "Main menu"),
            ["points"] = ("очки", "points"),
            ["free"] = ("даром", "free"),
            ["total"] = ("Итого", "Total"),
            ["most"] = ("из {0}", "of {0}"),
            ["bye"] = ("Луна возврату не подлежит", "No refunds on the Moon"),
            ["record"] = ("Рекорд", "Record"),
            ["credits.author"] = ("Автор: Сергей Воронов", "Made by Sergei Voronov"),
            ["credits.font"] = ("Шрифт: Rubik", "Typeface: Rubik"),
            ["twins.line"] = ("Близнецы", "Twins"),
            ["dragon2.line"] = ("Дракон", "Dragon"),
            ["musketeers.line"] = ("Мушкетёры", "Musketeers"),
            ["lion.line"] = ("Лев и мышь", "Lion and mouse"),
            ["couple.line"] = ("Муж и жена", "Married couple"),
            ["dragon3.line"] = ("Снова дракон", "Dragon again"),
            ["round.line"] = ("Круглый", "The round one"),
            ["robbers.line"] = ("Грабители", "Robbers"),
            ["kings.line"] = ("Короли", "Kings"),
            ["moon.line"] = ("Луна", "The Moon"),

            ["twins.who"] = ("Близнецы", "Twins"),
            ["twins.ask"] = ("Сыр пополам, обоим поровну", "The cheese in half, the same for both"),
            ["dragon2.who"] = ("Дракон с двумя головами", "A dragon with two heads"),
            ["dragon2.ask"] = ("Сыр пополам, каждой голове поровну", "The cheese in half, the same for each head"),
            ["musketeers.who"] = ("Четыре мушкетёра", "Four musketeers"),
            ["musketeers.ask"] = ("Сыр на четыре равные части", "The cheese in four equal parts"),
            ["lion.who"] = ("Лев и мышь", "A lion and a mouse"),
            ["lion.ask"] = ("Две трети сыра льву, треть мыши", "Two thirds of the cheese for the lion, a third for the mouse"),
            ["dragon3.who"] = ("Тот же дракон, уже с тремя головами", "The same dragon, now with three heads"),
            ["dragon3.ask"] = ("Сыр на три равные части", "The cheese in three equal parts"),
            ["couple.who"] = ("Муж и жена", "Husband and wife"),
            ["couple.ask"] = ("Одеяло пополам", "The blanket in half"),
            ["round.who"] = ("Круглый", "The round one"),
            ["round.ask"] = ("Его самого на четыре равные части. Разрезы не должны пересекаться",
                             "Himself, in four equal parts. The cuts must not cross"),
            ["robbers.who"] = ("Грабители", "Robbers"),
            ["robbers.ask"] = ("Самородок: главарю половина, взломщику треть, дозорному шестая часть",
                               "The gold nugget: half for the boss, a third for the safecracker, a sixth for the lookout"),
            ["kings.who"] = ("Шесть королей", "Six kings"),
            ["kings.ask"] = ("Остров с горой на шесть равных частей", "The island with its mountain in six equal parts"),
            ["moon.who"] = ("Мышь вернулась и показывает на Луну", "The mouse is back, pointing at the Moon"),
            ["moon.ask"] = ("Отрежьте, сколько не жалко. Взвешивать никто не будет", "Cut off as much as you like. Nobody will weigh it"),

            ["twin"] = ("Близнец", "Twin"),
            ["head"] = ("Голова", "Head"),
            ["musketeer"] = ("Мушкетёр", "Musketeer"),
            ["lion"] = ("Лев", "Lion"),
            ["mouse"] = ("Мышь", "Mouse"),
            ["husband"] = ("Муж", "Husband"),
            ["wife"] = ("Жена", "Wife"),
            ["round"] = ("Круглый", "Round one"),
            ["boss"] = ("Главарь", "Boss"),
            ["safecracker"] = ("Взломщик", "Safecracker"),
            ["lookout"] = ("Дозорный", "Lookout"),
            ["king"] = ("Король", "King"),
        };

        // By ErrorStep, docs/art/verdicts.md.
        static readonly (string ru, string en)[][] Verdicts =
        {
            new[]
            {
                ("Даже поспорить не о чем.", "Nothing to argue about."),
                ("Перевесьте. Не верим.", "Weigh it again. We don't believe it."),
                ("Подозрительно честно.", "Suspiciously fair.")
            },
            new[]
            {
                ("На глаз как в аптеке.", "Good as a pharmacist's scale."),
                ("Придраться можно, но лень.", "We could complain, but why bother."),
                ("Почти честно. Сойдёт.", "Almost fair. It'll do.")
            },
            new[]
            {
                ("Сделаем вид, что не заметили.", "We'll pretend we didn't notice."),
                ("Кому-то повезло. Чуть-чуть.", "Somebody got lucky. Slightly."),
                ("Спишем на крошки.", "Let's blame the crumbs.")
            },
            new[] { ("Кто-то сегодня любимчик.", "Somebody is the favourite today."), ("Теперь нам есть что обсудить.", "Now we have something to discuss.") },
            new[] { ("А пришли друзьями.", "And we came here as friends."), ("Один доволен. Угадайте кто.", "One of us is happy. Guess who.") },
            new[] { ("Вы делили или отнимали?", "Was that division or subtraction?"), ("Просили разрезать, а не рассорить.", "We asked for a cut, not a feud.") },
            new[] { ("Одним всё, другим опыт.", "Some get it all, some get experience."), ("Это не доля, это сдача.", "That's not a share, that's change.") },
            new[] { ("Проще было не резать.", "Better not to have cut it at all."), ("В следующий раз режем сами.", "Next time we'll cut it ourselves.") }
        };

        static readonly (string ru, string en)[] Months =
        {
            ("января", "January"), ("февраля", "February"), ("марта", "March"), ("апреля", "April"), ("мая", "May"), ("июня", "June"),
            ("июля", "July"), ("августа", "August"), ("сентября", "September"), ("октября", "October"), ("ноября", "November"), ("декабря", "December")
        };

        /// <summary>The licence of the music asks for exactly these words: docs/art/sound.md. Only the line break is ours.</summary>
        public const string MusicCredit = "\"Onion Capers\" Kevin MacLeod (incompetech.com). Licensed under Creative Commons: By Attribution 4.0. https://creativecommons.org/\nlicenses/by/4.0/";

        static bool? _russian;

#if UNITY_WEBGL && !UNITY_EDITOR
        // For the words of the loading screen: Page.jslib.
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void TellPageLanguage(bool russian);
#endif

        public static event Action Changed;

        public static bool Russian
        {
            get => _russian ??= PlayerPrefs.GetString(SavedLanguage,
                Application.systemLanguage == SystemLanguage.Russian ? "ru" : "en") == "ru";
            set
            {
                _russian = value;
                PlayerPrefs.SetString(SavedLanguage, value ? "ru" : "en");
                PlayerPrefs.Save();
#if UNITY_WEBGL && !UNITY_EDITOR
                TellPageLanguage(value);
#endif
                Changed?.Invoke();
            }
        }

        public static string Get(string key) => Russian ? Table[key].ru : Table[key].en;

        public static bool Has(string key) => Table.ContainsKey(key);

        /// <summary>What the customers say about the result.</summary>
        /// <param name="step">See ErrorStep.</param>
        public static string Verdict(int step, int line) => Russian ? Verdicts[step][line].ru : Verdicts[step][line].en;

        public static int VerdictCount(int step) => Verdicts[step].Length;

        /// <summary>Breaks a line that is too long beside the button where the longer half is shortest, rather after a comma or a full stop.</summary>
        public static string InTwoLines(string text, int longest)
        {
            if (text.Length <= longest) return text;
            int best = -1, least = int.MaxValue;
            for (int i = text.IndexOf(' '); i >= 0; i = text.IndexOf(' ', i + 1))
            {
                int length = Math.Max(i, text.Length - i - 1) - (text[i - 1] is '.' or ',' ? 4 : 0);
                if (length < least) (best, least) = (i, length);
            }
            return best < 0 ? text : text.Substring(0, best) + "\n" + text.Substring(best + 1);
        }

        /// <summary>"2 pieces of 3".</summary>
        public static string PiecesOf(int made, int needed)
        {
            string word = Russian ? made % 100 is > 10 and < 15 ? "кусков" : (made % 10) switch { 1 => "кусок", 2 or 3 or 4 => "куска", _ => "кусков" }
                : made == 1 ? "piece" : "pieces";
            return string.Format(Get("piecesOf"), made, word, needed);
        }

        public static string Percent(double share) => Percent(share, "0.0");

        /// <summary>The number of the result label and of the receipt, see FairShare. A full hundred has no decimal.</summary>
        public static string Accuracy(double error)
        {
            double accuracy = FairShare.Accuracy(error);
            return Percent(accuracy, accuracy >= 0.9995 ? "0" : "0.0");
        }

        // A no-break space before the sign in Russian, none in English.
        static string Percent(double share, string format)
        {
            string number = (share * 100).ToString(format, CultureInfo.InvariantCulture);
            return Russian ? number.Replace('.', ',') + "\u00a0%" : number + "%";
        }

        /// <summary>"633 points".</summary>
        public static string PointsOf(int value)
        {
            string word = Russian ? value % 100 is > 10 and < 15 ? "очков" : (value % 10) switch { 1 => "очко", 2 or 3 or 4 => "очка", _ => "очков" }
                : value == 1 ? "point" : "points";
            return Number(value) + " " + word;
        }

        /// <summary>"5 099" in Russian, with a thin space, "5,099" in English.</summary>
        public static string Number(int value) => value < 1000 ? value.ToString(CultureInfo.InvariantCulture)
            : value / 1000 + (Russian ? "\u2009" : ",") + (value % 1000).ToString("000", CultureInfo.InvariantCulture);

        /// <summary>"18 December".</summary>
        public static string Date(DateTime date) => $"{date.Day} {(Russian ? Months[date.Month - 1].ru : Months[date.Month - 1].en)}";

        // Play Mode may start without reloading the code, while static subscriptions remain.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            _russian = null;
            Changed = null;
        }
    }
}
