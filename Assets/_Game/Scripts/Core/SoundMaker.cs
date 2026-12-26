using System;

namespace HotelJuragan.Core
{
    /// <summary>Each sound in the game. Add new ones at the end, because SoundSet uses the numbers.</summary>
    public enum SoundKind { Tap, Money, Bell, Alert, Message, Fanfare, Broom, Day, Night, Water, Evening, Sparrow, Bulbul, Dove, Motorbike, Gecko, Rain, Thunder, Drip, Frogs, Purr, Meow, Rooster, Cluck, Leaves, Engine, BikeBell, Bowl, Song, Dance, Senam, Guitar, HandWater, Bump }

    /// <summary>
    /// Calculates every sound of the game, so there are no files whose licence matters. SoundSet can replace each one with a recording.
    /// The result is a list of numbers from -1 to 1. The same sound always comes out the same.
    /// </summary>
    public static partial class SoundMaker
    {
        /// <summary>Numbers for each second. Half of what a CD uses, which is enough for a phone's speaker.</summary>
        public const int Rate = 22050;

        /// <summary>These go on until something stops them, so their end has to fit their beginning.</summary>
        public static bool IsLoop(SoundKind kind) => kind == SoundKind.Broom || kind == SoundKind.Day || kind == SoundKind.Night || kind == SoundKind.Water || kind == SoundKind.Evening || kind == SoundKind.Rain || kind == SoundKind.Engine || kind == SoundKind.HandWater || IsMusic(kind);

        public static float[] Make(SoundKind kind)
        {
            float[] sound = Calculate(kind);
            if (IsLoop(kind)) return sound;
            // A sound that starts or stops in the middle of a wave clicks.
            const int fadeIn = Rate / 500, fadeOut = Rate / 50;
            for (int i = 0; i < fadeIn; i++) sound[i] *= i / (float)fadeIn;
            for (int i = 0; i < fadeOut; i++) sound[sound.Length - 1 - i] *= i / (float)fadeOut;
            return sound;
        }

        private static float[] Calculate(SoundKind kind)
        {
            switch (kind)
            {
                case SoundKind.Tap: return Tap();
                case SoundKind.Money: return Money();
                case SoundKind.Bell: return Bell();
                case SoundKind.Alert: return Alert();
                case SoundKind.Message: return Message();
                case SoundKind.Fanfare: return Fanfare();
                case SoundKind.Broom: return Broom();
                case SoundKind.Day: return Day();
                case SoundKind.Water: return Finish(Wind(3, 21, 0.6), 0.2f);
                case SoundKind.Evening: return Evening();
                case SoundKind.Sparrow: return Sparrow();
                case SoundKind.Bulbul: return Bulbul();
                case SoundKind.Dove: return Dove();
                case SoundKind.Motorbike: return Motorbike();
                case SoundKind.Gecko: return Gecko();
                case SoundKind.Rain: return Rain();
                case SoundKind.Thunder: return Thunder();
                case SoundKind.Drip: return Drip();
                case SoundKind.Frogs: return Frogs();
                case SoundKind.Purr: return Purr();
                case SoundKind.Meow: return Meow();
                case SoundKind.Rooster: return Rooster();
                case SoundKind.Cluck: return Cluck();
                case SoundKind.Leaves: return Leaves();
                case SoundKind.Engine: return Engine();
                case SoundKind.BikeBell: return BikeBell();
                case SoundKind.Bowl: return Bowl();
                case SoundKind.Song: return Song();
                case SoundKind.Dance: return Dance();
                case SoundKind.Senam: return Senam();
                case SoundKind.Guitar: return Guitar();
                case SoundKind.HandWater: return HandWater();
                case SoundKind.Bump: return Bump();
                default: return Night();
            }
        }

        /// <summary>A small knock on wood.</summary>
        private static float[] Tap()
        {
            float[] sound = Silence(0.08);
            AddNote(sound, 0, 620, 0.5, 0.012, 0.002);
            AddNote(sound, 0, 1240, 0.15, 0.006, 0.002);
            return Finish(sound, 0.3f);
        }

        /// <summary>Two coins that fall on each other.</summary>
        private static float[] Money()
        {
            float[] sound = Silence(0.6);
            foreach (double start in new[] { 0.0, 0.08 })
            {
                double higher = start > 0 ? 1.19 : 1;
                AddTone(sound, start, 2093 * higher, 0.5, 0.11);
                AddTone(sound, start, 3322 * higher, 0.22, 0.06);
                AddTone(sound, start, 5274 * higher, 0.07, 0.03);
            }
            return Finish(sound, 0.42f);
        }

