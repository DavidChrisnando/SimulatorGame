using System.Collections.Generic;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// The broom of whoever sweeps and the glass of whoever drinks. The arms are only bent while the phone draws them, so this works
    /// out again where CozyMoves.hlsl puts the hands. WalkMotion says who needs something.
    /// </summary>
    public sealed class HandThings : MonoBehaviour
    {
        private const float MoveSeconds = 12.8f; // As in CozyMoves.hlsl.
        private const float ShownFrom = 0.5f; // Of the way into the move.

        private static HandThings instance;

        [Tooltip("Upright. Its origin is where the upper hand holds it, and it hangs down from there.")]
        [SerializeField] private GameObject broom;
        [Tooltip("Upright. Its origin is the hand.")]
        [SerializeField] private GameObject glass;

        private sealed class Held
        {
            public PersonMove Move;
            public Transform Thing;
            public WalkMotion Person; // Null while nobody needs it.
        }

        private readonly List<Held> things = new List<Held>();

        /// <summary>How many things are seen in hands now. Only for tests.</summary>
        public static int Shown { get; private set; }

        private void Awake()
        {
            instance = this;
            Shown = 0;
            broom.SetActive(false);
            glass.SetActive(false);
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        /// <summary>WalkMotion calls this when a move begins.</summary>
        public static void Give(WalkMotion person)
        {
            PersonMove move = person.Visible;
            if (instance != null && (move == PersonMove.Sweep || move == PersonMove.Drink)) instance.Add(person, move);
        }

        private void Add(WalkMotion person, PersonMove move)
        {
            if (things.Exists(held => held.Person == person && held.Move == move)) return;
            Held free = things.Find(held => held.Person == null && held.Move == move);
            if (free == null)
            {
                free = new Held { Move = move, Thing = Instantiate(move == PersonMove.Sweep ? broom : glass, transform).transform };
                things.Add(free);
            }
            free.Person = person;
        }

        private void LateUpdate()
        {
            Shown = 0;
            foreach (Held held in things)
            {
                if (held.Person != null && (!held.Person.isActiveAndEnabled || held.Person.Visible != held.Move)) held.Person = null;
                bool isShown = held.Person != null && held.Person.Strength >= ShownFrom;
                if (held.Thing.gameObject.activeSelf != isShown) held.Thing.gameObject.SetActive(isShown);
                if (!isShown) continue;
                Shown++;
                Place(held.Move, held.Person.MoveTime, held.Person.Strength, out Vector3 place, out Quaternion turn);
                Transform body = held.Person.transform;
                held.Thing.SetPositionAndRotation(body.TransformPoint(place), body.rotation * turn);
            }
        }

        /// <summary>Where the thing is, seen from the person.</summary>
        public static void Place(PersonMove move, float time, float strength, out Vector3 place, out Quaternion turn)
        {
            float much = strength * strength * (3f - 2f * strength);
            if (move == PersonMove.Sweep)
            {
                float stroke = Beat(time, 8f);
                var body = new Vector3(0.03f * stroke, -0.03f - 0.025f * stroke, 0f);
                var lean = new Vector3(0.2f, -0.1f * stroke, 0.04f);
                Vector3 lower = Hand(1f, new Vector3(0.05f + 0.08f * stroke, 0.61f, 0.33f), body, lean, much);
                place = Hand(-1f, new Vector3(0.02f + 0.03f * stroke, 0.87f, 0.21f), body, lean, much);
                turn = FromDown((lower - place).normalized);
                return;
            }
            float once = Mathf.Repeat(time, 6.4f);
            float sip = Soft(1.6f, 2.3f, once) - Soft(3.3f, 4f, once);
            place = Hand(1f, Vector3.Lerp(new Vector3(0.16f, 0.76f, 0.29f), new Vector3(0.04f, 1.08f, 0.275f), sip),
                Vector3.zero, new Vector3(0.02f - 0.07f * sip, 0f, 0.03f * Beat(time, 2f)), much);
            turn = new Quaternion(-0.42f * sip, 0f, 0f, 1f).normalized; // Towards the mouth.
        }

        private static float Beat(float time, float often) => Mathf.Sin(time * often * 2f * Mathf.PI / MoveSeconds);

        /// <summary>smoothstep.</summary>
        private static float Soft(float from, float to, float value)
        {
            float part = Mathf.Clamp01((value - from) / (to - from));
            return part * part * (3f - 2f * part);
        }

        /// <summary>The same way as a hand goes in CozyMove: from its place at rest to its goal, and then along with the back.</summary>
        private static Vector3 Hand(float side, Vector3 goal, Vector3 body, Vector3 lean, float much)
        {
            Vector3 hand = Vector3.Lerp(new Vector3(0.355f, 0.51f, 0.05f), goal, much);
            hand.x *= side;
            lean *= much;
            Quaternion back = new Quaternion(0.5f * lean.x, 0.5f * lean.y, -0.5f * lean.z, 1f).normalized;
            var hips = new Vector3(0f, 0.5f, 0f);
            return hips + back * (hand - hips) + body * much;
        }

        /// <summary>The shortest turn from straight down to this direction.</summary>
        private static Quaternion FromDown(Vector3 way)
        {
            Vector3 around = Vector3.Cross(Vector3.down, way);
            return new Quaternion(around.x, around.y, around.z, 1.0001f + Vector3.Dot(Vector3.down, way)).normalized;
        }
    }
}
