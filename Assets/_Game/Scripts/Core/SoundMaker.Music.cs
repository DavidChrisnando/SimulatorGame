using System;

namespace HotelJuragan.Core
{
    /// <summary>
    /// The music of the game. All melodies were made for it. Every piece has 32 beats of 0.4 seconds, as long as the moves in
    /// CozyMoves.hlsl, so the steps and claps of the people fit. Song and Guitar have the same chords and can sound together.
    /// </summary>
    public static partial class SoundMaker
    {
        /// <summary>MOVE_SECONDS in CozyMoves.hlsl.</summary>
        public const double MusicSeconds = 12.8;
        private const double Beat = 0.4;
        private const int BeatsInBar = 4;

        public static bool IsMusic(SoundKind kind) => kind >= SoundKind.Song && kind <= SoundKind.Guitar;

        // One note: the beat on which it starts, how many beats it lasts, and its pitch, where 60 is the C in the middle of a piano and
        // each half step is 1 more. All of them use the five notes G, A, B, D and E.

        // The long notes come while the singer reaches out to the people.
        private static readonly double[,] SongNotes =
        {
            { 0.5, 1, 62 }, { 1.5, 1, 67 }, { 2.5, 1.5, 69 }, { 4, 4.5, 71 }, { 9, 1, 69 }, { 10, 1, 67 }, { 11, 0.8, 69 }, { 12, 2.8, 64 },
            { 16.5, 1, 67 }, { 17.5, 1, 69 }, { 18.5, 1.3, 71 }, { 20, 4, 74 }, { 24.5, 1, 71 }, { 25.5, 1, 69 }, { 26.5, 1, 64 }, { 27.5, 0.7, 69 }, { 28.3, 2.7, 67 },
        };

        private static readonly double[,] DanceNotes =
        {
            { 0, 0.5, 79 }, { 0.5, 0.5, 76 }, { 1, 0.5, 79 }, { 2, 0.5, 81 }, { 2.5, 0.5, 79 }, { 3, 1, 76 },
            { 4, 0.5, 74 }, { 4.5, 0.5, 76 }, { 5, 0.5, 79 }, { 6, 1, 76 }, { 7, 0.5, 74 }, { 7.5, 0.5, 71 },
            { 8, 0.5, 76 }, { 8.5, 0.5, 74 }, { 9, 0.5, 76 }, { 10, 0.5, 79 }, { 10.5, 0.5, 76 }, { 11, 1, 74 },
            { 12, 0.5, 71 }, { 12.5, 0.5, 74 }, { 13, 0.5, 69 }, { 14, 1.5, 71 },
            { 16, 0.5, 79 }, { 16.5, 0.5, 76 }, { 17, 0.5, 79 }, { 18, 0.5, 83 }, { 18.5, 0.5, 81 }, { 19, 1, 79 },
            { 20, 0.5, 81 }, { 20.5, 0.5, 79 }, { 21, 0.5, 76 }, { 22, 1, 79 }, { 23, 0.5, 76 }, { 23.5, 0.5, 74 },
            { 24, 0.5, 71 }, { 24.5, 0.5, 74 }, { 25, 0.5, 76 }, { 26, 0.5, 74 }, { 26.5, 0.5, 71 }, { 27, 1, 69 },
            { 28, 0.5, 71 }, { 28.5, 0.5, 69 }, { 29, 0.5, 71 }, { 30, 1.5, 67 },
        };

        // First it climbs whenever the arms go up, and then it swings to one side and the other.
        private static readonly double[,] SenamNotes =
        {
            { 0, 0.5, 67 }, { 1, 0.5, 69 }, { 2, 0.5, 71 }, { 3, 0.5, 74 }, { 4, 1.5, 79 }, { 6, 0.5, 76 }, { 7, 0.5, 74 },
            { 8, 0.5, 69 }, { 9, 0.5, 71 }, { 10, 0.5, 74 }, { 11, 0.5, 76 }, { 12, 1.5, 81 }, { 14, 0.5, 79 }, { 15, 0.5, 76 },
            { 16, 0.5, 74 }, { 16.5, 0.5, 76 }, { 17, 1, 79 }, { 18.5, 0.5, 79 }, { 19, 1, 76 }, { 20, 0.5, 71 }, { 20.5, 0.5, 74 }, { 21, 1, 76 }, { 22.5, 0.5, 76 }, { 23, 1, 74 },
            { 24, 0.5, 74 }, { 24.5, 0.5, 76 }, { 25, 1, 79 }, { 26.5, 0.5, 81 }, { 27, 1, 79 }, { 28, 0.5, 76 }, { 29, 0.5, 74 }, { 30, 1.3, 67 },
        };

