using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Sits in the middle of the terrace. While the owner stands there, the roofs and
    /// front walls of the whole row hide, like a doll's house.
    /// </summary>
    public sealed class RoomRow : MonoBehaviour
    {
        [SerializeField] private Transform owner;
        [Tooltip("Size of the terrace in metres: along the street, and towards the rooms.")]
        [SerializeField] private Vector2 terraceSize = new Vector2(9f, 3f);
        [SerializeField] private HideWhenBlocking[] fronts;

        private bool isOpen;

        private void Update()
        {
            Vector3 offset = owner.position - transform.position;
            bool inside = Mathf.Abs(offset.x) < terraceSize.x * 0.5f && Mathf.Abs(offset.z) < terraceSize.y * 0.5f;
            if (inside == isOpen) return;
            isOpen = inside;
            foreach (HideWhenBlocking front in fronts) front.SetOpenedUp(isOpen);
        }
    }
}
