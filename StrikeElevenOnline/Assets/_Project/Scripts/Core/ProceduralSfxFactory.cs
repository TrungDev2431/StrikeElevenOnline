using UnityEngine;

namespace StrikeEleven.Core
{
    public static class ProceduralSfxFactory
    {
        private const int SampleRate = 22050;

        public static AudioClip CreateWhistleClip()
        {
            float duration = 0.42f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Clamp01(t / 0.02f) * Mathf.Clamp01((duration - t) / 0.08f);
                float trill = 1f + 0.03f * Mathf.Sin(2f * Mathf.PI * 38f * t);
                float tone = Mathf.Sin(2f * Mathf.PI * 2680f * trill * t) * 0.55f
                           + Mathf.Sin(2f * Mathf.PI * 2840f * t) * 0.25f;
                data[i] = tone * env * 0.45f;
            }

            AudioClip clip = AudioClip.Create("SFX_Whistle", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateKickClip()
        {
            float duration = 0.14f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Exp(-t * 26f);
                float freq = Mathf.Lerp(175f, 52f, Mathf.Clamp01(t / 0.09f));
                float thump = Mathf.Sin(2f * Mathf.PI * freq * t);
                data[i] = thump * env * 0.7f;
            }

            AudioClip clip = AudioClip.Create("SFX_Kick", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreatePostClangClip()
        {
            float duration = 0.35f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Exp(-t * 9.5f);
                float clang = Mathf.Sin(2f * Mathf.PI * 690f * t) * 0.45f
                            + Mathf.Sin(2f * Mathf.PI * 1120f * t) * 0.30f
                            + Mathf.Sin(2f * Mathf.PI * 1790f * t) * 0.15f;
                data[i] = clang * env * 0.5f;
            }

            AudioClip clip = AudioClip.Create("SFX_GoalPost", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateGoalCheerClip()
        {
            float duration = 1.25f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];
            float[] chord = { 261.63f, 329.63f, 392.00f, 523.25f };
            var rng = new System.Random(11);

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Clamp01(t / 0.06f) * Mathf.Clamp01((duration - t) / 0.45f);
                float fanfare = 0f;
                for (int c = 0; c < chord.Length; c++)
                {
                    fanfare += Mathf.Sin(2f * Mathf.PI * chord[c] * t) * 0.12f;
                }
                float crowd = ((float)rng.NextDouble() * 2f - 1f) * 0.16f;
                data[i] = (fanfare + crowd) * env * 0.55f;
            }

            AudioClip clip = AudioClip.Create("SFX_GoalCheer", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateFinesseWhooshClip()
        {
            float duration = 0.24f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];
            var rng = new System.Random(23);
            float prev = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float u = t / duration;
                float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(u));
                float raw = (float)rng.NextDouble() * 2f - 1f;
                prev = prev * 0.72f + raw * 0.28f;
                float sweep = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(260f, 920f, u) * t) * 0.22f;
                data[i] = (prev * 0.65f + sweep) * env * 0.55f;
            }

            AudioClip clip = AudioClip.Create("SFX_FinesseWhoosh", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateTackleSlideClip()
        {
            float duration = 0.22f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];
            var rng = new System.Random(37);
            float prev = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Clamp01(t / 0.015f) * Mathf.Exp(-t * 10.5f);
                float raw = (float)rng.NextDouble() * 2f - 1f;
                prev = prev * 0.55f + raw * 0.45f;
                float thud = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(140f, 65f, Mathf.Clamp01(t / 0.12f)) * t) * 0.28f;
                data[i] = (prev * 0.6f + thud) * env * 0.55f;
            }

