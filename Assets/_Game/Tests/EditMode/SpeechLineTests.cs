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
        public void TheScreenKnowsWhetherALineIsUrgent()
        {
            var line = new SpeechLine();
            line.Add("breakfast");
            Assert.IsFalse(line.HasImportant);
            line.AddImportant("tax");
            Assert.IsTrue(line.HasImportant);
            line.Next();
            Assert.IsTrue(line.IsImportant);
            Assert.IsFalse(line.HasImportant);
            line.Next();
            Assert.IsFalse(line.IsImportant);
        }

        [Test]
        public void LongAndImportantLinesStayLonger()
        {
            var line = new SpeechLine();
            line.Add("Cucian beres");
            line.Next();
            Assert.AreEqual(2.5, line.SecondsToRead);
            line.AddImportant("Naik ke Level 2");
            line.Next();
            Assert.AreEqual(5, line.SecondsToRead);
            line.AddImportant(string.Join(" ", new string[20]));
            line.Next();
            Assert.AreEqual(7, line.SecondsToRead, 0.001);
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
