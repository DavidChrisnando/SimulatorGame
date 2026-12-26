using System;

namespace HotelJuragan.Core
{
    // The part of the rules about the stories of the neighbours. Nobody has to help, nothing is ever too late, and it changes no
    // money, no rating and no stock. What stays is a keepsake at the hotel.
    public sealed partial class HotelGame
    {
        private const int StaysBeforeQuests = 3;
        private const int DaysToNextQuest = 2; // So there is always one whole day in between.
        private const int QuestNewsStarts = 9 * 60;
        /// <summary>Pak RT comes to the gate for his stories in these hours. His small request in the evening comes later.</summary>
        public const int PakRtComes = 8 * 60;
        public const int PakRtGoesHome = 17 * 60 + 30;

        private const int RecipeQuest = 1;
        private const int FlowerQuest = 2;
        private const int RadioQuest = 3;
        private const int PhotoQuest = 4;

        private int questDay; // Of the last step, or 0 before the first one.
        private int questPostponedDay;
        private int questsTold; // How many of them the game already told the player about.

        /// <summary>A neighbour has a new story.</summary>
        public event Action<QuestGiver> QuestOffered;

        /// <summary>Gives the number of the story, counted from 1.</summary>
        public event Action<int> QuestFinished;

        public int QuestsDone { get; private set; }

        /// <summary>How many steps of the present story are done. 0 until the player said yes.</summary>
        public int QuestSteps { get; private set; }

        public bool IsQuestStarted => QuestSteps > 0;

        /// <summary>The present story or the next one, counted from 1. 0 when all of them are over.</summary>
        public int QuestNumber => QuestsDone < Quest.All.Count ? QuestsDone + 1 : 0;

        /// <summary>What comes next in the story, or null.</summary>
        public QuestStep QuestStep => QuestNumber > 0 ? Quest.All[QuestsDone].Steps[QuestSteps] : null;

        /// <summary>The next step can be done now. Some only the day after the last one.</summary>
        public bool IsQuestStepReady
        {
            get
            {
                if (!values.NeighboursHaveQuests || QuestStep == null || !IsOpen) return false;
                if (IsQuestStarted) return !QuestStep.IsNextDay || Clock.Day > questDay;
                return stays.Count >= StaysBeforeQuests && questPostponedDay != Clock.Day && (QuestsDone == 0 || Clock.Day >= questDay + DaysToNextQuest);
            }
        }

        /// <summary>This person has something to tell now, or waits for an answer.</summary>
        public bool CanTalkAboutQuest(QuestGiver person) =>
            IsQuestStepReady && QuestStep.IsTalk && QuestStep.Person == person
            && (person == QuestGiver.BuSri ? IsWarungOpen : Clock.MinuteOfDay >= PakRtComes && Clock.MinuteOfDay < PakRtGoesHome);

        public bool CanDoQuestAt(QuestPlace place) => place != QuestPlace.None && IsQuestStarted && IsQuestStepReady && QuestStep.Place == place;

        /// <summary>The player listened to this person, and said yes if it was the first time.</summary>
        public bool TalkAboutQuest(QuestGiver person) => CanTalkAboutQuest(person) && NextQuestStep();

        public bool DoQuestAt(QuestPlace place) => CanDoQuestAt(place) && NextQuestStep();

        /// <summary>Not today. They ask again another day, and nobody minds.</summary>
        public bool PostponeQuest()
        {
            if (IsQuestStarted || !IsQuestStepReady) return false;
            questPostponedDay = Clock.Day;
            return Done();
        }

        /// <summary>Where the notebook lies, from 0. The same after loading, and different in another game.</summary>
        public int NotebookPlace(int places) => (int)(((uint)demandSeed / 7) % (uint)places);

        // What stays at the hotel.

        public bool HasRecipe => QuestsDone >= RecipeQuest;

        /// <summary>0 for no plant, 1 for a seedling, and 4 when it blooms.</summary>
        public int FlowerStage => QuestsDone >= FlowerQuest ? 4 : QuestNumber == FlowerQuest ? Math.Max(0, QuestSteps - 1) : 0;

        public bool HasRadio => QuestsDone >= RadioQuest || (QuestNumber == RadioQuest && QuestSteps > 2);

        public bool HasStreetPhoto => QuestsDone >= PhotoQuest;

        private bool NextQuestStep()
        {
            int number = QuestNumber;
            QuestSteps++;
            questDay = Clock.Day;
            questsTold = Math.Max(questsTold, number); // They may have talked before the message came.
            bool isOver = QuestSteps == Quest.All[QuestsDone].Steps.Count;
            if (isOver)
            {
                QuestSteps = 0;
                QuestsDone++;
            }
            Done();
            if (isOver) QuestFinished?.Invoke(number);
            return true;
        }

        private void RunQuests()
        {
            if (!values.NeighboursHaveQuests) return;
            // Pak RT comes and goes, and a step for the next day becomes possible.
            if (QuestStep != null && (Clock.MinuteOfDay == PakRtComes || Clock.MinuteOfDay == PakRtGoesHome || Clock.MinuteOfDay == 0)) Done();
            if (IsSkipping || IsQuestStarted || questsTold > QuestsDone || Clock.MinuteOfDay < QuestNewsStarts || QuestStep == null || !CanTalkAboutQuest(QuestStep.Person)) return;
            questsTold = QuestNumber;
            QuestOffered?.Invoke(QuestStep.Person);
            Done();
        }

        private void SaveQuests(SaveData save)
        {
            save.questsDone = QuestsDone;
            save.questSteps = QuestSteps;
            save.questDay = questDay;
            save.questPostponedDay = questPostponedDay;
            save.questsTold = questsTold;
        }

        private void RestoreQuests(SaveData save)
        {
            QuestsDone = save.questsDone;
            QuestSteps = save.questSteps;
            questDay = save.questDay;
            questPostponedDay = save.questPostponedDay;
            questsTold = save.questsTold;
        }
    }
}
