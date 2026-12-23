using System;
using System.Collections.Generic;

namespace HotelJuragan.Core
{
    /// <summary>
    /// What still has to be said on the screen, one line at a time. With Lewati several things can happen within a second.
    /// Important words go first and are never lost. The others are dropped when the line is full, because old news doesn't help.
    /// </summary>
    public sealed class SpeechLine
    {
        private const int LongestLine = 3;
        private const double SecondsPerWord = 0.35;
        private const double ShortestTime = 2.5;
        private const double ShortestImportantTime = 5;

        private readonly Queue<string> important = new Queue<string>();
        private readonly Queue<string> ordinary = new Queue<string>();

        public int Count => important.Count + ordinary.Count;

        public bool HasImportant => important.Count > 0;

        /// <summary>True if the line that Next gave last is important.</summary>
        public bool IsImportant { get; private set; }

        public void AddImportant(string words) => important.Enqueue(words);

        public void Add(string words)
        {
            if (Count < LongestLine) ordinary.Enqueue(words);
        }

        /// <summary>For small things that happen often. They are only said when nothing else is waiting.</summary>
        public void AddIfQuiet(string words)
        {
            if (Count == 0) ordinary.Enqueue(words);
        }

        /// <summary>How long the line that Next gave stays, in seconds, while others wait. Long lines need more time to read.</summary>
        public double SecondsToRead { get; private set; }

        /// <summary>Only call this when Count is more than 0.</summary>
        public string Next()
        {
            IsImportant = HasImportant;
            string words = IsImportant ? important.Dequeue() : ordinary.Dequeue();
            SecondsToRead = Math.Max(IsImportant ? ShortestImportantTime : ShortestTime, words.Split(' ').Length * SecondsPerWord);
            return words;
        }
    }
}
