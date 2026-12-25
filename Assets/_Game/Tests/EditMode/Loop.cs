using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>
    /// For every "while" in these tests. A mistake in the rules can make a loop wait for something that never comes, and then
    /// Unity hangs without a word. This stops such a loop and names its line.
    /// </summary>
    public static class Loop
    {
        /// <summary>Far more than any loop here needs. Most of them count single game minutes, and a game day has 1,440.</summary>
        public const int MostRounds = 1000000;

        private static readonly Dictionary<(string, int), int> Rounds = new Dictionary<(string, int), int>();

        /// <summary>Gives the condition back, and fails the test when this line has asked for too long.</summary>
        public static bool Goes(bool condition, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
        {
            Rounds.TryGetValue((file, line), out int rounds);
            Rounds[(file, line)] = condition ? rounds + 1 : 0;
            if (!condition || rounds < MostRounds) return condition;
            Rounds[(file, line)] = 0;
            throw new AssertionException($"The loop in {System.IO.Path.GetFileName(file)}, line {line}, never ends.");
        }
    }
}