        /// <summary>The bell on a reception desk. Metal has overtones that don't fit a scale.</summary>
        private static float[] Bell()
        {
            float[] sound = Silence(1.4);
            AddTone(sound, 0, 1865, 0.5, 0.33);
            AddTone(sound, 0, 1872, 0.3, 0.28); // Almost the same tone, so it trembles a little.
            AddTone(sound, 0, 5035, 0.18, 0.12);
            AddTone(sound, 0, 9700, 0.04, 0.03);
            return Finish(sound, 0.42f);
        }

        /// <summary>Somebody needs the owner: two soft notes that go down, like a door chime.</summary>
        private static float[] Alert()
        {
            float[] sound = Silence(0.8);
            double[] pitches = { 784, 587 };
            for (int i = 0; i < pitches.Length; i++)
            {
                AddNote(sound, i * 0.2, pitches[i], 0.5, i == 0 ? 0.14 : 0.17, 0.012);
                AddNote(sound, i * 0.2, pitches[i] * 3, 0.06, 0.06, 0.012);
            }
            return Finish(sound, 0.32f);
        }

        /// <summary>The phone: two short high drops.</summary>
        private static float[] Message()
        {
            float[] sound = Silence(0.45);
            AddNote(sound, 0, 1319, 0.5, 0.045, 0.004);
            AddNote(sound, 0.11, 1760, 0.5, 0.08, 0.004);
            return Finish(sound, 0.36f);
        }

        /// <summary>Four notes up, and then all of them together.</summary>
        private static float[] Fanfare()
        {
            float[] sound = Silence(1.8);
            double[] pitches = { 523, 659, 784, 1047 };
            for (int i = 0; i < pitches.Length; i++)
            {
                bool isLast = i == pitches.Length - 1;
                AddNote(sound, i * 0.13, pitches[i], 0.4, isLast ? 0.35 : 0.14, 0.006);
                AddNote(sound, i * 0.13, pitches[i] * 2, 0.1, isLast ? 0.2 : 0.08, 0.006);
            }
            foreach (double pitch in new[] { 523.0, 659, 784 }) AddNote(sound, 3 * 0.13, pitch, 0.18, 0.35, 0.03);
            return Finish(sound, 0.48f);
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
            return Finish(sound, 0.35f);
        }

        // The ambience of a small kampung. The long loops lie under everything; birds, the motorbike and the
        // tokek come now and then on their own (see Soundscape), so that they don't repeat like a machine.

        /// <summary>A little wind in the leaves, which swells and drops.</summary>
        private static float[] Day()
        {
            float[] sound = Breeze(24, 11, 650, 1.0);
            return Finish(sound, 0.08f);
        }

        /// <summary>Just after sunset: crickets near by and frogs in the wet rice fields further away.</summary>
        private static float[] Evening()
        {
            const double length = 24;
            float[] sound = Breeze(length, 17, 500, 0.06);
            var random = new Random(31);
            AddCricket(sound, random, 4300, 0.9, 0.11);
            AddCricket(sound, random, 4750, 1.4, 0.07);
            AddTrill(sound, 2900, 42, 0.007);
            // Each frog croaks a few times in a row and is then quiet for a while.
            double[] voices = { 1150, 1450, 1750 };
            for (int frog = 0; frog < voices.Length; frog++)
            {
                for (double bout = frog * 1.7 + random.NextDouble(); bout < length - 1; bout += 4.5 + random.NextDouble() * 4)
                {
                    int croaks = 2 + random.Next(4);
                    double loud = (0.07 + random.NextDouble() * 0.05) * (frog == 0 ? 1 : 0.7);
                    double gap = 0.27 + random.NextDouble() * 0.12;
                    for (int i = 0; i < croaks; i++) AddCroak(sound, bout + i * gap, voices[frog], 0.11 + 0.02 * frog, loud);
                }
            }
            return Finish(sound, 0.16f);
        }

        /// <summary>Late at night the frogs have stopped. Two crickets and very still air.</summary>
        private static float[] Night()
        {
            const double length = 20;
            float[] sound = Breeze(length, 3, 400, 0.08);
            var random = new Random(47);
            AddCricket(sound, random, 4150, 1.25, 0.1);
            AddCricket(sound, random, 4600, 2.5, 0.05);
            AddTrill(sound, 3100, 38, 0.004);
            return Finish(sound, 0.13f);
        }

