using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>Sound on or off for the whole game. The choice is remembered in the browser.</summary>
    public static class SoundSwitch
    {
        const string Saved = "sound";
        // Of everything that can be heard, the music too. The levels of the sounds to each other are in DaySounds.
        const float Loudness = 0.7f;

        public static bool On
        {
            get => PlayerPrefs.GetInt(Saved, 1) != 0;
            set
            {
                PlayerPrefs.SetInt(Saved, value ? 1 : 0);
                PlayerPrefs.Save();
                Apply();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Apply() => AudioListener.volume = On ? Loudness : 0f;
    }
}
