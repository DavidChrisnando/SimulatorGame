using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Turns an object around its own Z axis, such as fan blades.</summary>
    public sealed class Spin : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = 500f;

        private void Update()
        {
            transform.Rotate(0f, 0f, degreesPerSecond * Time.deltaTime, Space.Self);
        }
    }
}
