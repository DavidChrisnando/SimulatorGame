using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>When Pak RT comes with news, he also tells what sells well in this street. He also brings the family's money to an older game.</summary>
    public sealed class PakRtConversation : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private ChoicePanel panel;
        [SerializeField] private OwnerController owner;

        private bool bringsMoney;

        private void Start()
        {
            director.TalkToPakRtRequested += Greet;
            bringsMoney = director.Game.IsFamilyHelpWaiting; // Only a saved game can have this, so it never starts later.
        }

        private void Update()
        {
            // He waits until the title and every other screen are closed.
            if (!bringsMoney || owner == null || !owner.ControlsEnabled) return;
            bringsMoney = false;
            if (!director.Game.ReceiveFamilyHelp()) return;
            Say(director.Texts.Get("family.help", Rupiah.Format(director.Game.FamilyHelp)));
        }

        private void OnDestroy()
        {
            if (director != null) director.TalkToPakRtRequested -= Greet;
        }

        private string Words(string id) => director.Texts.Get(id);

        private void Greet() => Say(Words("street." + (int)director.Game.Street));

        private void Say(string words) => panel.Talk(Words("pakrt.name"), Portrait.PakRt, words, Words("talk.answer"), new Choice(Words("pakrt.close"), null));
    }
}
