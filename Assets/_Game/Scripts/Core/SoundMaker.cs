using System;

namespace HotelJuragan.Core
{
    /// <summary>Each sound in the game. Add new ones at the end, because SoundSet uses the numbers.</summary>
    public enum SoundKind { Tap, Money, Bell, Alert, Message, Fanfare, Broom, Day, Night, Water }

    /// <summary>
    /// Calculates every sound of the game, so there are no files whose licence matters. SoundSet can replace each one with a recording.
    /// The result is a list of numbers from -1 to 1. The same sound always comes out the same.
    /// </summary>
    public static class SoundMaker
    {
        /// <summary>Numbers for each second. Half of what a CD uses, which is enough for a phone's speaker.</summary>
        public const int Rate = 22050;

        /// <summary>These go on until something stops them, so their end has to fit their beginning.</summary>
        public static bool IsLoop(SoundKind kind) => kind == SoundKind.Broom || kind == SoundKind.Day || kind == SoundKind.Night || kind == SoundKind.Water;

        public static float[] Make(SoundKind kind)
        {
            float[] sound = Calculate(kind);
            // A sound that stops in the middle of a wave clicks.
            const int fade = Rate / 50;
            if (!IsLoop(kind)) for (int i = 0; i < fade; i++) sound[sound.Length - 1 - i] *= i / (float)fade;
            return sound;
        }

        private static float[] Calculate(SoundKind kind)
        {
            switch (kind)
            {
                case SoundKind.Tap: return Tap();
                case SoundKind.Money: return Money();
                case SoundKind.Bell: return Bell();
                case SoundKind.Alert: return Notes(0.16, 0.3, 880, 660);
                case SoundKind.Message: return Notes(0.1, 0.35, 988, 1319, 1568);
                case SoundKind.Fanfare: return Notes(0.14, 0.9, 523, 659, 784, 1047);
                case SoundKind.Broom: return Broom();
                case SoundKind.Day: return Day();
                case SoundKind.Water: return Finish(Wind(3, 21, 0.6), 0.25f);
                default: return Night();
            }
        }

        private static float[] Tap()
        {
            float[] sound = Silence(0.06);
            AddTone(sound, 0, 520, 0.35, 0.012);
            return Finish(sound, 0.35f);
        }

        /// <summary>Two coins that fall on each other.</summary>
        private static float[] Money()
        {
            float[] sound = Silence(0.6);
            foreach (double start in new[] { 0.0, 0.08 })
            {
                double higher = start > 0 ? 1.19 : 1;
                AddTone(sound, start, 2093 * higher, 0.5, 0.11);
                AddTone(sound, start, 3322 * higher, 0.3, 0.07);
                AddTone(sound, start, 5274 * higher, 0.15, 0.04);
            }
            return Finish(sound, 0.6f);
        }

        /// <summary>The bell on a reception desk. Metal has overtones that don't fit a scale.</summary>
        private static float[] Bell()
        {
            float[] sound = Silence(1.4);
            AddTone(sound, 0, 1865, 0.5, 0.35);
            AddTone(sound, 0, 1872, 0.3, 0.3); // Almost the same tone, so it trembles a little.
            AddTone(sound, 0, 5035, 0.25, 0.14);
            AddTone(sound, 0, 9700, 0.1, 0.04);
            return Finish(sound, 0.7f);
        }

        /// <summary>Some notes after each other, the last one long.</summary>
        private static float[] Notes(double each, double last, params double[] pitches)
        {
            float[] sound = Silence(each * (pitches.Length - 1) + last * 1.6);
            for (int i = 0; i < pitches.Length; i++)
            {
                double fades = i == pitches.Length - 1 ? last * 0.3 : each * 0.8;
                AddTone(sound, i * each, pitches[i], 0.5, fades);
                AddTone(sound, i * each, pitches[i] * 2, 0.15, fades * 0.6);
            }
            return Finish(sound, 0.6f);
        }

        /// <summary>One stroke away and a shorter one back.</summary>
        private static float[] Broom()
        {
            float[] sound = Silence(1.1);
            float[] rustle = Noise(sound.Length, 7, 0.55);
            for (int i = 0; i < sound.Length; i++)
            {
                double time = i / (double)Rate;
                double stroke = Swell(time, 0.05, 0.45) + 0.6 * Swell(time, 0.62, 0.32);
                // What is left without the deep part is the scratching of the twigs.
                sound[i] = (float)((rustle[i] - (i > 0 ? rustle[i - 1] : 0) * 0.8) * stroke);
            }
            return Finish(sound, 0.5f);
        }