        // One row for each bar: the bass, and three notes above it.
        private static readonly int[,] SongChords =
        {
            { 43, 59, 62, 67 }, { 40, 59, 64, 67 }, { 48, 60, 64, 67 }, { 45, 60, 64, 69 },
            { 43, 59, 62, 67 }, { 47, 59, 62, 67 }, { 50, 57, 62, 66 }, { 43, 59, 62, 67 },
        };

        private static readonly int[] DanceBass = { 43, 52, 45, 47, 43, 52, 50, 43 };
        private static readonly int[] SenamBass = { 43, 43, 50, 50, 48, 43, 50, 43 };

        /// <summary>Someone hums with closed lips.</summary>
        private static float[] Song()
        {
            float[] sound = Silence(MusicSeconds);
            // Pitch and loudness follow the notes a little late, so one flows into the next.
            double pitch = Pitch(SongNotes[0, 2]), loud = 0, turns = 0;
            double slide = 1 - Math.Exp(-1 / (0.035 * Rate)), swell = 1 - Math.Exp(-1 / (0.05 * Rate));
            int note = 0;
            for (int i = 0; i < sound.Length; i++)
            {
                double beat = i / (Beat * Rate);
                while (note + 1 < SongNotes.GetLength(0) && beat >= SongNotes[note + 1, 0]) note++;
                double into = beat - SongNotes[note, 0], left = SongNotes[note, 1] - into;
                pitch += (Pitch(SongNotes[note, 2]) - pitch) * slide;
                double wanted = into < 0 || left < 0 ? 0 : (into < 0.12 ? 0.55 : 1) * Math.Min(1, 0.35 + left);
                loud += (wanted - loud) * swell;
                // Long notes begin to tremble.
                double tremble = 0.007 * Ramp(into, 1, 2.2) * Math.Sin(2 * Math.PI * 5.1 * i / Rate);
                turns += pitch * (1 + tremble) / Rate;
                double angle = 2 * Math.PI * turns;
                sound[i] = (float)(loud * (Math.Sin(angle) + (0.3 + 0.12 * loud) * Math.Sin(2 * angle) + 0.13 * Math.Sin(3 * angle) + 0.05 * Math.Sin(4 * angle)));
            }
            AddRoom(sound, 0.16);
            return Finish(sound, 0.12f);
        }

        /// <summary>A light kendang and a wooden melody like a gambang. The deep taps fall when the hips are out at the side.</summary>
        private static float[] Dance()
        {
            float[] sound = Silence(MusicSeconds);
            AddWood(sound, DanceNotes, 0.55);
            for (int bar = 0; bar < DanceBass.Length; bar++)
            {
                double at = bar * BeatsInBar;
                AddBass(sound, at + 1, DanceBass[bar], 0.42);
                AddBass(sound, at + 3, DanceBass[bar] + (bar % 2 == 0 ? 7 : 0), 0.34);
                AddKendang(sound, at + 1, true, 0.6);
                AddKendang(sound, at + 3, true, 0.55);
                AddKendang(sound, at, false, 0.2);
                AddKendang(sound, at + 1.5, false, 0.16);
                AddKendang(sound, at + 2, false, 0.24);
                AddKendang(sound, at + 2.5, false, 0.14);
                if (bar % 2 == 1) for (int i = 0; i < 3; i++) AddKendang(sound, at + 3.25 + i * 0.25, false, 0.11 + 0.04 * i);
            }
            Filter(sound, false, 4200, 0.7, true);
            AddRoom(sound, 0.1);
            return Finish(sound, 0.21f);
        }

