using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.EditorTools
{
    /// <summary>Adds the small movements to the finished screen: panels that open softly, buttons that press in, money that counts and the goal sign.</summary>
    internal static class MotionGenerator
    {
        private static readonly string[] Panels =
        {
            "Choice panel", "Talk bubble", "Info panel", "Phone home", "Phone", "Recap panel", "Sheet game", "Order game", "Laundry game", "Wire game"
        };

        /// <summary>Call this last, when every button exists.</summary>
        public static void Build(SceneBuilder b, GameObject canvas, HotelDirector director)
        {
            if (canvas == null) return;
            foreach (string panel in Panels) SceneBuilder.Need<SoftOpen>(b.Find(panel));
            foreach (Button button in canvas.GetComponentsInChildren<Button>(true)) SceneBuilder.Need<ButtonLook>(button.gameObject);

            GameObject money = b.Find("Money");
            if (money != null)
            {
                var counter = SceneBuilder.Need<MoneyCounter>(canvas);
                b.Connect(counter, "director", director);
                b.Connect(counter, "words", money.GetComponent<Text>());
            }

            GameObject safe = b.Find("Safe area");
            GameObject goal = b.Find("Goal words");
            if (safe == null || goal == null) return;
            // On top of the phone, because a star is asked for there. It never catches a tap.
            GameObject stars = b.Ensure("Goal stars", safe.transform, CreateStars, item =>
            {
                var rect = (RectTransform)item.transform;
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 1f);
                rect.anchoredPosition = new Vector2(0f, -18f); // The same as the goal strip.
                rect.sizeDelta = new Vector2(700f, 120f);
            });
            if (stars == null) return;
            var sign = SceneBuilder.Need<GoalSign>(canvas);
            b.Connect(sign, "director", director);
            b.Connect(sign, "words", goal.GetComponent<Text>());
            b.Connect(sign, "stars", stars.GetComponent<StarBurst>());
        }

        private static GameObject CreateStars()
        {
            var holder = new GameObject("", typeof(RectTransform));
            holder.AddComponent<StarBurst>().raycastTarget = false;
            return holder;
        }
    }
}
