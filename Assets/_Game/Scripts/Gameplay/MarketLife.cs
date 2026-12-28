using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Who stands on the market. The buyers come early in the morning, and hardly anybody after noon. The sellers stay until the market
    /// closes and put a cloth over their goods, and the warungs cook until late. All of it changes only while the player doesn't look at it.
    /// </summary>
    public sealed class MarketLife : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("They stay until the market closes.")]
        [SerializeField] private Transform[] sellers = new Transform[0];
        [Tooltip("The people of the two warungs.")]
        [SerializeField] private Transform[] cooks = new Transform[0];
        [Tooltip("The last ones in the list leave first.")]
        [SerializeField] private Transform[] buyers = new Transform[0];
        [Tooltip("The cloths over the goods while the market is closed.")]
        [SerializeField] private GameObject covers;

        private bool wasOpen;

        private void Start()
        {
            // Nobody has seen the market yet.
            ShowPeople(false);
        }

        private void Update() => ShowPeople(true);

        private void ShowPeople(bool onlyOutOfSight)
        {
            bool isOpen = director.Game.IsMarketOpen;
            // The goods change together with their sellers, so nobody stands behind a cloth.
            if (!onlyOutOfSight || isOpen != wasOpen && !IsAnySeen(sellers))
            {
                wasOpen = isOpen;
                if (covers != null) covers.SetActive(!isOpen);
                foreach (Transform seller in sellers) Show(seller, isOpen, false);
            }
            foreach (Transform cook in cooks) Show(cook, director.Game.AreMarketWarungsOpen, onlyOutOfSight);
            int count = Mathf.CeilToInt(buyers.Length * director.Game.MarketCrowd);
            for (int i = 0; i < buyers.Length; i++) Show(buyers[i], i < count, onlyOutOfSight);
        }

        private static bool IsAnySeen(Transform[] people)
        {
            if (QuietStreet.Here == null) return false;
            foreach (Transform person in people) if (person != null && QuietStreet.Here.IsSeen(person.position)) return true;
            return false;
        }

        private static void Show(Transform person, bool isThere, bool onlyOutOfSight)
        {
            if (person == null || person.gameObject.activeSelf == isThere) return;
            if (onlyOutOfSight && QuietStreet.Here != null && QuietStreet.Here.IsSeen(person.position)) return;
            person.gameObject.SetActive(isThere);
        }
    }
}
