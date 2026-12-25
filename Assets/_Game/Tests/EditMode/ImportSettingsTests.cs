using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>
    /// Checks the files themselves. Every file in Assets has a .meta file with its import settings. With only an id in it, Unity uses very old settings and
    /// says nothing: models turn white and pictures become cube maps. Opening the project in Unity and saving the settings of
    /// that file (Reimport, then Apply) writes the full .meta file.
    /// </summary>
    public sealed class ImportSettingsTests
    {
        [Test]
        public void EveryMetaFileHasImportSettings()
        {
            string game = Path.GetFullPath(Path.Combine(FolderOfThisFile(), "..", ".."));
            string[] files = Directory.GetFiles(game, "*.meta", SearchOption.AllDirectories);
            Assert.Greater(files.Length, 100, "Looked in " + game);
            string[] empty = files.Where(file => !File.ReadAllText(file).Contains("Importer:")).Select(Path.GetFileName).ToArray();
            CollectionAssert.IsEmpty(empty, "These .meta files have no import settings.");
        }

        /// <summary>Two lines with the same id, or a line without "=", stop the whole game.</summary>
        [Test]
        public void TheGameCanReadItsWords()
        {
            string words = File.ReadAllText(Path.GetFullPath(Path.Combine(FolderOfThisFile(), "..", "..", "Data", "Texts.txt")));
            GameTexts texts = null;
            Assert.DoesNotThrow(() => texts = new GameTexts(words));
            Assert.Greater(texts.CountLines("guest.name"), 0);
        }

        private static string FolderOfThisFile([CallerFilePath] string file = "") => Path.GetDirectoryName(file);
    }
}
