using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// Walks someone into a room, lets them sweep in a few places, and walks them out again. It is only for show: the rules count
    /// the time. Whoever uses it first takes care that nothing else moves the body.
    public sealed class RoomSweeping
    {
        private const float SweepSeconds = 2.6f;
        private const float WalkSpeed = 2f; // Metres per second.
        private const float LeaveSpeed = 3f;
        private const float TurnSpeed = 540f; // Degrees per second.

        // In front of the door and just behind it, seen from the middle of the room.
        private static readonly Vector3 BeforeDoor = new Vector3(0f, 0.05f, -2.5f);
        private static readonly Vector3 BehindDoor = new Vector3(0.1f, 0.05f, -1.4f);

        // The floor between the bed, the small bathroom and the furniture. They look more or less at the street, so the broom is seen.
        private static readonly Vector3[] Places = { new Vector3(0.55f, 0.05f, -0.9f), new Vector3(0.65f, 0.05f, 0.75f), new Vector3(0.45f, 0.05f, -0.1f) };
        private static readonly float[] Turns = { 160f, 215f, 185f };

        private readonly Transform body;
        private readonly Transform room;
        private readonly WalkMotion motion;
        private int step; // 0 and 1 are the way in. After that each place in turn, again and again.
        private int stepOut;
        private float sweepsUntil;

        public RoomSweeping(Transform body, Transform room)
        {
            this.body = body;
            this.room = room;
            motion = body.GetComponentInChildren<WalkMotion>();
        }

        // Call this in every frame while the work goes on.
        public void Work()
        {
            stepOut = 0;
            if (step < 2)
            {
                if (WalkTo(room.TransformPoint(step == 0 ? BeforeDoor : BehindDoor), WalkSpeed)) step++;
                return;
            }
            int place = (step - 2) % Places.Length;
            if (sweepsUntil == 0f)
            {
                if (!WalkTo(room.TransformPoint(Places[place]), WalkSpeed)) return;
                sweepsUntil = Time.time + SweepSeconds;
            }
            body.rotation = Quaternion.RotateTowards(body.rotation, room.rotation * Quaternion.Euler(0f, Turns[place], 0f), TurnSpeed * Time.deltaTime);
            if (motion != null && motion.Playing != PersonMove.Sweep) motion.Play(PersonMove.Sweep);
            if (Time.time < sweepsUntil) return;
            StopSweeping();
            step++;
        }

        // Call this in every frame afterwards. Gives back true when they stand outside again.
        public bool Leave(Vector3 outside)
        {
            StopSweeping();
            // Someone who only came to the door doesn't go in first.
            if (stepOut == 0 && step < 2) stepOut = 1;
            step = 0;
            if (stepOut == 2) return WalkTo(outside, LeaveSpeed);
            if (WalkTo(room.TransformPoint(stepOut == 0 ? BehindDoor : BeforeDoor), LeaveSpeed)) stepOut++;
            return false;
        }

        public void StopSweeping()
        {
            sweepsUntil = 0f;
            if (motion != null && motion.Playing == PersonMove.Sweep) motion.Stop();
        }

        private bool WalkTo(Vector3 target, float speed)
        {
            Vector3 way = target - body.position;
            way.y = 0f;
            if (way.sqrMagnitude > 0.0001f) body.rotation = Quaternion.RotateTowards(body.rotation, Quaternion.LookRotation(way), TurnSpeed * Time.deltaTime);
            body.position = Vector3.MoveTowards(body.position, target, speed * Time.deltaTime);
            return body.position == target;
        }
    }
}