            AudioClip clip = AudioClip.Create("SFX_TackleSlide", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateCountdownBeepClip()
        {
            float duration = 0.11f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Clamp01(t / 0.008f) * Mathf.Clamp01((duration - t) / 0.025f);
                float tone = Mathf.Sin(2f * Mathf.PI * 880f * t) * 0.6f
                           + Mathf.Sin(2f * Mathf.PI * 1320f * t) * 0.15f;
                data[i] = tone * env * 0.42f;
            }

            AudioClip clip = AudioClip.Create("SFX_CountdownBeep", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateCrowdAmbienceLoopClip()
        {
            float duration = 3.0f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];
            var rng = new System.Random(53);
            float b0 = 0f, b1 = 0f, b2 = 0f;

            for (int i = 0; i < samples; i++)
            {
                float raw = (float)rng.NextDouble() * 2f - 1f;
                b0 = 0.96f * b0 + raw * 0.04f;
                b1 = 0.85f * b1 + raw * 0.15f;
                b2 = 0.50f * b2 + raw * 0.50f;
                float murmur = b0 * 0.55f + b1 * 0.30f + b2 * 0.08f;
                float swell = 0.85f + 0.15f * Mathf.Sin(2f * Mathf.PI * (i / (float)samples) * 2f);
                data[i] = murmur * swell * 0.38f;
            }

            int fade = Mathf.Min(1024, samples / 8);
            for (int i = 0; i < fade; i++)
            {
                float w = i / (float)fade;
                data[i] *= w;
                data[samples - 1 - i] *= w;
            }

            AudioClip clip = AudioClip.Create("SFX_CrowdAmbience", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateUiClickClip()
        {
            float duration = 0.024f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];
            var rng = new System.Random(71);
            float prev = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Clamp01(t / 0.004f) * Mathf.Clamp01((duration - t) / 0.006f);
                float raw = (float)rng.NextDouble() * 2f - 1f;
                prev = prev * 0.45f + raw * 0.55f;
                float click = Mathf.Sin(2f * Mathf.PI * 1450f * t) * 0.35f;
                data[i] = (prev * 0.65f + click) * env * 0.55f;
            }

            AudioClip clip = AudioClip.Create("SFX_UiClick", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreatePowerShotBoomClip()
        {
            float duration = 0.28f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];
            var rng = new System.Random(89);
            float prev = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float subEnv = Mathf.Exp(-t * 14f);
                float subFreq = Mathf.Lerp(145f, 36f, Mathf.Clamp01(t / 0.16f));
                float boom = Mathf.Sin(2f * Mathf.PI * subFreq * t) * 0.85f * subEnv;

                float crackEnv = Mathf.Exp(-t * 42f);
                float raw = (float)rng.NextDouble() * 2f - 1f;
                prev = prev * 0.35f + raw * 0.65f;
                float crack = prev * 0.55f * crackEnv;

                data[i] = Mathf.Clamp(boom + crack, -0.95f, 0.95f) * 0.85f;
            }

            AudioClip clip = AudioClip.Create("SFX_PowerShotBoom", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateVictoryFanfareClip()
        {
            float duration = 2.6f;
            int samples = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[samples];
            // Triumphant brass-like melody: C4-E4-G4-C5 chord swell
            float[][] notes =
            {
                new[] { 261.63f, 329.63f },
                new[] { 329.63f, 392.00f },
                new[] { 392.00f, 523.25f },
                new[] { 261.63f, 329.63f, 392.00f, 523.25f }
            };
            float[] starts = { 0.0f, 0.32f, 0.64f, 0.96f };
            float[] ends = { 0.34f, 0.66f, 0.98f, 2.6f };
            var rng = new System.Random(101);

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float brass = 0f;
                for (int n = 0; n < notes.Length; n++)
                {
                    if (t < starts[n] || t > ends[n]) continue;
                    float local = t - starts[n];
                    float dur = ends[n] - starts[n];
                    float env = Mathf.Clamp01(local / 0.04f) * Mathf.Clamp01((dur - local) / 0.25f);
                    float chord = 0f;
                    foreach (float f in notes[n])
                    {
                        chord += (Mathf.Sin(2f * Mathf.PI * f * t) * 0.65f + Mathf.Sin(4f * Mathf.PI * f * t) * 0.20f) / notes[n].Length;
                    }
                    brass += chord * env * 0.42f;
                }
                float crowd = ((float)rng.NextDouble() * 2f - 1f) * 0.08f * Mathf.Clamp01(t / 0.3f) * Mathf.Clamp01((duration - t) / 0.6f);
                data[i] = Mathf.Clamp(brass + crowd, -0.95f, 0.95f);
            }

            AudioClip clip = AudioClip.Create("SFX_VictoryFanfare", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
