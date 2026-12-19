using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>Everything that can be heard. Day says what happens and when; what plays where is in docs/art/sound.md.</summary>
    public sealed class DaySounds : MonoBehaviour
    {
        public enum Mood { Glad, Talk, Sad }

        const int Voices = 12;
        // Seconds in which the music reaches a new level.
        const float MusicTurns = 0.5f;

        [Header("Music")]
        [SerializeField] AudioClip music;
        [Tooltip("Between the orders and during the reaction"), Range(0f, 1f), SerializeField] float musicOpen = 0.44f;
        [Tooltip("While the player looks and cuts"), Range(0f, 1f), SerializeField] float musicCutting = 0.176f;
        [Tooltip("While the scale swings"), Range(0f, 1f), SerializeField] float musicWeighing = 0.033f;

        [Header("The item")]
        [SerializeField] AudioClip boing;
        [SerializeField] AudioClip zip;
        [SerializeField] AudioClip smooch;
        [SerializeField] AudioClip stretch;
        [SerializeField] AudioClip twang;
        [Tooltip("The Moon drifts apart"), SerializeField] AudioClip whistleDown;

        [Header("The scale")]
        [Tooltip("One long even note; the swing bends its pitch"), SerializeField] AudioClip whistleTone;
        [Range(0f, 1f), SerializeField] float whistleVolume = 0.3f;

        [Header("The customers and the words")]
        [SerializeField] AudioClip gulp;
        [SerializeField] AudioClip plop;
        [SerializeField] AudioClip[] glad;
        [SerializeField] AudioClip[] talk;
        [SerializeField] AudioClip[] sad;

        AudioSource[] _voices;
        AudioSource _music, _whistle;
        float _musicGoal;
        int _next, _line;

        /// <summary>For checks from outside: what has been played, the last one at the end.</summary>
        public string Heard { get; private set; } = "";

        void Awake()
        {
            _voices = new AudioSource[Voices];
            for (int i = 0; i < Voices; i++) _voices[i] = Source();
            _whistle = Source();
            _whistle.clip = whistleTone;
            _music = Source();
            (_music.clip, _music.loop, _music.priority, _music.volume) = (music, true, 0, 0f);
            _music.Play();
        }

        void Update() => _music.volume = Mathf.MoveTowards(_music.volume, _musicGoal, musicOpen * Time.unscaledDeltaTime / MusicTurns);

        public void MusicOpen() => _musicGoal = musicOpen;
        public void MusicWhileCutting() => _musicGoal = musicCutting;
        public void MusicWhileWeighing() => _musicGoal = musicWeighing;

        public void Land() => Play(boing, 0.55f, 0.9f, 0.04f);
        public void Saw() => Play(zip, 0.595f, 1f, 0.12f);
        public void Unstick() => Play(smooch, 0.8f, 1f, 0.06f);
        public void Stretch() => Play(stretch, 0.6f, 1f, 0.04f);
        /// <param name="which">Every next thread is thinner, so it sounds higher.</param>
        public void Snap(int which) => Play(twang, 0.5f, 1f + 0.18f * which, 0.03f);
        // The pieces sink onto the scale calmly: docs/art/animation.md.
        public void TouchScale() => Play(boing, 0.22f, 1.25f, 0.08f);
        public void Gulp() => Play(gulp, 0.7f, 1f, 0.05f);
        public void Letter() => Play(plop, 0.28f, 1f, 0.16f);
        /// <summary>One of the copies of the round one swells up.</summary>
        public void Pop() => Play(plop, 0.6f, 0.8f, 0.1f);
        public void Press() => Play(plop, 0.6f, 0.8f, 0f);

        public void MoonApart()
        {
            Play(plop, 0.8f, 0.6f, 0f);
            Play(whistleDown, 0.4f, 1f, 0f);
        }

        /// <param name="voice">1 is the recording; a big customer speaks lower.</param>
        /// <param name="delay">Seconds.</param>
        public void Say(Mood mood, float voice, float volume, float delay = 0f)
        {
            AudioClip[] lines = mood switch { Mood.Glad => glad, Mood.Sad => sad, _ => talk };
            // Three customers in a row never say the same.
            Play(lines[_line++ % lines.Length], volume, voice, 0.05f, delay);
        }

        /// <summary>The whistle of the swinging scale, on every frame of the screen.</summary>
        /// <param name="swing">From -1 to 1. Only the swing, which is the same for every result: the sound must not give the answer away.</param>
        /// <param name="strength">From 1 at the beginning to 0 when the scale stands still.</param>
        public void Swing(float swing, float strength)
        {
            if (strength <= 0f)
            {
                if (_whistle.isPlaying) _whistle.Stop();
                return;
            }
            _whistle.pitch = Mathf.Pow(2f, 0.4f + 0.75f * swing);
            _whistle.volume = whistleVolume * strength;
            if (_whistle.isPlaying) return;
            Heard += " " + whistleTone.name;
            _whistle.Play();
        }

        /// <summary>Another order begins: what belongs to the old one stops.</summary>
        public void Hush()
        {
            foreach (AudioSource voice in _voices) voice.Stop();
            _whistle.Stop();
        }

        // Repeated sounds never come out twice the same.
        void Play(AudioClip clip, float volume, float pitch, float spread, float delay = 0f)
        {
            AudioSource voice = _voices[_next];
            _next = (_next + 1) % Voices;
            voice.Stop();
            (voice.clip, voice.volume, voice.pitch) = (clip, volume, pitch * Random.Range(1f - spread, 1f + spread));
            if (delay > 0f) voice.PlayDelayed(delay);
            else voice.Play();
            if (Heard.Length > 4000) Heard = "";
            Heard += " " + clip.name;
        }

        AudioSource Source()
        {
            var source = gameObject.AddComponent<AudioSource>();
            (source.playOnAwake, source.spatialBlend) = (false, 0f);
            return source;
        }
    }
}
