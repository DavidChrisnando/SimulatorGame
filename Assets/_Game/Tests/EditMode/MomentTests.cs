using System;
using System.Collections.Generic;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The owner's moments of rest: when they work, what the game remembers, and that they change nothing else.</summary>
    public sealed class MomentTests
    {
        private HotelGame game;
        private List<Moment> started;
        private int triedAll;

        private void Open(bool isOpen = true, int tried = 0)
        {
            var save = new SaveData { minute = GameClock.StartOfDay(2) + 9 * 60, balance = 100000, ownsPlot = true, isOpen = isOpen, plannedDay = 2, momentsTried = tried };
            save.rooms.Add(new RoomSave { state = RoomState.Ready });
            Use(save);
        }

        private void Use(SaveData save)
        {
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(TestValues.LikeTheGame(), () => 0.5, save);
            started = new List<Moment>();
            triedAll = 0;
            game.MomentStarted += started.Add;
            game.TriedAllMoments += () => triedAll++;
        }

        [Test]
        public void NothingWorksBeforeTheHotelIsOpen()
        {
            Open(false);
            Assert.IsFalse(game.StartMoment(Moment.Sit));
            Assert.IsFalse(game.HasTried(Moment.Sit));
            Assert.IsEmpty(started);
        }

        [Test]
        public void EachMomentIsTriedOnItsOwnAndCanBeRepeated()
        {
            Open();
            foreach (Moment moment in Enum.GetValues(typeof(Moment))) Assert.IsFalse(game.HasTried(moment), "Older saves know nothing about " + moment);
            Assert.IsTrue(game.StartMoment(Moment.Dance));
            Assert.IsTrue(game.StartMoment(Moment.Dance));
            CollectionAssert.AreEqual(new[] { Moment.Dance, Moment.Dance }, started);
            foreach (Moment moment in Enum.GetValues(typeof(Moment))) Assert.AreEqual(moment == Moment.Dance, game.HasTried(moment), moment.ToString());
        }

        [Test]
        public void ItSaysOnceThatEverythingWasTriedAlsoAfterLoading()
        {
            Open();
            game.StartMoment(Moment.Sit);
            game.StartMoment(Moment.Sleep);
            game.StartMoment(Moment.WashHands); // At the tap, so it doesn't count for the daybed.
            game.StartMoment(Moment.Sing);
            game.StartMoment(Moment.Dance);
            Assert.AreEqual(0, triedAll);
            Use(game.ToSave());
            Assert.IsTrue(game.HasTried(Moment.WashHands));
            game.StartMoment(Moment.Exercise);
            Assert.AreEqual(1, triedAll);
            game.StartMoment(Moment.Exercise);
            Assert.AreEqual(1, triedAll);
            Use(game.ToSave());
            game.StartMoment(Moment.Sing);
            Assert.AreEqual(0, triedAll);
        }

        [Test]
        public void ItChangesNoMoneyRatingOrTime()
        {
            Open();
            long minute = game.Clock.Minute, balance = game.Wallet.Balance;
            double rating = game.Rating;
            foreach (Moment moment in Enum.GetValues(typeof(Moment))) game.StartMoment(moment);
            Assert.AreEqual(minute, game.Clock.Minute);
            Assert.AreEqual(balance, game.Wallet.Balance);
            Assert.AreEqual(rating, game.Rating);
            Assert.AreEqual("a number is below zero", new SaveData { rooms = { new RoomSave() }, momentsTried = -1 }.FindProblem());
        }
    }
}
