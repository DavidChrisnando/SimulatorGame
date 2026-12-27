using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Who stands on the market. Early in the morning everybody is there, later only a part, and from noon on nobody.
    /// People come and go only while the player doesn't look at them.
    /// </summary>
    public sealed class MarketLife : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("They stay until the market closes.")]
        [SerializeField] private Transform[] sellers = new Transform[0];
        [Tooltip("The last ones in the list leave first.")]
        [SerializeField] private Transform[] buyers = new Transform[0];

        private void Start()
        {
            // Nobody has seen the market yet.
            ShowPeople(false);
        }

        private void Update() => ShowPeople(true);

        private void ShowPeople(bool onlyOutOfSight)
        {
            float crowd = director.Game.MarketCrowd;
            foreach (Transform seller in sellers) Show(seller, crowd > 0f, onlyOutOfSight);
            int count = Mathf.CeilToInt(buyers.Length * crowd);
            for (int i = 0; i < buyers.Length; i++) Show(buyers[i], i < count, onlyOutOfSight);
        }

        private static void Show(Transform person, bool isThere, bool onlyOutOfSight)
        {
            if (person == null || person.gameObject.activeSelf == isThere) return;
            if (onlyOutOfSight && QuietStreet.Here != null && QuietStreet.Here.IsSeen(person.position)) return;
            person.gameObject.SetActive(isThere);
        }
    }
}
