using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class SpeechLineTests
    {
        [Test]
        public void ImportantWordsAreNeverLostAndGoFirst()
        {
            var line = new SpeechLine();
            for (int i = 1; i <= 5; i++) line.Add("small " + i);
            line.AddImportant("tax");
            line.AddImportant("level");
            Assert.AreEqual(5, line.Count, "Only three small things wait.");
            CollectionAssert.AreEqual(new[] { "tax", "level", "small 1", "small 2", "small 3" },
                new[] { line.Next(), line.Next(), line.Next(), line.Next(), line.Next() });
            Assert.AreEqual(0, line.Count);
        }

        [Test]
        public void ThingsThatHappenOftenOnlyFillASilence()
        {
            var line = new SpeechLine();
            line.AddIfQuiet("missed 1");
            line.AddIfQuiet("missed 2");
            Assert.AreEqual(1, line.Count);
            line.Next();
            line.Add("breakfast");
            line.AddIfQuiet("missed 3");
            Assert.AreEqual("breakfast", line.Next());
            Assert.AreEqual(0, line.Count);
        }
    }
}
