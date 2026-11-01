using UnityEngine;

// Combat sounds synthesized at runtime, so the clash has its own voice without extra audio assets.
// Damage keeps using the project's existing collision clip.
public static class ProceduralSfx
{
    const int SampleRate = 44100;

    private static AudioClip whoosh;
    private static AudioClip impact;

    // Rising air swell for the wind-up.
    public static AudioClip Whoosh => whoosh != null ? whoosh : whoosh = Build("ClashWhoosh", 0.4f, (t, rng, state) =>
    {
        float duration = 0.4f;
        float envelope = Mathf.Sin(Mathf.Clamp01(t / duration) * Mathf.PI) * Mathf.Clamp01(t / duration * 1.5f);
        // Low-pass filtered noise whose cutoff opens over time sounds like rushing air.
        float cutoff = Mathf.Lerp(0.02f, 0.25f, t / duration);
        state[0] += cutoff * ((float)rng.NextDouble() * 2f - 1f - state[0]);
        return state[0] * envelope * 1.6f;
    });

    // Heavy electric hit: pitch-dropping thump, a noise crack and a falling zap.
    public static AudioClip Impact => impact != null ? impact : impact = Build("ClashImpact", 0.6f, (t, rng, state) =>
    {
        float thumpFreq = Mathf.Lerp(95f, 38f, Mathf.Clamp01(t / 0.25f));
        state[1] += 2f * Mathf.PI * thumpFreq / SampleRate;
        float thump = Mathf.Sin(state[1]) * Mathf.Exp(-t * 9f);

        float crack = ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 32f);

        float zapFreq = Mathf.Lerp(2200f, 260f, Mathf.Clamp01(t / 0.18f));
        state[2] += 2f * Mathf.PI * zapFreq / SampleRate;
        float zap = Mathf.Sign(Mathf.Sin(state[2])) * 0.35f * Mathf.Exp(-t * 18f);

        float mix = thump * 1.1f + crack * 0.55f + zap * 0.45f;
        return (float)System.Math.Tanh(mix * 1.6f) * 0.9f;
    });

    static AudioClip Build(string name, float seconds, System.Func<float, System.Random, float[], float> sample)
    {
        int count = Mathf.CeilToInt(seconds * SampleRate);
        float[] data = new float[count];
        var rng = new System.Random(1234);
        float[] state = new float[4];
        for (int i = 0; i < count; i++)
            data[i] = sample(i / (float)SampleRate, rng, state);

        AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
