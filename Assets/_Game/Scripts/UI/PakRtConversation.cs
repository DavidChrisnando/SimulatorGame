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
            panel.Show(Words("pakrt.name"), Words("street." + (int)director.Game.Street), new Choice(Words("pakrt.close"), null));
        }
    }
}