        /// <summary>The loudspeaker of the morning exercise: a cheerful pipe, a bouncing bass and claps.</summary>
        private static float[] Senam()
        {
            float[] sound = Silence(MusicSeconds);
            AddPipe(sound, SenamNotes, 0.3);
            var random = new Random(103);
            for (int bar = 0; bar < SenamBass.Length; bar++)
            {
                double at = bar * BeatsInBar;
                for (int half = 0; half < 2; half++)
                {
                    AddKendang(sound, at + half * 2, true, 0.5);
                    AddBass(sound, at + half * 2, SenamBass[bar], 0.4);
                    AddPluck(sound, at + half * 2 + 1, SenamBass[bar] + 16, 0.12, 0.12);
                    AddPluck(sound, at + half * 2 + 1, SenamBass[bar] + 19, 0.12, 0.12);
                    AddClap(sound, random, at + half * 2 + 1, 0.34);
                }
                if (bar % 4 == 3) AddClap(sound, random, at + 3.5, 0.26);
            }
            Filter(sound, false, 3800, 0.7, true);
            AddRoom(sound, 0.09);
            return Finish(sound, 0.21f);
        }

        /// <summary>Picked with the fingers: the thumb plays the bass, and the others go up and down the chord.</summary>
        private static float[] Guitar()
        {
            int[] fingers = { 0, 2, 1, 3, 0, 2, 3, 1 };
            float[] sound = Silence(MusicSeconds);
            var random = new Random(107);
            for (int bar = 0; bar < SongChords.GetLength(0); bar++)
            {
                for (int i = 0; i < fingers.Length; i++)
                {
                    double at = bar * BeatsInBar + i * 0.5 + random.NextDouble() * 0.03; // Nobody plays like a machine.
                    int pitch = SongChords[bar, fingers[i]];
                    bool isThumb = fingers[i] == 0;
                    if (isThumb && i > 0) pitch += 7;
                    AddPluck(sound, at, pitch, (isThumb ? 0.5 : 0.34) * (0.85 + random.NextDouble() * 0.15), isThumb ? 0.9 : 0.7);
                }
            }
            Filter(sound, false, 3200, 0.7, true);
            AddRoom(sound, 0.12);
            return Finish(sound, 0.2f);
        }

        // The instruments. All of them go round the end of the loop to its beginning.

        private static double Pitch(double note) => 440 * Math.Pow(2, (note - 69) / 12);

        /// <summary>A string: a short scratch that runs around in it and gets softer and duller each time.</summary>
        private static void AddPluck(float[] sound, double beat, int note, double loud, double fades)
        {
            double around = Rate / Pitch(note) - 0.5; // The averaging below takes half a step.
            int size = (int)around;
            double rest = around - size;
            var random = new Random(note);
            var wave = new double[size + 1];
            double before = 0;
            for (int i = 0; i < wave.Length; i++) wave[i] = before += (random.NextDouble() * 2 - 1 - before) * 0.25;
            double middle = 0;
            foreach (double value in wave) middle += value / wave.Length;
            for (int i = 0; i < wave.Length; i++) wave[i] -= middle;
            double keeps = Math.Exp(-1 / (fades * Pitch(note)));
            int at = (int)(beat * Beat * Rate), count = (int)(fades * 4 * Rate), place = 0;
            double last = 0;
            for (int i = 0; i < count; i++)
            {
                double newest = wave[place];
                int next = place + 1 == wave.Length ? 0 : place + 1;
                double late = newest + (wave[next] - newest) * (1 - rest);
                wave[place] = (late + last) * 0.5 * keeps;
                last = late;
                place = next;
                double shape = Math.Min(1, i / (0.0015 * Rate)) * Math.Min(1, (count - i) / (0.1 * Rate));
                sound[(at + i) % sound.Length] += (float)(newest * shape * loud);
            }
        }

