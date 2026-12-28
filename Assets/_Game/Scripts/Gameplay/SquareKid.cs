using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>A child on the square. The legs swing as fast as the child really moves, so whoever moves it needs to tell nothing.</summary>
    public sealed class SquareKid : MonoBehaviour
    {
        private const float RunSpeed = 2.3f;     // Metres per second.
        private const float TurnSpeed = 540f;    // Degrees per second.
        private const float WidestSwing = 42f;   // Degrees.
        private const float StepsPerMetre = 1.3f;
        private const float Hop = 0.035f;        // Metres, at every step.
        private const float KickSeconds = 0.3f;
        private const float KeepsFromOwner = 0.7f;

        [Tooltip("The body and both legs. It goes up and down while the child itself stays on the ground.")]
        [SerializeField] private Transform body;
        [SerializeField] private Transform leftLeg;
        [SerializeField] private Transform rightLeg;

        private Vector3 lastPlace;
        private float step;
        private float swing;
        private float kick;

        /// <summary>How high the body is above the ground now, for the one who jumps over the rope.</summary>
        public float Height { get; set; }

        private void OnEnable() => lastPlace = transform.position;

        /// <summary>Runs one picture further and around the owner. True once the child is there.</summary>
        public bool RunTo(Vector3 place, Vector3 owner)
        {
            Vector3 way = Flat(place - transform.position);
            if (way.magnitude < 0.05f) return true;
            Vector3 direction = way.normalized, toOwner = Flat(owner - transform.position);
            if (toOwner.magnitude < KeepsFromOwner && Vector3.Dot(direction, toOwner) > 0f)
            {
                Vector3 around = Vector3.Cross(Vector3.up, toOwner).normalized;
                direction = Vector3.Dot(around, direction) < 0f ? -around : around;
            }
            transform.position += direction * Mathf.Min(RunSpeed * Time.deltaTime, way.magnitude);
            LookTo(direction);
            return false;
        }

        public void LookAt(Vector3 place) => LookTo(Flat(place - transform.position));

        public void Kick() => kick = KickSeconds;

        private void LookTo(Vector3 direction)
        {
            if (direction.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), TurnSpeed * Time.deltaTime);
        }

        private static Vector3 Flat(Vector3 way) => new Vector3(way.x, 0f, way.z);

        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;
            float metres = Flat(transform.position - lastPlace).magnitude;
            lastPlace = transform.position;
            step = Mathf.Repeat(step + metres * StepsPerMetre, 1f);
            swing = Mathf.MoveTowards(swing, Mathf.Clamp01(metres / Time.deltaTime / RunSpeed), Time.deltaTime * 6f);
            kick = Mathf.Max(0f, kick - Time.deltaTime);
            float angle = Mathf.Sin(step * 2f * Mathf.PI) * WidestSwing * swing;
            float kicks = Mathf.Sin(kick / KickSeconds * Mathf.PI) * 60f;
            // The models look along their own Z minus, so a leg that goes to the front turns up from there.
            leftLeg.localRotation = Quaternion.Euler(angle, 0f, 0f);
            rightLeg.localRotation = Quaternion.Euler(-angle + kicks, 0f, 0f);
            body.localPosition = Vector3.up * (Height + Mathf.Abs(Mathf.Sin(step * 2f * Mathf.PI)) * Hop * swing);
        }
    }
}
