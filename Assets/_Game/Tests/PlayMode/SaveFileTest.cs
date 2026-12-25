#if UNITY_EDITOR
using System.IO;
using System.Text.RegularExpressions;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>Damages saved games on purpose, in a separate folder, and checks that the newest good one is used.</summary>
    public sealed class SaveFileTest
    {
        private string folder;

        private string Main => Path.Combine(folder, "save.json");
        private string Temporary => Path.Combine(folder, "save-new.json");

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Application.temporaryCachePath, "SaveFileTest");
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            Directory.CreateDirectory(folder);
            SaveFile.FolderForTests = folder;
        }

        [TearDown]
        public void TearDown() => SaveFile.FolderForTests = null;

        private static SaveData SaveWith(long balance)
        {
            var save = new SaveData { balance = balance };
            save.rooms.Add(new RoomSave { state = RoomState.Ready });
            return save;
        }

        private static void ExpectWarning() => LogAssert.Expect(LogType.Warning, new Regex("This save can't be"));

        [Test]
        public void EverythingComesBackFromTheFile()
        {
            SaveData save = SaveWith(100);
            save.minute = 5000;
            save.transactions.Add(new Transaction { id = 1, amount = 100, kind = TransactionKind.OpeningBalance });
            save.stays.Add(new Stay { number = 1, roomNumber = 1, roomPrice = 75000, stars = 4, praise = Praise.FastTowel });
            save.visitors.Add(6000);
            save.missed.Add(new MissedGuest { minute = 10, reason = MissedReason.Price });
            save.mornings.Add(new Morning { day = 2, buyers = 3 });
            SaveFile.Write(save);

            SaveData read = SaveFile.Read();
            Assert.AreEqual(5000, read.minute);
            Assert.AreEqual(100, read.transactions[0].amount);
            Assert.AreEqual(Praise.FastTowel, read.stays[0].praise);
            Assert.AreEqual(6000, read.visitors[0]);
            Assert.AreEqual(MissedReason.Price, read.missed[0].reason);
            Assert.AreEqual(3, read.mornings[0].buyers);
        }

        [TestCase("")]
        [TestCase("{}")]
        [TestCase("{\"version\":1,\"balance\":2")]
        [TestCase("not a save at all")]
        public void ADamagedSaveFallsBackToTheOneBefore(string damaged)
        {
            SaveFile.Write(SaveWith(1));
            SaveFile.Write(SaveWith(2));
            File.WriteAllText(Main, damaged);
            ExpectWarning();
            Assert.AreEqual(1, SaveFile.Read().balance);
            Assert.AreEqual(damaged, File.ReadAllText(Path.Combine(folder, "save-unreadable.json")));
        }

        [Test]
        public void ASaveInterruptedAtTheLastStepIsStillFound()
        {
            SaveFile.Write(SaveWith(1));
            SaveFile.Write(SaveWith(2));
            File.Move(Main, Temporary);
            Assert.AreEqual(2, SaveFile.Read().balance);
        }

        [Test]
        public void AHalfWrittenNewSaveDoesNotReplaceTheGoodOne()
        {
            SaveFile.Write(SaveWith(1));
            File.WriteAllText(Temporary, "{\"version\":1,");
            Assert.AreEqual(1, SaveFile.Read().balance);
        }

        [Test]
        public void ASaveFromVersion01KeepsItsMoney()
        {
            // Exactly the fields version 0.1 wrote.
            File.WriteAllText(Main, "{\"version\":1,\"balance\":110000,\"ownsPlot\":true,\"landDebt\":44985000,\"isOpen\":true," +
                "\"hadPayingGuest\":true,\"rooms\":[{\"state\":5,\"hasBetterMattress\":false},{\"state\":0,\"hasBetterMattress\":false}]}");
            SaveData read = SaveFile.Read();
            Assert.AreEqual(110000, read.balance);
            Assert.AreEqual(GameClock.StartMinute, read.minute);
            Assert.AreEqual(0, read.transactions.Count);
            Assert.AreEqual(RoomState.Dirty, read.rooms[0].state);
        }
    }
}
#endif