        /// <summary>A sparrow on the roof: a few short chirps that fall.</summary>
        private static float[] Sparrow()
        {
            float[] sound = Silence(0.8);
            double[] starts = { 0.02, 0.17, 0.29, 0.52 };
            double[] highs = { 4600, 5100, 4400, 4900 };
            for (int i = 0; i < starts.Length; i++)
            {
                AddGlide(sound, starts[i], 0.055, highs[i] * 0.85, highs[i], 0.25, 0.04);
                AddGlide(sound, starts[i] + 0.035, 0.045, highs[i], highs[i] * 0.68, 0.22, 0.04);
            }
            return Finish(sound, 0.12f);
        }

        /// <summary>A bulbul (kutilang): one short, lively phrase.</summary>
        private static float[] Bulbul()
        {
            float[] sound = Silence(1.1);
            AddGlide(sound, 0.02, 0.09, 2300, 2700, 0.4, 0.2);
            AddGlide(sound, 0.16, 0.08, 1900, 2000, 0.35, 0.2);
            AddGlide(sound, 0.29, 0.11, 2500, 3100, 0.45, 0.2);
            AddGlide(sound, 0.45, 0.07, 2900, 2400, 0.35, 0.2);
            AddGlide(sound, 0.56, 0.22, 3000, 2100, 0.45, 0.2);
            return Finish(sound, 0.12f);
        }

        /// <summary>The zebra dove (perkutut) that many houses in Java keep: "hoor ... ke-te-kung".</summary>
        private static float[] Dove()
        {
            float[] sound = Silence(2.4);
            for (double start = 0.05; start < 1.5; start += 1.15)
            {
                // The first sound rolls a little.
                AddGlide(sound, start, 0.24, 760, 900, 0.3, 0.08, 26);
                AddGlide(sound, start + 0.33, 0.07, 1000, 1020, 0.4, 0.08);
                AddGlide(sound, start + 0.45, 0.07, 1000, 1020, 0.4, 0.08);
                AddGlide(sound, start + 0.58, 0.26, 930, 820, 0.5, 0.08);
            }
            return Finish(sound, 0.11f);
        }

        /// <summary>A small motorbike that passes a few streets away.</summary>
        private static float[] Motorbike()
        {
            const double length = 9;
            float[] sound = Silence(length);
            var random = new Random(23);
            double cycle = 1, since = 0, strength = 1;
            for (int i = 0; i < sound.Length; i++)
            {
                double time = i / (double)Rate;
                // Faster while it comes, and lower once it has passed (the Doppler effect).
                double speed = 40 + 9 * Math.Min(1, time / 4) - 7 * Ramp(time, 4.2, 5.6);
                cycle += speed / Rate;
                if (cycle >= 1) { cycle -= 1; since = 0; strength = 0.85 + random.NextDouble() * 0.3; }
                // One bang of the cylinder, which rings in the exhaust pipe.
                double bang = Math.Exp(-since / 0.005) * strength * (Math.Sin(2 * Math.PI * 210 * since) + 0.5 * Math.Sin(2 * Math.PI * 520 * since) + 0.35 * (random.NextDouble() * 2 - 1));
                since += 1.0 / Rate;
                double near = Swell(time, 0, length);
                sound[i] = (float)(bang * near * near);
            }
            Filter(sound, false, 1100, 0.7, false);
            return Finish(sound, 0.13f);
        }

        /// <summary>A tokek far away: a short rattle, then "to-kek" some times, each weaker and slower.</summary>
        private static float[] Gecko()
        {
            float[] sound = Silence(7.5);
            for (int i = 0; i < 9; i++) AddVoice(sound, 0.05 + i * 0.075, 0.035, 300, 290, 0.12 + i * 0.012);
            double start = 1.0, gap = 0.9;
            for (int call = 0; call < 5; call++)
            {
                double loud = call < 3 ? 0.5 : 0.5 - (call - 2) * 0.13;
                AddVoice(sound, start, 0.11, 480, 520, loud * 0.8);
                AddVoice(sound, start + 0.2, 0.3, 390, 270, loud);
                start += gap;
                gap += 0.13;
            }
            Filter(sound, false, 1700, 0.7, false);
            // A faint echo from the houses across the street.
            for (int i = sound.Length - 1; i >= Rate / 8; i--) sound[i] += sound[i - Rate / 8] * 0.18f;
            return Finish(sound, 0.15f);
        }

        /// <summary>Soft rain: a warm rushing, and in it many single drops on the roof and on the leaves.</summary>
        private static float[] Rain()
        {
            const double length = 14;
            float[] sound = Breeze(length, 61, 700, 0.6, 0.35);
            var random = new Random(67);
            // Most drops are far away and hardly heard, and a few fall close by.
            AddDrops(sound, random, (int)(length * 80), 420, 1000, 0.006, 0.16); // On the roof.
            AddDrops(sound, random, (int)(length * 90), 1700, 3400, 0.0022, 0.2); // On the leaves.
            AddDrops(sound, random, (int)(length * 2), 650, 950, 0.015, 0.1); // From the edge of the roof into a puddle.
            return Finish(sound, 0.24f);
        }

