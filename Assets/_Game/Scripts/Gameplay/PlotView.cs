using System.Collections;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Clears the rubbish when the player tidies the land, and shows the table and sign that come with Kamar 1.</summary>
    public sealed class PlotView : MonoBehaviour
    {
        private const float ClearSeconds = 1f;

        [SerializeField] private HotelDirector director;
        [SerializeField] private GameObject rubbish;
        [SerializeField] private GameObject reception;
        [SerializeField] private GameObject businessSign;

        private bool cleared;

        private void Start()
        {
            director.Game.Changed += Refresh;
            cleared = director.Game.IsLandTidy; // In a saved game.
            rubbish.SetActive(!cleared);
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh()
        {
            HotelGame game = director.Game;
            reception.SetActive(game.Rooms[0].IsBuilt);
            businessSign.SetActive(game.Rooms[0].IsBuilt);
            if (!game.IsLandTidy || cleared) return;
            cleared = true;
            StartCoroutine(ClearRubbish());
        }

        private IEnumerator ClearRubbish()
        {
            // Each piece shrinks where it stands.
            Transform pile = rubbish.transform;
            var sizes = new Vector3[pile.childCount];
            for (int i = 0; i < sizes.Length; i++) sizes[i] = pile.GetChild(i).localScale;

            for (float time = 0f; time < ClearSeconds; time += Time.deltaTime)
            {
                for (int i = 0; i < sizes.Length; i++) pile.GetChild(i).localScale = sizes[i] * (1f - time / ClearSeconds);
                yield return null;
            }
            rubbish.SetActive(false);
        }
    }
}
