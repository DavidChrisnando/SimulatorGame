using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Shows the owner that the player chose, in place of the simple shapes.</summary>
    public sealed class OwnerLookView : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("In the order of OwnerLook, without NotChosen. Until the player has chosen, the first one shows.")]
        [SerializeField] private GameObject[] looks = new GameObject[0];
        [Tooltip("Hidden as soon as there are models.")]
        [SerializeField] private GameObject[] simpleShapes = new GameObject[0];

        private void Start()
        {
            foreach (GameObject shape in simpleShapes)
            {
                if (shape != null) shape.SetActive(false);
            }
            director.Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh()
        {
            int chosen = Mathf.Max(0, (int)director.Game.OwnerLook - 1);
            for (int i = 0; i < looks.Length; i++)
            {
                if (looks[i] != null) looks[i].SetActive(i == chosen);
            }
        }
    }
}
