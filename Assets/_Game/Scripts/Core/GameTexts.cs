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

        /// <summary>How many lines there are with this id and a number behind it: id.1, id.2 and so on.</summary>
        public int CountLines(string id)
        {
            int count = 0;
            while (Has($"{id}.{count + 1}")) count++;
            return count;
        }

        /// <summary>What cools this room: "Kipas" or "AC".</summary>
        /// <summary>What the next step of building a room adds.</summary>
        public string StageName(Room room) => Get((RoomPlan.Of(room.Number).Floor > 0 ? "stage.up." : "stage.") + (room.StagesPaid + 1));

        public string Cooling(Room room) => Get(room.HasAc ? "cooling.ac" : "cooling.fan");

        /// <summary>The mattress of a room that has at least the soft one.</summary>
        public string Bed(Room room) => Get(room.Bed == RoomExtras.PremiumBed ? "room.bed.3" : room.Bed == RoomExtras.SpringBed ? "room.bed.2" : "room.bed.1");

        /// <summary>The same as "its fan" or "its AC", at the start of a sentence.</summary>
        public string ItsCooling(Room room) => Get(room.HasAc ? "cooling.its_ac" : "cooling.its_fan");

        /// <summary>The same number always gives the same name.</summary>
        public string GuestName(int guestNumber)
        {
            return CountLines("guest.name") == 0 ? "[guest.name]" : Get("guest.name." + NameNumber(guestNumber));
        }

        /// <summary>Which of the names in Texts.txt this guest has, counted from 1. Many guests share one, and with it one story.</summary>
        public int NameNumber(int guestNumber) => guestNumber % Math.Max(1, CountLines("guest.name")) + 1;

        /// <summary>What Bu Sri's customer at this place ordered today.</summary>
        public string OrderedItem(int day, int place) => Get("warung.item." + ((day + place) % Math.Max(1, CountLines("warung.item")) + 1));

        /// <summary>True for names that start with Bu or Mbak.</summary>
        public bool IsWoman(int guestNumber)
        {
            string name = GuestName(guestNumber);
            return name.StartsWith("Bu ") || name.StartsWith("Mbak ");
        }

        /// <summary>Celebrations take turns through the names in Texts.txt.</summary>
        public string EventName(int number)
        {
            int count = CountLines("event.name");
            return count == 0 ? "[event.name]" : Get("event.name." + ((number - 1) % count + 1));
        }

        /// <summary>A moment on the game clock, such as "Sabtu, Hari 6 · 16.20".</summary>
        public string DayAndTime(long minute)
        {
            int day = GameClock.DayOf(minute);
            return Get("clock", DayName(day), day, GameClock.FormatTime(minute));
        }

        /// <summary>Day 1 is the first day in Texts.txt, and day 8 is the same one again.</summary>
        public string DayName(int day) => Get("day." + ((day - 1) % 7 + 1));

        /// <summary>Writes 4.25 as "4,3", whatever language the phone uses.</summary>
        public static string OneDecimal(double value)
        {
            int tenths = (int)Math.Round(value * 10, MidpointRounding.AwayFromZero);
            return $"{tenths / 10},{tenths % 10}";
        }
    }
}