        /// <summary>Wooden bars that are struck softly.</summary>
        private static void AddWood(float[] sound, double[,] notes, double loud)
        {
            for (int i = 0; i < notes.GetLength(0); i++)
            {
                double at = notes[i, 0] * Beat, pitch = Pitch(notes[i, 2]);
                double strong = loud * (notes[i, 0] % 1 == 0 ? 1 : 0.75);
                AddDrop(sound, at, pitch, 0.13, 0.5 * strong);
                AddDrop(sound, at, pitch / 2, 0.16, 0.4 * strong); // The hollow wood below.
                AddDrop(sound, at, pitch * 3.93, 0.018, 0.13 * strong);
            }
        }

        private static void AddBass(float[] sound, double beat, int note, double loud)
        {
            double pitch = Pitch(note);
            AddDrop(sound, beat * Beat, pitch, 0.16, 0.4 * loud);
            AddDrop(sound, beat * Beat, pitch * 2, 0.13, 0.5 * loud); // A phone hardly plays the lowest.
            AddDrop(sound, beat * Beat, pitch * 3, 0.06, 0.2 * loud);
        }

        /// <summary>The big side of the drum says "dung", and the small one "tak".</summary>
        private static void AddKendang(float[] sound, double beat, bool isDeep, double loud)
        {
            double at = beat * Beat;
            if (isDeep)
            {
                AddDrop(sound, at, 118, 0.09, 0.4 * loud);
                AddDrop(sound, at, 205, 0.06, 0.55 * loud);
                AddDrop(sound, at, 330, 0.025, 0.4 * loud);
                return;
            }
            AddDrop(sound, at, 520, 0.022, 0.6 * loud);
            AddDrop(sound, at, 930, 0.012, 0.5 * loud);
            AddDrop(sound, at, 1720, 0.005, 0.35 * loud);
        }

        /// <summary>A few people clap, not all of them at exactly the same time.</summary>
        private static void AddClap(float[] sound, Random random, double beat, double loud)
        {
            for (int hands = 0; hands < 4; hands++)
            {
                int at = (int)((beat * Beat + random.NextDouble() * 0.018) * Rate), count = (int)(0.07 * Rate);
                double before = 0, slow = 0;
                for (int i = 0; i < count; i++)
                {
                    // Rushing without its highest and its deepest part.
                    before += (random.NextDouble() * 2 - 1 - before) * 0.5;
                    slow += (before - slow) * 0.18;
                    double shape = Math.Min(1, i / 12.0) * Math.Exp(-i / (0.011 * Rate));
                    sound[(at + i) % sound.Length] += (float)((before - slow) * shape * loud);
                }
            }
        }

        /// <summary>A small organ pipe, round and bright.</summary>
        private static void AddPipe(float[] sound, double[,] notes, double loud)
        {
            for (int note = 0; note < notes.GetLength(0); note++)
            {
                double pitch = Pitch(notes[note, 2]), seconds = notes[note, 1] * Beat + 0.05;
                int at = (int)(notes[note, 0] * Beat * Rate), count = (int)(seconds * Rate);
                for (int i = 0; i < count; i++)
                {
                    double time = i / (double)Rate, angle = 2 * Math.PI * pitch * time;
                    double shape = Math.Min(1, time / 0.018) * Math.Min(1, (seconds - time) / 0.06) * (0.7 + 0.3 * Math.Exp(-time / 0.1));
                    double wave = Math.Sin(angle) + 0.28 * Math.Sin(2 * angle) + 0.16 * Math.Sin(3 * angle);
                    sound[(at + i) % sound.Length] += (float)(wave * shape * loud * 0.5);
                }
            }
        }

        /// <summary>Two soft echoes, as if there were walls near by.</summary>
        private static void AddRoom(float[] sound, double loud)
        {
            var dry = (float[])sound.Clone();
            int near = (int)(0.083 * Rate), far = (int)(0.197 * Rate);
            for (int i = 0; i < sound.Length; i++)
            {
                sound[i] += (float)(loud * (dry[(i - near + dry.Length) % dry.Length] + 0.6 * dry[(i - far + dry.Length) % dry.Length]));
            }
        }
    }
}