        /// <summary>A quiet street: some wind, birds, and a motorbike that passes in the distance.</summary>
        private static float[] Day()
        {
            const double length = 16;
            float[] sound = Wind(length, 11, 0.05);
            var random = new Random(5);
            for (double start = 0.7; start < length - 1.5; start += 1.2 + random.NextDouble() * 2.2)
            {
                double pitch = 2900 + random.NextDouble() * 1200;
                int calls = 2 + random.Next(3);
                for (int i = 0; i < calls; i++) AddChirp(sound, start + i * 0.16, pitch, 0.02 + random.NextDouble() * 0.02);
            }

            double turns = 0;
            for (int i = 0; i < sound.Length; i++)
            {
                double time = i / (double)Rate;
                turns += (time < 9 ? 92 : 84) / (double)Rate; // Lower once it has passed.
                double near = Swell(time, 6, 6);
                double engine = Math.Sin(2 * Math.PI * turns) + 0.5 * Math.Sin(4 * Math.PI * turns) + 0.35 * Math.Sin(6 * Math.PI * turns);
                sound[i] += (float)(engine * near * near * 0.022);
            }
            return Finish(sound, 0.25f);
        }

        /// <summary>Crickets.</summary>
        private static float[] Night()
        {
            const double length = 8;
            float[] sound = Wind(length, 3, 0.03);
            for (int cricket = 0; cricket < 2; cricket++)
            {
                double pitch = 4100 + cricket * 430;
                double pause = cricket == 0 ? 1.0 : 1.6; // Both fit a whole number of times.
                for (double start = 0.1 + cricket * 0.45; start < length - 0.5; start += pause)
                {
                    int from = (int)(start * Rate);
                    int count = (int)(0.42 * Rate);
                    for (int i = 0; i < count; i++)
                    {
                        double time = i / (double)Rate;
                        double rattle = Math.Max(0, Math.Sin(2 * Math.PI * 28 * time));
                        sound[from + i] += (float)(Math.Sin(2 * Math.PI * pitch * time) * rattle * Swell(time, 0, 0.42) * 0.035);
                    }
                }
            }
            return Finish(sound, 0.16f);
        }

        // The parts that sounds are made of

        private static float[] Silence(double seconds) => new float[(int)(seconds * Rate)];

        /// <summary>A note that starts at once and fades away. After "fades" seconds a bit more than a third is left.</summary>
        private static void AddTone(float[] sound, double start, double pitch, double loud, double fades)
        {
            for (int i = (int)(start * Rate); i < sound.Length; i++)
            {
                double time = i / (double)Rate - start;
                double attack = Math.Min(1, time / 0.002); // Without it, a loudspeaker clicks.
                sound[i] += (float)(Math.Sin(2 * Math.PI * pitch * time) * Math.Exp(-time / fades) * attack * loud);
            }
        }

        private static void AddChirp(float[] sound, double start, double pitch, double loud)
        {
            const double seconds = 0.11;
            int from = (int)(start * Rate);
            double turns = 0;
            for (int i = 0; i < (int)(seconds * Rate); i++)
            {
                double time = i / (double)Rate;
                turns += (pitch + 900 * Math.Sin(Math.PI * time / seconds)) / Rate;
                sound[from + i] += (float)(Math.Sin(2 * Math.PI * turns) * Swell(time, 0, seconds) * loud);
            }
        }

        /// <summary>Softly from 0 to 1 and back to 0.</summary>
        private static double Swell(double time, double start, double length)
        {
            double part = (time - start) / length;
            if (part <= 0 || part >= 1) return 0;
            double wave = Math.Sin(Math.PI * part);
            return wave * wave;
        }

        /// <summary>Rushing. A lower "bright" from 0 to 1 sounds duller.</summary>
        private static float[] Noise(int length, int seed, double bright)
        {
            var random = new Random(seed);
            var noise = new float[length];
            double last = 0;
            for (int i = 0; i < length; i++)
            {
                last += (random.NextDouble() * 2 - 1 - last) * bright;
                noise[i] = (float)last;
            }
            return noise;
        }

        /// <summary>Dull rushing whose end flows into its beginning.</summary>
        private static float[] Wind(double seconds, int seed, double bright)
        {
            float[] sound = Silence(seconds);
            int overlap = Rate;
            float[] noise = Noise(sound.Length + overlap, seed, bright);
            for (int i = 0; i < sound.Length; i++)
            {
                double fresh = Math.Min(1, i / (double)overlap);
                double old = i < overlap ? noise[sound.Length + i] * Math.Sqrt(1 - fresh) : 0;
                sound[i] = (float)(noise[i] * Math.Sqrt(fresh) + old) * 0.35f;
            }
            return sound;
        }

        /// <summary>Makes the loudest moment exactly this loud.</summary>
        private static float[] Finish(float[] sound, float loudest)
        {
            float highest = 0;
            foreach (float value in sound) highest = Math.Max(highest, Math.Abs(value));
            float factor = highest > 0 ? loudest / highest : 0;
            for (int i = 0; i < sound.Length; i++) sound[i] *= factor;
            return sound;
        }
    }
}
