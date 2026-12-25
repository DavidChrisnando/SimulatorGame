using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Makes an object grow and shrink again and again, such as a puff of building dust.</summary>
    public sealed class Pulse : MonoBehaviour
    {
        [SerializeField] private float secondsPerPulse = 0.9f;

        private Vector3 fullSize;
        private float offset;

        private void Awake()
        {
            fullSize = transform.localScale;
            // Different places start at different moments, so the puffs don't move together.
            offset = transform.position.x * 0.37f + transform.position.y * 0.61f;
        }

        private void Update()
        {
            float phase = Mathf.Repeat(Time.time / secondsPerPulse + offset, 1f);
            transform.localScale = fullSize * Mathf.Sin(phase * Mathf.PI);
        }
    }
}
