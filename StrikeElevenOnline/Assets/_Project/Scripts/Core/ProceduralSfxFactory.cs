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
    }
}
