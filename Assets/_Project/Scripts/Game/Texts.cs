using System;
using System.Collections.Generic;
using System.Globalization;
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
        };

        static bool? _russian;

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
                Changed?.Invoke();
            }
        }

        public static string Get(string key) => Russian ? Table[key].ru : Table[key].en;

        public static string Percent(double share)
        {
            string number = (share * 100).ToString("0.0", CultureInfo.InvariantCulture);
            return (Russian ? number.Replace('.', ',') : number) + "%";
        }

        // Play Mode may start without reloading the code, while static subscriptions remain.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            _russian = null;
            Changed = null;
        }
    }
}
