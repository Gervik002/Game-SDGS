using UnityEngine;

// Semua suara dibuat secara prosedural (chiptune 8-bit), tanpa file audio eksternal.
public static class Sfx
{
    const int Rate = 22050;
    static AudioSource sfxSource, musicSource;
    public static AudioClip Click, Tick, Pickup, Sweep, Deposit, Buy, Error, Hit, Win, Lose, Warn, Count, Go, Honk, Thanks, Litter;
    static AudioClip menuMusic, gameMusic;

    public static void Init(GameObject host)
    {
        sfxSource = host.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        musicSource = host.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = 0.35f;

        Click = Make(Seq(Tone(880, 880, 0.04f, 0, 0.25f)));
        Tick = Make(Seq(Tone(660, 660, 0.025f, 0, 0.15f)));
        Pickup = Make(Seq(Tone(700, 1200, 0.07f, 0, 0.25f)));
        Sweep = Make(Seq(Noise(0.12f, 0.18f, true), Tone(500, 900, 0.06f, 1, 0.2f)));
        Deposit = Make(Seq(Tone(988, 988, 0.06f, 0, 0.25f), Tone(1319, 1319, 0.14f, 0, 0.25f)));
        Buy = Make(Seq(Tone(523, 523, 0.06f, 0, 0.25f), Tone(659, 659, 0.06f, 0, 0.25f), Tone(784, 784, 0.06f, 0, 0.25f), Tone(1047, 1047, 0.15f, 0, 0.25f)));
        Error = Make(Seq(Tone(200, 150, 0.18f, 0, 0.25f)));
        Hit = Make(Seq(Noise(0.15f, 0.35f, false), Tone(300, 80, 0.2f, 0, 0.25f)));
        Win = Make(Seq(Tone(523, 523, 0.1f, 0, 0.25f), Tone(659, 659, 0.1f, 0, 0.25f), Tone(784, 784, 0.1f, 0, 0.25f), Tone(1047, 1047, 0.1f, 0, 0.25f), Tone(784, 784, 0.08f, 0, 0.25f), Tone(1047, 1047, 0.35f, 0, 0.25f)));
        Lose = Make(Seq(Tone(392, 392, 0.15f, 0, 0.25f), Tone(330, 330, 0.15f, 0, 0.25f), Tone(262, 262, 0.15f, 0, 0.25f), Tone(196, 180, 0.4f, 0, 0.25f)));
        Warn = Make(Seq(Tone(1200, 1200, 0.05f, 0, 0.15f)));
        Count = Make(Seq(Tone(440, 440, 0.12f, 0, 0.25f)));
        Go = Make(Seq(Tone(880, 880, 0.3f, 0, 0.25f)));
        Honk = Make(Seq(Tone(330, 330, 0.12f, 0, 0.2f), Tone(0, 0, 0.04f, 0, 0f), Tone(330, 330, 0.15f, 0, 0.2f)));
        Thanks = Make(Seq(Tone(784, 784, 0.07f, 0, 0.2f), Tone(988, 988, 0.07f, 0, 0.2f), Tone(1175, 1175, 0.15f, 0, 0.2f)));
        Litter = Make(Seq(Tone(400, 300, 0.08f, 1, 0.2f)));

        menuMusic = MakeMusic(false);
        gameMusic = MakeMusic(true);
    }

    public static void Play(AudioClip c, float vol = 1f)
    {
        if (c == null || sfxSource == null || !Save.Sound) return;
        sfxSource.PlayOneShot(c, vol);
    }

    public static void PlayMusic(bool game)
    {
        if (musicSource == null) return;
        var clip = game ? gameMusic : menuMusic;
        if (!Save.Music) { musicSource.Stop(); return; }
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public static void RefreshMusic(bool game)
    {
        if (musicSource == null) return;
        if (!Save.Music) musicSource.Stop();
        else { musicSource.clip = null; PlayMusic(game); }
    }

    // ---------- Sintesis ----------
    static float[] Tone(float f0, float f1, float dur, int wave, float vol)
    {
        int n = Mathf.Max(1, (int)(dur * Rate));
        var d = new float[n];
        float phase = 0;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / n;
            float f = Mathf.Lerp(f0, f1, t);
            phase += f / Rate;
            float p = phase - Mathf.Floor(phase);
            float s;
            if (f0 <= 0) s = 0;
            else if (wave == 0) s = p < 0.5f ? 1f : -1f;              // square
            else s = 1f - 4f * Mathf.Abs(p - 0.5f);                    // triangle
            float env = Mathf.Min(1f, (1f - t) * 6f) * Mathf.Min(1f, t * 60f + 0.2f);
            d[i] = s * vol * env;
        }
        return d;
    }

