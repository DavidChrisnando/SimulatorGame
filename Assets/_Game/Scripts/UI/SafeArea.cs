using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>Keeps everything inside it clear of a phone's camera cutout and rounded corners.</summary>
    public sealed class SafeArea : MonoBehaviour
    {
        private Rect applied;

        private void Update()
        {
            Rect safe = UnityEngine.Device.Screen.safeArea;
            if (safe == applied) return;
            applied = safe;

            var size = new Vector2(UnityEngine.Device.Screen.width, UnityEngine.Device.Screen.height);
            var area = (RectTransform)transform;
            area.anchorMin = safe.min / size;
            area.anchorMax = safe.max / size;
        }
    }
}