        /// <summary>Thunder far away: it only rolls, swells slowly and never cracks.</summary>
        private static float[] Thunder()
        {
            float[] sound = Noise((int)(8 * Rate), 71, 0.3);
            float[] body = (float[])sound.Clone();
            Filter(sound, false, 150, 0.7, false);
            Filter(body, true, 330, 0.8, false); // A phone's speaker can't play what is deeper.
            for (int i = 0; i < sound.Length; i++)
            {
                double time = i / (double)Rate;
                double roll = 0.8 * Swell(time, 0, 3) + Swell(time, 1.3, 2.6) + 0.55 * Swell(time, 3, 2.4) + 0.35 * Swell(time, 4.4, 3.5);
                sound[i] = (float)((sound[i] + body[i] * 0.8) * roll);
            }
            return Finish(sound, 0.18f);
        }

        /// <summary>One drop that falls from a leaf into a puddle. The bubble in it makes the pitch rise.</summary>
        private static float[] Drip()
        {
            float[] sound = Silence(0.16);
            AddNote(sound, 0, 520, 0.18, 0.012, 0.002);
            AddGlide(sound, 0.012, 0.075, 640, 1150, 0.4, 0.05);
            return Finish(sound, 0.09f);
        }

        /// <summary>After the rain: one frog calls and another one answers.</summary>
        private static float[] Frogs()
        {
            float[] sound = Silence(2.6);
            for (int i = 0; i < 4; i++) AddCroak(sound, 0.05 + i * 0.29, 1250, 0.12, 0.1);
            for (int i = 0; i < 3; i++) AddCroak(sound, 1.38 + i * 0.36, 1600, 0.14, 0.07);
            return Finish(sound, 0.11f);
        }

        /// <summary>A happy cat: soft, quick knocks deep in its throat, a little faster while it breathes in.</summary>
        private static float[] Purr()
        {
            const double length = 3.4, breath = 0.85;
            float[] sound = Silence(length);
            var random = new Random(73);
            double time = 0.02;
            while (time < length - 0.1)
            {
                double part = time / breath % 1;
                bool breathesIn = (int)(time / breath) % 2 == 1;
                double loud = (breathesIn ? 0.6 : 1) * (0.25 + 0.75 * Math.Sin(Math.PI * part)) * (0.85 + random.NextDouble() * 0.15);
                loud *= Math.Min(1, (length - time) / breath);
                double higher = breathesIn ? 1.15 : 1;
                AddDrop(sound, time, 170 * higher, 0.012, 0.5 * loud);
                AddDrop(sound, time + 0.002, 340 * higher, 0.008, 0.4 * loud);
                AddDrop(sound, time + 0.003, 610 * higher, 0.004, 0.2 * loud);
                time += (breathesIn ? 0.034 : 0.039) * (0.96 + random.NextDouble() * 0.08);
            }
            return Finish(sound, 0.16f);
        }

        /// <summary>A small cat says hello. The mouth opens and closes, so the overtones come and go.</summary>
        private static float[] Meow()
        {
            float[] sound = Silence(0.5);
            double turns = 0;
            for (int i = 0; i < sound.Length; i++)
            {
                double part = i / (double)sound.Length;
                double open = Math.Sin(Math.PI * part);
                turns += (600 + 210 * Math.Sin(Math.PI * Math.Sqrt(part))) / Rate;
                double wave = Math.Sin(2 * Math.PI * turns) + open * (0.45 * Math.Sin(4 * Math.PI * turns) + 0.3 * Math.Sin(6 * Math.PI * turns));
                sound[i] = (float)(wave * Math.Min(1, part * 7) * Math.Pow(1 - part, 0.8));
            }
            return Finish(sound, 0.075f);
        }

