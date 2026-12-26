using System.Collections;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>
    /// Lets a panel grow and fade in for a moment when it opens. It can be used from the first frame, and closes at once.
    /// It is never larger than at rest, so it can't cover anything that the open panel leaves free.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class SoftOpen : MonoBehaviour
    {
        private const float Seconds = 0.17f;
        private const float FirstSize = 0.94f;
        private const float FirstAlpha = 0.3f; // Not 0, so it is clear at once that something opens.
        internal const float LongestStep = 0.05f; // A slow frame, such as the one that opens the phone, doesn't skip the movement.

        private CanvasGroup group;
        private Vector3 usualSize;
        private int closedInFrame = -1;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            usualSize = transform.localScale;
        }

        private void OnEnable()
        {
            // An answer that leads to the next question closes and opens the panel in one frame. It stays then, instead of blinking.
            if (closedInFrame != Time.frameCount) StartCoroutine(Open());
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            closedInFrame = Time.frameCount;
            Show(1f);
        }

        private IEnumerator Open()
        {
            // The game may stand still, so this counts real time.
            for (float age = 0f; age < Seconds; age += Mathf.Min(Time.unscaledDeltaTime, LongestStep))
            {
                float left = 1f - age / Seconds;
                Show(1f - left * left); // Fast at first.
                yield return null;
            }
            Show(1f);
        }

        private void Show(float part)
        {
            transform.localScale = part >= 1f ? usualSize : usualSize * Mathf.Lerp(FirstSize, 1f, part);
            if (group != null) group.alpha = part >= 1f ? 1f : Mathf.Lerp(FirstAlpha, 1f, part);
        }
    }
}
