using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>What the stories of the neighbours leave at the hotel. The flowers grow with each watering.</summary>
    public sealed class QuestKeepsakes : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private GameObject recipe;
        [SerializeField] private GameObject radio;
        [SerializeField] private GameObject photo;
        [Tooltip("From the seedling to the bloom. One of them shows at a time.")]
        [SerializeField] private GameObject[] flowers = new GameObject[0];

        private void Start()
        {
            director.Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh()
        {
            HotelGame game = director.Game;
            recipe.SetActive(game.HasRecipe);
            radio.SetActive(game.HasRadio);
            photo.SetActive(game.HasStreetPhoto);
            for (int i = 0; i < flowers.Length; i++) flowers[i].SetActive(game.FlowerStage == i + 1);
        }
    }
}
