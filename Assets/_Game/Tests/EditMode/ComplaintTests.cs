using System;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The list of what guests minded this week, which shows the player what to improve first.</summary>
    public sealed class ComplaintTests
    {
        private EconomyValues values;
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            game = new HotelGame(values, () => 0.5);
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.PassTime(GameClock.StartOfDay(10) + 12 * 60 - game.Clock.Minute);
        }

        /// <summary>A guest who left on this day, with a good mattress and whatever else went wrong.</summary>
        private void AddStay(int day, Action<Stay> change = null)
        {
            SaveData save = game.ToSave();
            long left = GameClock.StartOfDay(day) + 9 * 60;
            var stay = new Stay
            {
                number = save.stays.Count + 1, roomNumber = 1, arrivedAt = left - 1000, paidAt = left - 990, checkOutAt = left, leftAt = left,
                roomPrice = 100000, hadBetterMattress = true, stars = 3
            };
            change?.Invoke(stay);
            save.stays.Add(stay);
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
        }

        private static void ForgetTowel(Stay stay)
        {
            stay.towelAskedAt = stay.paidAt + 60;
            stay.towelDueAt = stay.paidAt + 120;
        }

        [Test]
        public void AComplaintAboutARoomNamesTheRooms()
        {
            AddStay(5, stay => stay.hadBetterMattress = false);
            AddStay(6, stay => { stay.hadBetterMattress = false; stay.roomNumber = 2; });
            AddStay(7, stay => { stay.hadBetterMattress = false; stay.roomNumber = 2; });
            AddStay(8, ForgetTowel);
            var complaints = game.Complaints(7);
            CollectionAssert.AreEqual(new[] { 1, 2 }, complaints.Single(item => item.Complaint == Complaint.ThinMattress).Rooms);
            CollectionAssert.IsEmpty(complaints.Single(item => item.Complaint == Complaint.NoTowel).Rooms, "That has nothing to do with the room.");
        }

        [Test]
        public void AReviewSaysWhatWasGoodWithoutChangingTheScore()
        {
            var stay = new Stay { number = 1, roomNumber = 1, hadBetterMattress = true, arrivedAt = 100, paidAt = 125, leftAt = 900, servedBreakfast = true, hadAc = true };
            var points = GuestOpinion.PointsOf(stay);
            CollectionAssert.AreEqual(new[] { Praise.SoftMattress, Praise.Breakfast, Praise.ColdAc, Praise.FastService, Praise.Clean }, points.Select(point => point.Praise));
            Assert.AreEqual(1, points.Sum(point => point.Stars), "Only the mattress counts, as before.");
            Assert.AreEqual(Praise.SoftMattress, GuestOpinion.MainPraise(stay));
            var others = Enumerable.Range(1, 4).Select(number => { stay.number = number; return GuestOpinion.SecondPraise(stay); }).ToList();
            CollectionAssert.AreEquivalent(new[] { Praise.Breakfast, Praise.ColdAc, Praise.FastService, Praise.Clean }, others, "Reviews differ.");
        }

        [Test]
        public void WhatCostsMostComesFirst()
        {
            AddStay(3, stay => stay.hadOldSheets = true); // Eight days ago, so not this week.
            AddStay(5, stay => stay.hadBetterMattress = false);
            AddStay(5, stay => stay.hadBetterMattress = false);
            AddStay(6, stay => stay.hadBetterMattress = false);
            AddStay(7, ForgetTowel);
            AddStay(8, stay => stay.fanFailed = true);
            AddStay(9);
            var complaints = game.Complaints(7);
            CollectionAssert.AreEqual(new[] { Complaint.NoTowel, Complaint.BrokenFan, Complaint.ThinMattress }, complaints.Select(item => item.Complaint));
            CollectionAssert.AreEqual(new[] { 1, 1, 3 }, complaints.Select(item => item.Guests));
            CollectionAssert.AreEqual(new[] { 2, 1, 0 }, complaints.Select(item => item.StarsLost));
        }

        [Test]
        public void HappyGuestsGiveAnEmptyList()
        {
            Assert.IsEmpty(game.Complaints(7));
            AddStay(9);
            Assert.IsEmpty(game.Complaints(7));
            Assert.AreEqual(1, game.LastDays(7).Reviews);
        }
    }
}
