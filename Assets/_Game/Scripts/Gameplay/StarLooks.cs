using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Shows what the hotel got with each of its stars.</summary>
    public sealed class StarLooks : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("What appears with the second star, the third star and so on. The first one is on the sign.")]
        [SerializeField] private GameObject[] looks;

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
            for (int i = 0; i < looks.Length; i++) looks[i].SetActive(director.Game.Stars >= i + 2);
        }
    }
}
