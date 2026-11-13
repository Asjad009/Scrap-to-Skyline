using UnityEngine;

namespace Games.ScrapToSkyline.Audio
{
    public static class MusicTrackGenerator
    {
        public const string ClipName = "ScrapToSkyline_AmbientLoop";
        public const int SampleRate = 22050;
        public const float LoopDurationSeconds = 8f;

        public static AudioClip CreateLoopClip()
        {
            int totalSamples = Mathf.CeilToInt(SampleRate * LoopDurationSeconds);
            var clip = AudioClip.Create(ClipName, totalSamples, 1, SampleRate, false);

            float[] samples = new float[totalSamples];
            GenerateTrackData(samples, SampleRate, LoopDurationSeconds);

            clip.SetData(samples, 0);
            return clip;
        }

        public static void GenerateTrackData(float[] samples, int sampleRate, float duration)
        {
            if (samples == null || samples.Length == 0)
                return;

            float chordDuration = duration / 4f;

            float[][] chordTones = new float[][]
            {
                new float[] { 261.63f, 329.63f, 392.00f, 523.25f }, // C, E, G, C
                new float[] { 196.00f, 246.94f, 293.66f, 392.00f }, // G, B, D, G
                new float[] { 220.00f, 261.63f, 329.63f, 440.00f }, // A, C, E, A
                new float[] { 174.61f, 220.00f, 261.63f, 349.23f }  // F, A, C, F
            };

            float[] bassFrequencies = new float[] { 130.81f, 98.00f, 110.00f, 87.31f }; // C3, G2, A2, F2

            int totalSamples = samples.Length;
            int tailSamples = Mathf.Min(sampleRate / 2, totalSamples / 4);
            float[] renderBuffer = new float[totalSamples + tailSamples];

            for (int i = 0; i < renderBuffer.Length; i++)
            {
                float time = (float)i / sampleRate;
                int chordIndex = Mathf.Clamp((int)(time / chordDuration), 0, 3);
                float chordLocalTime = time - (chordIndex * chordDuration);

                int noteIndex = (int)(chordLocalTime / (chordDuration / 4f)) % 4;
                float noteFrequency = chordTones[chordIndex][noteIndex];
                float noteLocalTime = chordLocalTime - (noteIndex * (chordDuration / 4f));

                float attack = Mathf.Clamp01(noteLocalTime / 0.015f);
                float decay = Mathf.Exp(-noteLocalTime * 3.5f);
                float noteEnv = attack * decay;

                float melodyTone = Mathf.Sin(2f * Mathf.PI * noteFrequency * time) * 0.7f
                                 + Mathf.Sin(4f * Mathf.PI * noteFrequency * time) * 0.25f;

                float bassFreq = bassFrequencies[chordIndex];
                float bassEnv = Mathf.Sin(Mathf.Clamp01(chordLocalTime / chordDuration) * Mathf.PI);
                float bassTone = Mathf.Sin(2f * Mathf.PI * bassFreq * time) * 0.4f * bassEnv;

                renderBuffer[i] = (melodyTone * noteEnv * 0.22f) + (bassTone * 0.15f);
            }

            for (int i = 0; i < totalSamples; i++)
            {
                samples[i] = renderBuffer[i];
            }

            for (int i = 0; i < tailSamples; i++)
            {
                float blend = 1f - ((float)i / tailSamples);
                samples[i] += renderBuffer[totalSamples + i] * blend;
            }

            float maxAbs = 0f;
            for (int i = 0; i < totalSamples; i++)
            {
                float abs = Mathf.Abs(samples[i]);
                if (abs > maxAbs) maxAbs = abs;
            }

            if (maxAbs > 0.001f)
            {
                float scale = 0.35f / maxAbs;
                for (int i = 0; i < totalSamples; i++)
                {
                    samples[i] *= scale;
                }
            }
        }
    }
}
