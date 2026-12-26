using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// An end of the street. Its own place is as far as people can walk, beyond where the owner can go. Mostly the player doesn't look
    /// there, and then people already come and go just inside the gateway. So a guest needs no longer to the reception than before
    /// the street became longer, and still nobody appears or vanishes in the picture.
    /// </summary>
    public sealed class StreetEnd : MonoBehaviour
    {
        private const float Nearest = 18f; // Metres along the street, from the hotel's gate.
        private const float PastPost = 20.5f; // The post of the gateway stands in between.
        private const float Step = 1.5f;

        private float Side => Mathf.Sign(transform.position.x);

        /// <summary>The closest place to the hotel where nobody sees them appear.</summary>
        public Vector3 PlaceToAppear()
        {
            Vector3 end = transform.position;
            QuietStreet street = QuietStreet.Here;
            if (street == null) return end;
            for (float x = Nearest; x < Mathf.Abs(end.x); x = x < PastPost ? PastPost : x + Step)
            {
                Vector3 place = OnPavement(x * Side);
                if (!street.IsSeen(place)) return place;
            }
            return end;
        }

        /// <summary>True for someone on the way out whom the player can't see any more.</summary>
        public bool HasLeft(Vector3 place) => place.x * Side >= Nearest && QuietStreet.Here != null && !QuietStreet.Here.IsSeen(place);

        private Vector3 OnPavement(float x)
        {
            var place = new Vector3(x, transform.position.y, transform.position.z);
            if (StreetPlan.TryFindPavement(place, out StreetStrip pavement)) place.z = pavement.LaneFor(-Side); // Towards the hotel.
            return place;
        }
    }
}