        /// <summary>A rooster a few houses away: "ku-ku-ru-yuuuk". The last one is long and falls.</summary>
        private static float[] Rooster()
        {
            float[] sound = Silence(2.3);
            AddVoice(sound, 0.03, 0.13, 560, 640, 0.35);
            AddVoice(sound, 0.21, 0.12, 640, 690, 0.42);
            AddVoice(sound, 0.38, 0.2, 700, 800, 0.5);
            // The long one goes up a little, stays and falls, as one breath.
            double turns = 0;
            const double start = 0.6, length = 1.05;
            for (int i = 0; i < (int)(length * Rate); i++)
            {
                double part = i / (length * Rate);
                double pitch = 800 + 110 * Math.Sin(Math.PI * Math.Min(1, part * 1.25)) - 260 * Ramp(part, 0.55, 1) + 7 * Math.Sin(2 * Math.PI * 24 * part);
                turns += pitch / Rate;
                double wave = 0.6 * Math.Sin(2 * Math.PI * turns) + 0.5 * Math.Sin(4 * Math.PI * turns) + 0.2 * Math.Sin(6 * Math.PI * turns);
                sound[(int)(start * Rate) + i] += (float)(wave * Math.Min(1, part * 14) * Math.Pow(1 - part, 0.6) * 0.42);
            }
            Filter(sound, false, 1900, 0.7, false);
            // An echo from the houses makes it far away.
            for (int i = sound.Length - 1; i >= Rate / 6; i--) sound[i] += sound[i - Rate / 6] * 0.22f;
            return Finish(sound, 0.1f);
        }

        /// <summary>A hen that talks to her chicks: some short, low clucks, and one that goes up.</summary>
        private static float[] Cluck()
        {
            float[] sound = Silence(1.5);
            double[] starts = { 0.02, 0.27, 0.46, 0.83, 1.02 };
            for (int i = 0; i < starts.Length; i++)
            {
                bool isLast = i == starts.Length - 1;
                AddVoice(sound, starts[i], isLast ? 0.13 : 0.05, isLast ? 330 : 400 + i % 2 * 30, isLast ? 470 : 290, isLast ? 0.3 : 0.4);
                AddDrop(sound, starts[i], 900, 0.004, 0.12);
            }
            Filter(sound, false, 1500, 0.7, false);
            return Finish(sound, 0.1f);
        }

        /// <summary>One gust that goes through the banana leaves and the hedges.</summary>
        private static float[] Leaves()
        {
            const double length = 5.5;
            float[] sound = Noise((int)(length * Rate), 83, 1);
            Filter(sound, true, 1500, 0.5, false);
            Filter(sound, false, 2600, 0.7, false);
            for (int i = 0; i < sound.Length; i++)
            {
                double time = i / (double)Rate;
                double gust = 0.7 * Swell(time, 0, 3.6) + Swell(time, 1.4, 4);
                // The leaves touch each other, so it rustles.
                double rustle = 0.72 + 0.16 * Math.Sin(2 * Math.PI * 6.3 * time + 2 * Math.Sin(time * 5)) + 0.12 * Math.Sin(2 * Math.PI * 10.7 * time);
                sound[i] *= (float)(gust * rustle);
            }
            return Finish(sound, 0.085f);
        }

        /// <summary>The engine of a small motorbike, which goes on and on. GameSounds makes it faster and louder.</summary>
        private static float[] Engine()
        {
            const double length = 2;
            const int bangs = 88;
            float[] sound = Silence(length);
            var random = new Random(89);
            for (int i = 0; i < bangs; i++)
            {
                double at = i * length / bangs, strong = 0.85 + random.NextDouble() * 0.3;
                AddDrop(sound, at, 195, 0.007, 0.6 * strong);
                AddDrop(sound, at, 430, 0.004, 0.32 * strong);
                AddDrop(sound, at + 0.001, 780 + random.NextDouble() * 120, 0.002, 0.16 * strong);
            }
            Filter(sound, false, 1000, 0.7, true);
            return Finish(sound, 0.12f);
        }

        /// <summary>The bell of a becak, twice: a small hammer runs around in a metal cup.</summary>
        private static float[] BikeBell()
        {
            float[] sound = Silence(1.7);
            for (int ring = 0; ring < 2; ring++)
            {
                for (int i = 0; i < 8; i++)
                {
                    double at = ring * 0.5 + i * 0.036, loud = 0.5 + 0.06 * i;
                    AddNote(sound, at, 2210, 0.3 * loud, 0.13, 0.002);
                    AddNote(sound, at, 2790, 0.2 * loud, 0.09, 0.002);
                    AddNote(sound, at, 4630, 0.06 * loud, 0.03, 0.002);
                }
            }
            return Finish(sound, 0.085f);
        }

        /// <summary>The seller taps a spoon on a bowl, so that everybody knows the food is coming: "ting, ting-ting".</summary>
        private static float[] Bowl()
        {
            float[] sound = Silence(1.4);
            double[] starts = { 0.01, 0.34, 0.5, 0.84 };
            for (int i = 0; i < starts.Length; i++)
            {
                double loud = i == 1 ? 0.32 : 0.45;
                AddNote(sound, starts[i], 1690, loud, 0.07, 0.002);
                AddNote(sound, starts[i], 2745, loud * 0.45, 0.045, 0.002);
                AddNote(sound, starts[i], 4310, loud * 0.12, 0.02, 0.002);
            }
            return Finish(sound, 0.09f);
        }

