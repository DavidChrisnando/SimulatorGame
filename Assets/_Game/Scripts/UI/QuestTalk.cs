using HotelJuragan.Core;
using HotelJuragan.Gameplay;

namespace HotelJuragan.UI
{
    /// <summary>What a neighbour tells in a story, one part after the other. The step counts once the player has read all of it.</summary>
    internal static class QuestTalk
    {
        public static void Open(HotelDirector director, ChoicePanel panel, QuestGiver person)
        {
            if (director.Game.CanTalkAboutQuest(person)) Say(director, panel, person, 1);
        }

        private static void Say(HotelDirector director, ChoicePanel panel, QuestGiver person, int part)
        {
            HotelGame game = director.Game;
            GameTexts texts = director.Texts;
            string quest = "quest." + game.QuestNumber;
            string words = $"{quest}.say.{game.QuestSteps + 1}";
            bool isLast = part >= texts.CountLines(words);

            Choice[] answers;
            if (!isLast) answers = new[] { new Choice(texts.Get("quest.next"), () => Say(director, panel, person, part + 1)) };
            else
            {
                var yes = new Choice(texts.Get($"{quest}.answer.{game.QuestSteps + 1}"), () => game.TalkAboutQuest(person));
                answers = game.IsQuestStarted ? new[] { yes } : new[] { yes, new Choice(texts.Get("quest.later"), () => game.PostponeQuest()) };
            }
            bool isBuSri = person == QuestGiver.BuSri;
            panel.Talk(texts.Get(isBuSri ? "warung.name" : "pakrt.name"), isBuSri ? Portrait.BuSri : Portrait.PakRt, texts.Get($"{words}.{part}"), texts.Get("talk.answer"), answers);
        }
    }
}