    static float[] Noise(float dur, float vol, bool soft)
    {
        int n = (int)(dur * Rate);
        var d = new float[n];
        var rnd = new System.Random(7);
        float last = 0;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / n;
            float v = (float)(rnd.NextDouble() * 2 - 1);
            if (soft) { last = last * 0.8f + v * 0.2f; v = last * 2.5f; }
            d[i] = v * vol * (1 - t);
        }
        return d;
    }

    static float[] Seq(params float[][] parts)
    {
        int n = 0;
        foreach (var p in parts) n += p.Length;
        var d = new float[n];
        int o = 0;
        foreach (var p in parts) { System.Array.Copy(p, 0, d, o, p.Length); o += p.Length; }
        return d;
    }

    static AudioClip Make(float[] data)
    {
        var c = AudioClip.Create("sfx", data.Length, 1, Rate, false);
        c.SetData(data, 0);
        return c;
    }

    static float Midi(int n) { return 440f * Mathf.Pow(2f, (n - 69) / 12f); }

    // Lagu chiptune sederhana (melodi kotak + bass segitiga)
    static AudioClip MakeMusic(bool game)
    {
        int[] mel, bass;
        float bpm;
        if (!game)
        {
            bpm = 112;
            mel = new[] { 72, 0, 76, 79, 77, 76, 74, 0, 71, 0, 74, 77, 76, 74, 72, 0,
                          69, 0, 72, 76, 74, 72, 71, 0, 67, 69, 71, 72, 74, 0, 72, 0,
                          72, 0, 76, 79, 81, 79, 77, 76, 74, 0, 77, 81, 79, 77, 76, 74,
                          72, 76, 74, 71, 72, 0, 67, 0, 72, 0, 0, 0, 0, 0, 0, 0 };
            bass = new[] { 48, 55, 45, 52, 41, 48, 43, 50 };
        }
        else
        {
            bpm = 140;
            mel = new[] { 76, 76, 0, 76, 0, 72, 76, 0, 79, 0, 0, 0, 67, 0, 0, 0,
                          72, 0, 0, 67, 0, 0, 64, 0, 69, 0, 71, 0, 70, 69, 0, 0,
                          67, 76, 79, 81, 0, 77, 79, 0, 76, 0, 72, 74, 71, 0, 0, 0,
                          72, 0, 74, 76, 0, 74, 72, 0, 74, 76, 79, 0, 76, 0, 72, 0 };
            bass = new[] { 48, 48, 43, 43, 45, 45, 41, 43 };
        }
        float step = 60f / bpm / 2f;              // not 1/8
        int stepN = (int)(step * Rate);
        int total = stepN * mel.Length;
        var d = new float[total];
        float ph = 0, pb = 0;
        int stepsPerBass = mel.Length / bass.Length;
        for (int i = 0; i < total; i++)
        {
            int s = i / stepN;
            float t = (float)(i % stepN) / stepN;
            float v = 0;
            int note = mel[s];
            if (note > 0)
            {
                ph += Midi(note) / Rate;
                float p = ph - Mathf.Floor(ph);
                float env = Mathf.Clamp01((1f - t) * 3f) * 0.9f + 0.1f;
                v += (p < 0.25f ? 1f : -1f) * 0.10f * env;
            }
            int bn = bass[(s / stepsPerBass) % bass.Length] - (game ? 0 : 0);
            pb += Midi(bn) / Rate * ((s % 2 == 0) ? 1f : 2f);
            float q = pb - Mathf.Floor(pb);
            v += (1f - 4f * Mathf.Abs(q - 0.5f)) * 0.12f * Mathf.Clamp01((1f - t) * 2f);
            if (game && (s % 4 == 2) && t < 0.25f) v += (float)((i * 7919 % 200) / 100.0 - 1.0) * 0.04f * (1 - t * 4); // hi-hat
            d[i] = v;
        }
        var c = AudioClip.Create(game ? "musicGame" : "musicMenu", total, 1, Rate, false);
        c.SetData(d, 0);
        return c;
    }
}
