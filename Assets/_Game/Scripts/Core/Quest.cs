using System.Collections.Generic;

namespace HotelJuragan.Core
{
    public enum QuestGiver { BuSri, PakRt }

    /// <summary>Where something of a story is done. The numbers are kept in the scene.</summary>
    public enum QuestPlace { None, Notebook, Flowers, Radio, HotelPhoto, GatewayPhoto }

    /// <summary>One step of a story: a talk with someone, or something to do at a place.</summary>
    public sealed class QuestStep
    {
        /// <summary>Nobody has to talk when there is a place.</summary>
        public QuestPlace Place { get; private set; }
        public QuestGiver Person { get; private set; }

        /// <summary>It can only be done the day after the step before it.</summary>
        public bool IsNextDay { get; private set; }

        /// <summary>The arrow shows the way, because the player does this for the first time.</summary>
        public bool IsNew { get; private set; }

        public bool IsTalk => Place == QuestPlace.None;

        public static QuestStep Talk(QuestGiver person, bool isNextDay = false, bool isNew = false) => new QuestStep { Person = person, IsNextDay = isNextDay, IsNew = isNew };

        public static QuestStep At(QuestPlace place, bool isNextDay = false, bool isNew = false) => new QuestStep { Place = place, IsNextDay = isNextDay, IsNew = isNew };
    }

    /// <summary>A small story of a neighbour. The words are in Texts.txt, under quest and its number.</summary>
    public sealed class Quest
    {
        /// <summary>They come in this order. The first step is always the talk in which the player says yes. Only add new ones at the end.</summary>
        public static readonly IReadOnlyList<Quest> All = new[]
        {
            // 1. The recipes of Bu Sri's mother.
            new Quest(QuestStep.Talk(QuestGiver.BuSri), QuestStep.At(QuestPlace.Notebook), QuestStep.Talk(QuestGiver.BuSri, isNew: true)),
            // 2. The bougainvillea of Pak RT's wife, which grows a little every time it gets water.
            new Quest(QuestStep.Talk(QuestGiver.PakRt), QuestStep.At(QuestPlace.Flowers, isNew: true), QuestStep.At(QuestPlace.Flowers, true, true),
                QuestStep.At(QuestPlace.Flowers, true), QuestStep.At(QuestPlace.Flowers, true)),
            // 3. The old radio of Pak RT's father.
            new Quest(QuestStep.Talk(QuestGiver.PakRt), QuestStep.Talk(QuestGiver.BuSri), QuestStep.At(QuestPlace.Radio, isNew: true), QuestStep.Talk(QuestGiver.PakRt, true)),
            // 4. Pictures of the street for Bu Sri's daughter.
            new Quest(QuestStep.Talk(QuestGiver.BuSri), QuestStep.At(QuestPlace.HotelPhoto, isNew: true), QuestStep.At(QuestPlace.GatewayPhoto), QuestStep.Talk(QuestGiver.BuSri))
        };

        public IReadOnlyList<QuestStep> Steps { get; }

        public QuestGiver Giver => Steps[0].Person;

        private Quest(params QuestStep[] steps) => Steps = steps;
    }
}
