using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Cuts the downloaded sounds into what the game plays: without the silence around them, in mono, about equally loud.
/// The downloads in Audio/ stay as they are. In the open editor:
/// unity command script run --file "Assets/_Project/Audio/Source~/Sounds.cs" --entry Sounds.Build
/// </summary>
public static class Sounds
{
    const string Folder = "Assets/_Project/Audio/", Cut = Folder + "Cut";
    // The loudest twentieth of a second of every sound, and the highest peak that is allowed.
    const float Loudness = 0.2f, Peak = 0.95f, FadeIn = 0.004f, FadeOut = 0.03f;

    // Seconds in the download. The voice is cut at its own pauses; its pitch was measured, so the moods are known.
    static readonly (string from, string to, float start, float end)[] Cuts =
    {
        ("SFX_SawZip", "Zip", 0.05f, 0.27f),
        ("SFX_Stretch", "Stretch", 0f, 1.14f),
        ("SFX_BandTwang", "Twang", 0f, 0.6f),
        ("SFX_Smooch", "Smooch", 0.1f, 0.58f),
        ("SFX_Plop", "Plop", 0f, 0.12f),
        ("SFX_Boing", "Boing", 0.01f, 0.9f),
        ("SFX_Gulp", "Gulp", 0.56f, 1.06f),
        ("SFX_SlideWhistle", "WhistleDown", 3.56f, 5.7f),
        ("SFX_WaWaVoice", "GladA", 0.06f, 0.84f),
        ("SFX_WaWaVoice", "GladB", 5.5f, 6.4f),
        ("SFX_WaWaVoice", "GladC", 6.76f, 7.46f),
        ("SFX_WaWaVoice", "TalkA", 3.02f, 3.76f),
        ("SFX_WaWaVoice", "TalkB", 9.48f, 10.26f),
        ("SFX_WaWaVoice", "TalkC", 10.3f, 10.94f),
        ("SFX_WaWaVoice", "SadA", 4.08f, 4.92f),
        ("SFX_WaWaVoice", "SadB", 12.7f, 13.22f),
        ("SFX_WaWaVoice", "SadC", 2.1f, 2.76f)
    };

    public static string Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "The editor is busy, try later";
        if (!AssetDatabase.IsValidFolder(Cut)) AssetDatabase.CreateFolder(Folder.TrimEnd('/'), "Cut");
        foreach ((string from, string to, float start, float end) in Cuts)
        {
            (float[] all, int rate) = Read(from);
            Save(to, Part(all, rate, start, end), rate);
        }
        (float[] whistle, int whistleRate) = Read("SFX_SlideWhistle");
        Save("WhistleTone", Tone(whistle, whistleRate, 0.54f, 0.8f, 5.5f), whistleRate);
        AssetDatabase.Refresh();
        return $"{Cuts.Length + 1} sounds in {Cut}";
    }

    static (float[] samples, int rate) Read(string name)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Folder + name + ".mp3");
        if (clip == null) throw new FileNotFoundException(Folder + name + ".mp3");
        var data = new float[clip.samples * clip.channels];
        if (!clip.GetData(data, 0)) throw new InvalidOperationException("Cannot read " + name);
        var mono = new float[clip.samples];
        for (int i = 0; i < data.Length; i++) mono[i / clip.channels] += data[i] / clip.channels;
        return (mono, clip.frequency);
    }

    static float[] Part(float[] all, int rate, float start, float end)
    {
        int from = (int)(start * rate), count = Mathf.Min((int)(end * rate), all.Length) - from;
        var part = new float[count];
        Array.Copy(all, from, part, 0, count);
        return part;
    }

    // One even note as long as needed, out of the short even place of the whistle: the game bends its pitch.
    static float[] Tone(float[] all, int rate, float start, float end, float seconds)
    {
        float[] note = Part(all, rate, start, end);
        int blend = rate / 20, period = rate / 400, best = 0;
        // The copies overlap where their waves agree.
        float closest = float.MinValue;
        for (int shift = 0; shift < period; shift++)
        {
            float alike = 0f;
            for (int i = 0; i < blend; i++) alike += note[i] * note[note.Length - blend - shift + i];
            if (alike > closest) (closest, best) = (alike, shift);
        }
        int step = note.Length - blend - best;
        var tone = new float[(int)(seconds * rate)];
        for (int at = 0; at < tone.Length; at += step)
            for (int i = 0; i < step + blend && at + i < tone.Length; i++)
            {
                float there = at > 0 && i < blend ? i / (float)blend : i >= step ? 1f - (i - step) / (float)blend : 1f;
                tone[at + i] += note[i] * there;
            }
        return tone;
    }

    static void Save(string name, float[] samples, int rate)
    {
        int window = rate / 20, fadeIn = (int)(FadeIn * rate), fadeOut = (int)(FadeOut * rate);
        float peak = 0f, loudest = 0f;
        double sum = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            peak = Mathf.Max(peak, Mathf.Abs(samples[i]));
            sum += samples[i] * samples[i];
            if (i >= window) sum -= samples[i - window] * samples[i - window];
            loudest = Mathf.Max(loudest, Mathf.Sqrt((float)Math.Max(0, sum) / window));
        }
        float gain = Mathf.Min(Loudness / loudest, Peak / peak);
        using var file = new BinaryWriter(File.Create($"{Cut}/SFX_{name}.wav"));
        int bytes = samples.Length * 2;
        file.Write("RIFF".ToCharArray());
        file.Write(36 + bytes);
        file.Write("WAVEfmt ".ToCharArray());
        file.Write(16);
        file.Write((short)1);
        file.Write((short)1);
        file.Write(rate);
        file.Write(rate * 2);
        file.Write((short)2);
        file.Write((short)16);
        file.Write("data".ToCharArray());
        file.Write(bytes);
        for (int i = 0; i < samples.Length; i++)
        {
            float fade = Mathf.Min(1f, Mathf.Min((i + 1f) / fadeIn, (samples.Length - i) / (float)fadeOut));
            file.Write((short)(samples[i] * gain * fade * short.MaxValue));
        }
    }
}
