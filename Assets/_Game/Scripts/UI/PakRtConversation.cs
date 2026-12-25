using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>When Pak RT comes with news, he also tells what sells well in this street.</summary>
    public sealed class PakRtConversation : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private ChoicePanel panel;

        private void Start()
        {
            director.TalkToPakRtRequested += Greet;
        }

        private void OnDestroy()
        {
            if (director != null) director.TalkToPakRtRequested -= Greet;
        }

        private string Words(string id) => director.Texts.Get(id);

        private void Greet()
        {
            panel.Talk(Words("pakrt.name"), Portrait.PakRt, Words("street." + (int)director.Game.Street), Words("talk.answer"), new Choice(Words("pakrt.close"), null));
        }
    }
}
