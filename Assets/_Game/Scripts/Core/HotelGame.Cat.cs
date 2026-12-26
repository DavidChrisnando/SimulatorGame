using System;

namespace HotelJuragan.Core
{
    // The part of the rules about the cat that visits the yard. It changes no money and no rating, and nobody has to do anything.
    public sealed partial class HotelGame
    {
        /// <summary>How many names the player can choose from. Each has a line cat.name in Texts.txt.</summary>
        public const int CatNames = 4;

        private const int CatComes = 13 * 60;
        private const int CatLeaves = 17 * 60;
        private const int CatWakesUp = 6 * 60;
        private const int CatGoesToSleep = 21 * 60;
        private const int PetsBeforeName = 3;
        private const int PetsBeforeStaying = 5;

        // The day of the last petting. Before the first petting it is the day of the first visit, and 0 before that.
        private int catPettedDay;

        /// <summary>The cat visits for the first time.</summary>
        public event Action CatCame;

        public event Action CatPetted;

        public event Action CatNamed;

        /// <summary>From now on the cat lives in the yard.</summary>
        public event Action CatMovedIn;

        /// <summary>On how many days the owner petted the cat.</summary>
        public int CatPets { get; private set; }

        /// <summary>Counted from 1, or 0 without a name.</summary>
        public int CatName { get; private set; }

        public bool HasCatName => CatName > 0;

        public bool DoesCatLiveHere => HasCatName && CatPets >= PetsBeforeStaying;

        /// <summary>The cat is in the yard: in the afternoon, or all day once it lives here.</summary>
        public bool IsCatHere =>
            values.CatVisits && stays.Count >= GuestsBeforeDemand
            && Clock.MinuteOfDay >= (DoesCatLiveHere ? CatWakesUp : CatComes)
            && Clock.MinuteOfDay < (DoesCatLiveHere ? CatGoesToSleep : CatLeaves);

        public bool IsCatPettedToday => CatPets > 0 && catPettedDay == Clock.Day;

        public bool CanPetCat => IsCatHere && !IsCatPettedToday;

        /// <summary>The cat knows the owner well enough. Someone who doesn't choose a name is asked again after the next petting.</summary>
        public bool CanNameCat => !HasCatName && CatPets >= PetsBeforeName;

        public bool PetCat()
        {
            if (!CanPetCat) return false;
            bool livedHere = DoesCatLiveHere;
            CatPets++;
            catPettedDay = Clock.Day;
            Done();
            CatPetted?.Invoke();
            TellIfCatMovedIn(livedHere);
            return true;
        }

        /// <param name="name">Counted from 1.</param>
        public bool NameCat(int name)
        {
            if (!CanNameCat || name < 1 || name > CatNames) return false;
            bool livedHere = DoesCatLiveHere;
            CatName = name;
            Done();
            CatNamed?.Invoke();
            TellIfCatMovedIn(livedHere);
            return true;
        }

        private void TellIfCatMovedIn(bool livedHere)
        {
            if (DoesCatLiveHere && !livedHere) CatMovedIn?.Invoke();
        }

        private void RunCat()
        {
            if (!IsCatHere || catPettedDay > 0) return;
            catPettedDay = Clock.Day;
            CatCame?.Invoke();
            Done();
        }

        private void SaveCat(SaveData save)
        {
            save.catPets = CatPets;
            save.catPettedDay = catPettedDay;
            save.catName = CatName;
        }

        private void RestoreCat(SaveData save)
        {
            CatPets = save.catPets;
            catPettedDay = save.catPettedDay;
            CatName = Math.Min(save.catName, CatNames);
        }
    }
}
