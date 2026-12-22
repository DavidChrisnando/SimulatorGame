using System;
using System.Collections.Generic;

namespace HotelJuragan.Core
{
    /// <summary>
    /// All words the player reads, from Data/Texts.txt. Each line there is "id = words".
    /// Write \n for a new line and {0} where the game fills in a value.
    /// </summary>
    public sealed class GameTexts
    {
        private readonly Dictionary<string, string> texts = new Dictionary<string, string>();

        public GameTexts(string file)
        {
            foreach (string rawLine in file.Split('\n'))
            {
                string line = rawLine.Trim();
                if (line == "" || line.StartsWith("#")) continue;
                int split = line.IndexOf('=');
                if (split < 1) throw new FormatException("Texts.txt has a line without 'id = words': " + line);
                string id = line.Substring(0, split).Trim();
                if (texts.ContainsKey(id)) throw new FormatException("Texts.txt has this id twice: " + id);
                texts.Add(id, line.Substring(split + 1).Trim().Replace("\\n", "\n"));
            }
        }

        public bool Has(string id) => texts.ContainsKey(id);

        /// <summary>A missing text shows its id in brackets, so it is easy to spot and never stops the game.</summary>
        public string Get(string id, params object[] values)
        {
            if (!texts.TryGetValue(id, out string text)) return "[" + id + "]";
            return values.Length == 0 ? text : string.Format(text, values);
        }

        /// <summary>A moment on the game clock, such as "Sabtu, Hari 6 · 16.20".</summary>
        public string DayAndTime(long minute)
        {
            int day = GameClock.DayOf(minute);
            return Get("clock", Get("day." + ((day - 1) % 7 + 1)), day, GameClock.FormatTime(minute));
        }
    }
}