        /// <summary>A vehicle bumps into the owner, as in a cartoon: a soft pillow, and then a small spring that bounces out.</summary>
        private static float[] Bump()
        {
            float[] sound = Silence(0.75);
            AddGlide(sound, 0, 0.16, 190, 85, 0.6, 0.25);
            AddNote(sound, 0, 118, 0.5, 0.05, 0.004);
            for (int i = 0; i < 4; i++) AddGlide(sound, 0.13 + i * 0.12, 0.1, 235 + i * 45, 330 + i * 55, 0.26 / (i + 1), 0.3);
            return Finish(sound, 0.17f);
        }

        /// <summary>The tap in the yard: a thin stream that splashes on the hands and into the bowl.</summary>
        private static float[] HandWater()
        {
            const double length = 3;
            float[] sound = Breeze(length, 97, 1500, 0.5, 0.2);
            var random = new Random(101);
            AddDrops(sound, random, (int)(length * 60), 700, 1900, 0.006, 0.22);
            AddDrops(sound, random, (int)(length * 7), 380, 620, 0.016, 0.2); // It gurgles.
            return Finish(sound, 0.17f);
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

        /// <summary>Like AddTone, but the note may start more softly, over "attack" seconds.</summary>
        private static void AddNote(float[] sound, double start, double pitch, double loud, double fades, double attack)
        {
            int from = (int)(start * Rate);
            int count = Math.Min(sound.Length - from, (int)((attack + fades * 8) * Rate));
            for (int i = 0; i < count; i++)
            {
                double time = i / (double)Rate;
                sound[from + i] += (float)(Math.Sin(2 * Math.PI * pitch * time) * Math.Exp(-time / fades) * Math.Min(1, time / attack) * loud);
            }
        }

        /// <summary>A whistled note that slides from one pitch to another. "second" adds the octave; "roll" makes it flutter.</summary>
        private static void AddGlide(float[] sound, double start, double seconds, double from, double to, double loud, double second, double roll = 0)
        {
            int at = (int)(start * Rate);
            int count = (int)(seconds * Rate);
            double turns = 0;
            for (int i = 0; i < count; i++)
            {
                double part = i / (double)count;
                turns += (from + (to - from) * part) / Rate;
                double flutter = roll > 0 ? 0.6 + 0.4 * Math.Cos(2 * Math.PI * roll * i / Rate) : 1;
                double wave = Math.Sin(2 * Math.PI * turns) + second * Math.Sin(4 * Math.PI * turns);
                sound[at + i] += (float)(wave * Math.Sqrt(Math.Sin(Math.PI * part)) * Math.Sin(Math.PI * part) * flutter * loud);
            }
        }

        /// <summary>A throaty syllable of the tokek: a low pitch with many overtones.</summary>
        private static void AddVoice(float[] sound, double start, double seconds, double from, double to, double loud)
        {
            double[] overtones = { 0.35, 0.8, 1.0, 0.5, 0.25, 0.1 };
            int at = (int)(start * Rate);
            int count = (int)(seconds * Rate);
            double turns = 0;
            for (int i = 0; i < count; i++)
            {
                double part = i / (double)count;
                turns += (from + (to - from) * part) / Rate;
                double wave = 0;
                for (int k = 0; k < overtones.Length; k++) wave += overtones[k] * Math.Sin(2 * Math.PI * (k + 1) * turns);
                double shape = Math.Min(1, part * 8) * Math.Min(1, (1 - part) * 2.5);
                sound[at + i] += (float)(wave * shape * loud * 0.4);
            }
        }

        // The next five go round the end of a loop to its beginning, so that the loop has no seam.

        /// <summary>A cricket: chirps of four quick pulses, not quite regular.</summary>
        private static void AddCricket(float[] sound, Random random, double pitch, double pause, double loud)
        {
            double seconds = sound.Length / (double)Rate;
            int chirps = (int)(seconds / pause);
            for (int chirp = 0; chirp < chirps; chirp++)
            {
                double start = (chirp + random.NextDouble() * 0.25) * seconds / chirps + random.NextDouble() * 0.02;
                double softer = loud * (0.75 + random.NextDouble() * 0.25);
                for (int pulse = 0; pulse < 4; pulse++)
                {
                    int at = (int)((start + pulse * 0.032) * Rate);
                    int count = (int)(0.018 * Rate);
                    for (int i = 0; i < count; i++)
                    {
                        double shape = Math.Sin(Math.PI * i / count);
                        sound[(at + i) % sound.Length] += (float)(Math.Sin(2 * Math.PI * pitch * i / Rate) * shape * shape * softer * (pulse == 0 ? 0.6 : 1));
                    }
                }
            }
        }

        /// <summary>The thin, unbroken trill of small crickets further away.</summary>
        private static void AddTrill(float[] sound, double pitch, double pulses, double loud)
        {
            double seconds = sound.Length / (double)Rate;
            // Whole numbers of waves in the loop.
            pitch = Math.Round(pitch * seconds) / seconds;
            pulses = Math.Round(pulses * seconds) / seconds;
            for (int i = 0; i < sound.Length; i++)
            {
                double time = i / (double)Rate;
                double pulse = Math.Max(0, Math.Sin(2 * Math.PI * pulses * time));
                double slowly = 0.65 + 0.35 * Math.Sin(2 * Math.PI * 3 * time / seconds);
                sound[i] += (float)(Math.Sin(2 * Math.PI * pitch * time) * pulse * slowly * loud);
            }
        }

        /// <summary>One croak: a fast row of little knocks in the frog's throat.</summary>
        private static void AddCroak(float[] sound, double start, double pitch, double seconds, double loud)
        {
            int at = (int)(start * Rate);
            int count = (int)(seconds * Rate);
            int knock = Rate / 65;
            for (int i = 0; i < count; i++)
            {
                double since = (i % knock) / (double)Rate;
                double wave = Math.Sin(2 * Math.PI * pitch * since) * Math.Exp(-since / 0.004) * Math.Min(1, since / 0.001);
                sound[(at + i) % sound.Length] += (float)(wave * Math.Sin(Math.PI * i / count) * loud);
            }
        }

        /// <summary>A drop or knock that rings very shortly. Each number follows from the last two, which is much quicker than a sine for each.</summary>
        private static void AddDrop(float[] sound, double start, double pitch, double fades, double loud)
        {
            int at = (int)(start * Rate);
            int count = (int)(fades * 7 * Rate);
            double shrinks = Math.Exp(-1 / (fades * Rate)), angle = 2 * Math.PI * pitch / Rate;
            double byLast = 2 * shrinks * Math.Cos(angle), byOneBefore = shrinks * shrinks;
            double before = 0, last = shrinks * Math.Sin(angle) * loud;
            for (int i = 1; i < count; i++)
            {
                sound[(at + i) % sound.Length] += (float)last;
                double next = byLast * last - byOneBefore * before;
                before = last;
                last = next;
            }
        }

        private static void AddDrops(float[] sound, Random random, int count, double lowest, double highest, double fades, double loudest)
        {
            double seconds = sound.Length / (double)Rate;
            for (int i = 0; i < count; i++)
            {
                double near = random.NextDouble();
                near *= near * near;
                double start = (i + random.NextDouble()) * seconds / count;
                AddDrop(sound, start, lowest + (highest - lowest) * random.NextDouble(), fades * (0.7 + random.NextDouble() * 0.6), loudest * (0.08 + 0.92 * near));
            }
        }

        /// <summary>Soft rushing around one pitch, with slow gusts, whose end flows into its beginning.</summary>
        private static float[] Breeze(double seconds, int seed, double pitch, double loud, double gusts = 1)
        {
            float[] sound = Noise((int)(seconds * Rate), seed, 1);
            Filter(sound, true, pitch, 0.5, true);
            Filter(sound, false, pitch * 2.5, 0.7, true); // Without it, it hisses.
            for (int i = 0; i < sound.Length; i++)
            {
                double part = i / (double)sound.Length;
                double gust = 0.65 + gusts * (0.25 * Math.Sin(2 * Math.PI * 2 * part) + 0.1 * Math.Sin(2 * Math.PI * (5 * part + 0.3)));
                sound[i] *= (float)(gust * loud * 0.3);
            }
            return sound;
        }

        /// <summary>
        /// Takes away the high part of a sound, or with "band" everything far from one pitch.
        /// "isLoop" runs once beforehand, so that the filter is already moving when the loop begins again.
        /// </summary>
        private static void Filter(float[] sound, bool band, double pitch, double sharp, bool isLoop)
        {
            double angle = 2 * Math.PI * pitch / Rate, alpha = Math.Sin(angle) / (2 * sharp), cos = Math.Cos(angle);
            double a0 = 1 + alpha, a1 = -2 * cos / a0, a2 = (1 - alpha) / a0;
            double b0 = (band ? alpha : (1 - cos) / 2) / a0, b1 = (band ? 0 : 1 - cos) / a0, b2 = (band ? -alpha : (1 - cos) / 2) / a0;
            double x1 = 0, x2 = 0, y1 = 0, y2 = 0;
            for (int pass = isLoop ? 0 : 1; pass < 2; pass++)
            {
                for (int i = 0; i < sound.Length; i++)
                {
                    double x = sound[i], y = b0 * x + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2;
                    x2 = x1; x1 = x; y2 = y1; y1 = y;
                    if (pass == 1) sound[i] = (float)y;
                }
            }
        }

        /// <summary>0 before "from", 1 after "to", and straight in between.</summary>
        internal static double Ramp(double value, double from, double to) => Math.Max(0, Math.Min(1, (value - from) / (to - from)));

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

        /// <summary>Centres the wave on zero and makes the loudest moment exactly this loud.</summary>
        private static float[] Finish(float[] sound, float loudest)
        {
            double sum = 0;
            foreach (float value in sound) sum += value;
            float middle = (float)(sum / sound.Length);
            for (int i = 0; i < sound.Length; i++) sound[i] -= middle;
            float highest = 0;
            foreach (float value in sound) highest = Math.Max(highest, Math.Abs(value));
            float factor = highest > 0 ? loudest / highest : 0;
            for (int i = 0; i < sound.Length; i++) sound[i] *= factor;
            return sound;
        }
    }

