using System;

namespace HotelJuragan.Core
{
    /// <summary>What the owner can do for themselves in the yard.</summary>
    public enum Moment { Sit, Sleep, Sing, Dance, Exercise, WashHands }

    // The part of the rules about the moments of rest that the owner takes. They change no money, no rating and no time.
    public sealed partial class HotelGame
    {
        private const int AllMomentsOfRest = 1 << (int)Moment.Sit | 1 << (int)Moment.Sleep | 1 << (int)Moment.Sing | 1 << (int)Moment.Dance | 1 << (int)Moment.Exercise;

        private int momentsTried; // One bit for each Moment.

        /// <summary>The owner begins, also when they did it before.</summary>
        public event Action<Moment> MomentStarted;

        /// <summary>The owner has now done everything there is to do at the daybed. It happens once in a game.</summary>
        public event Action TriedAllMoments;

        public bool HasTried(Moment moment) => (momentsTried & 1 << (int)moment) != 0;

        /// <summary>Works as soon as the hotel is open.</summary>
        public bool StartMoment(Moment moment)
        {
            if (!IsOpen) return false;
            int before = momentsTried;
            momentsTried |= 1 << (int)moment;
            if (momentsTried != before) Done();
            MomentStarted?.Invoke(moment);
            if ((before & AllMomentsOfRest) != AllMomentsOfRest && (momentsTried & AllMomentsOfRest) == AllMomentsOfRest) TriedAllMoments?.Invoke();
            return true;
        }

        private void SaveMoments(SaveData save) => save.momentsTried = momentsTried;

        private void RestoreMoments(SaveData save) => momentsTried = save.momentsTried;
    }
}
