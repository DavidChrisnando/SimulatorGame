using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>
    /// The movement of the goal sign: new words grow into it, and a few stars fall from it when the hotel opens, gets a star,
    /// reaches a level or becomes larger.
    /// </summary>
    public sealed class GoalSign : MonoBehaviour
    {
        private const float GrowSeconds = 0.25f;
        private const float FirstSize = 0.8f; // Smaller and never larger, so the words stay on the sign.
        private const float Rest = 2f; // Tasks can follow each other quickly, and then the sign stays calm.
        private const float StarSeconds = 1.6f;

        [SerializeField] private HotelDirector director;
        [SerializeField] private Text words;
        [SerializeField] private StarBurst stars;

        private HotelGame game;
        private string shownWords;
        private Vector3 usualSize;
        private float grewAt = -Rest;
        private float growAge = GrowSeconds;
        private float starAge = StarSeconds;

        private void Start()
        {
            enabled = false; // Nothing to do until something changes.
            if (words == null || stars == null) return; // Someone deleted it.
            game = director.Game;
            usualSize = words.transform.localScale;
            shownWords = words.text;
            words.RegisterDirtyVerticesCallback(Notice);
            game.Opened += Celebrate;
            game.LandBought += Celebrate;
            game.StarEarned += CelebrateStep;
            game.LevelReached += CelebrateStep;
            game.UpstairsGrew += CelebrateStep;
            game.RestaurantGrew += CelebrateStep;
        }

        private void OnDestroy()
        {
            if (game == null) return;
            if (words != null) words.UnregisterDirtyVerticesCallback(Notice);
            game.Opened -= Celebrate;
            game.LandBought -= Celebrate;
            game.StarEarned -= CelebrateStep;
            game.LevelReached -= CelebrateStep;
            game.UpstairsGrew -= CelebrateStep;
            game.RestaurantGrew -= CelebrateStep;
        }

        private void OnDisable()
        {
            growAge = GrowSeconds;
            starAge = StarSeconds;
            if (game == null) return;
            if (words != null) words.transform.localScale = usualSize;
            if (stars != null && stars.IsShown) stars.Show(1f);
        }

        /// <summary>Unity calls this whenever the words must be drawn again, also when only their size or colour changed.</summary>
        private void Notice()
        {
            if (words.text == shownWords) return;
            shownWords = words.text;
            if (shownWords == "" || Time.unscaledTime - grewAt < Rest) return;
            grewAt = Time.unscaledTime;
            growAge = 0f;
            enabled = true;
        }

        private void CelebrateStep(int number) => Celebrate();

        private void Celebrate()
        {
            if (starAge < StarSeconds) return; // A star can also bring a new level. One time is enough.
            starAge = 0f;
            enabled = true;
        }

        private void LateUpdate()
        {
            if (game == null || words == null || stars == null || (growAge >= GrowSeconds && starAge >= StarSeconds))
            {
                enabled = false; // This also puts everything at rest.
                return;
            }
            float left = 1f - Mathf.Clamp01(growAge / GrowSeconds);
            words.transform.localScale = usualSize * Mathf.Lerp(1f, FirstSize, left * left);
            if (starAge < StarSeconds || stars.IsShown) stars.Show(starAge / StarSeconds);

            float step = Mathf.Min(Time.unscaledDeltaTime, SoftOpen.LongestStep); // Also while the game stands still.
            growAge += step;
            starAge += step;
        }
    }
}