    /// <summary>Which ambience belongs to which time of day. GameSounds does the playing.</summary>
    public static class Soundscape
    {
        public static readonly SoundKind[] Loops = { SoundKind.Day, SoundKind.Evening, SoundKind.Night };

        public static readonly SoundKind[] Visitors = { SoundKind.Sparrow, SoundKind.Bulbul, SoundKind.Dove, SoundKind.Motorbike, SoundKind.Gecko, SoundKind.Frogs, SoundKind.Rooster, SoundKind.Leaves };

        /// <summary>From 0 to 1: how much of a long loop is heard at this minute of the day. One fades into the next, and together they are always 1.</summary>
        public static float LoopLevel(SoundKind kind, int minute)
        {
            switch (kind)
            {
                case SoundKind.Day: return (float)(Between(minute, 5, 6.5) * (1 - Between(minute, 17.5, 18.75)));
                case SoundKind.Evening: return (float)(Between(minute, 17.5, 18.75) * (1 - Between(minute, 21, 22.5)));
                case SoundKind.Night: return (float)Math.Max(Between(minute, 21, 22.5), 1 - Between(minute, 5, 6.5));
                default: return 0f;
            }
        }

        /// <summary>From 0 to 1: how much of a long loop is left in the rain.</summary>
        public static float LoopInRain(SoundKind kind, float rain) => 1f - rain * (kind == SoundKind.Day ? 0.7f : 0.8f);

        /// <summary>Like the other Pause, but in the rain nobody comes. After it, in the evening, the frogs do.</summary>
        public static float Pause(SoundKind kind, int minute, RainSound rain)
        {
            if (kind == SoundKind.Frogs) return rain.IsFresh && LoopLevel(SoundKind.Evening, minute) > 0.3f ? 6 : 0;
            return rain.Level > 0.1f ? 0 : Pause(kind, minute);
        }

        /// <summary>How many seconds usually pass between two visits of a bird, the motorbike or the tokek. 0 means not at this hour.</summary>
        public static float Pause(SoundKind kind, int minute)
        {
            double hour = minute / 60.0;
            switch (kind)
            {
                case SoundKind.Sparrow: return hour >= 5.25 && hour < 9.5 ? 7 : hour >= 9.5 && hour < 17.5 ? 25 : 0;
                case SoundKind.Bulbul: return hour >= 5.5 && hour < 9.5 ? 13 : hour >= 15 && hour < 17.5 ? 35 : 0;
                case SoundKind.Dove: return hour >= 6 && hour < 10 ? 24 : hour >= 10 && hour < 16.5 ? 55 : 0;
                case SoundKind.Motorbike: return hour >= 6 && hour < 18 ? 55 : hour >= 18 && hour < 21.5 ? 80 : 0;
                case SoundKind.Gecko: return hour >= 19 || hour < 4.5 ? 100 : 0;
                case SoundKind.Rooster: return hour >= 4.5 && hour < 7 ? 26 : hour >= 7 && hour < 9 ? 80 : 0;
                case SoundKind.Leaves: return hour >= 7 && hour < 18 ? 42 : hour >= 18 && hour < 23 ? 95 : 0;
                default: return 0;
            }
        }

        private static double Between(int minute, double fromHour, double toHour) => SoundMaker.Ramp(minute, fromHour * 60, toHour * 60);
    }
}
