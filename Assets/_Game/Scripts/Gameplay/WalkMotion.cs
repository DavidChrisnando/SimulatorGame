using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>How the legs and arms of a model may move. CozyWalk.hlsl has the same list.</summary>
    public enum WalkStyle { Trousers, Skirt, BagAtHip, Sits }

    /// <summary>What a person can do while they stand. CozyWalk.hlsl has the same list.</summary>
    public enum PersonMove { None, Pet, Wash, Sit, Sleep, Dance, Sing, Exercise, Stretch, Wave, Clap, Sweep, Drink }

    /// <summary>
    /// Lets the model of a person walk, stand and breathe. It measures how fast the model really moves, so it works for everybody
    /// and nobody has to tell it anything. It never moves the object itself. CozyWalk.hlsl swings the legs and arms while the
    /// phone draws them. Without this component a person looks like the plain model.
    /// </summary>
    [RequireComponent(typeof(MeshRenderer))]
    [DisallowMultipleComponent]
    public sealed class WalkMotion : MonoBehaviour
    {
        // In metres per second. Whatever is slower stands, and whatever is faster was put somewhere else.
        private const float SlowestWalk = 0.15f;
        private const float FastestWalk = 12f;
        private const float LegLength = 0.55f;
        private const float WidestSwing = 0.8f; // Radians. CozyLit.shader has the same number.
        private const float MostLean = 0.2f;    // This one too.

        private const float SecondsToStart = 0.18f;
        private const float SecondsToLean = 0.12f;

        [Tooltip("Only for the owner: the things in the hands. Both arms hold them.")]
        [SerializeField] private Transform hands;

        private MeshRenderer body;
        private WalkStyle style;
        private Vector3 lastPlace;
        private float lastTurn;
        private float step;
        private float swing;
        private float speed;
        private float slowSpeed;
        private float forwards;
        private float sideways;
        private float carries;
        private Vector3 handsPlace;
        private uint shown;
        private float playUntil;

        /// <summary>How far the legs swing now, from 0 for standing to 1 for running.</summary>
        public float Swing => swing / WidestSwing;

        /// <summary>Counts whole double steps up to 1 and starts again.</summary>
        public float Step => step;

        /// <summary>What the shader gets, or 0 before the first picture.</summary>
        public uint Shown => shown;

        public WalkStyle Style => style;

        /// <summary>What they do now, besides walking or standing.</summary>
        public PersonMove Playing { get; private set; }

        /// <summary>The moving model of this person, or null.</summary>
        public static WalkMotion Of(Component person) => person == null ? null : person.GetComponentInChildren<WalkMotion>();

        /// <summary>Starts a movement. Without seconds it goes on until Stop, or until they walk away.</summary>
        public void Play(PersonMove move, float seconds = 0f)
        {
            Playing = move;
            playUntil = seconds > 0f ? Time.time + seconds : float.PositiveInfinity;
        }

        public void Stop() => Playing = PersonMove.None;

        private void Awake()
        {
            body = GetComponent<MeshRenderer>();
            if (hands != null) handsPlace = hands.localPosition;
            Fit(GetComponent<MeshFilter>().sharedMesh);
        }

        /// <summary>GuestLook calls this when someone gets another model, for example to sit down.</summary>
        public void Fit(Mesh model)
        {
            WalkStyle fitting = StyleOf(model != null ? model.name : "");
            if (style == fitting) return;
            style = fitting;
            StandStill();
        }

        /// <summary>Most models wear trousers. A new model with a skirt or a bag needs a place here.</summary>
        public static WalkStyle StyleOf(string model)
        {
            if (model.EndsWith("_Sit") || model.EndsWith("_Sleep")) return WalkStyle.Sits;
            if (model == "Character_Owner_01" || model == "Character_BuSri_01") return WalkStyle.Skirt;
            return model == "Character_Guest_02" ? WalkStyle.BagAtHip : WalkStyle.Trousers;
        }

        /// <summary>A body that is used again starts standing.</summary>
        private void OnEnable() => StandStill();

        private void OnDisable()
        {
            StandStill();
            shown = 0;
            body.SetShaderUserValue(0);
        }

        private void StandStill()
        {
            lastPlace = transform.position;
            lastTurn = transform.eulerAngles.y;
            step = swing = speed = slowSpeed = forwards = sideways = 0f;
            if (hands != null) hands.localPosition = handsPlace;
        }

        // After everything that walks.
        private void LateUpdate()
        {
            float seconds = Time.deltaTime;
            if (seconds <= 0f) return; // The title and the pause screen.
            if (Time.time >= playUntil) Stop();
            if (!body.isVisible)
            {
                if (swing > 0f) StandStill();
                lastPlace = transform.position;
                lastTurn = transform.eulerAngles.y;
                return;
            }
            if (style != WalkStyle.Sits) Walk(seconds);
            Show();
        }

        private void Walk(float seconds)
        {
            Vector3 place = transform.position;
            float turn = transform.eulerAngles.y;
            Vector3 way = place - lastPlace;
            float turned = Mathf.DeltaAngle(lastTurn, turn) * Mathf.Deg2Rad;
            lastPlace = place;
            lastTurn = turn;
            way.y = 0f;
            float measured = way.magnitude / seconds;
            if (measured < SlowestWalk || measured > FastestWalk) measured = 0f;

            carries = Mathf.MoveTowards(carries, HasFullHands ? 1f : 0f, seconds / SecondsToStart);
            bool rests = measured == 0f && swing == 0f && forwards == 0f && sideways == 0f;
            if (rests) return;

            speed = Follow(speed, measured, seconds, 0.05f);
            slowSpeed = Follow(slowSpeed, measured, seconds, 0.22f);

            // Longer steps while hurrying, but not as much longer as the way, so they also get quicker.
            float widest = Mathf.Asin(Mathf.Min(0.28f + 0.105f * speed, 0.66f) * Mathf.Clamp(speed / 0.7f, 0.2f, 1f));
            swing = Mathf.MoveTowards(swing, measured > 0f ? widest : 0f, WidestSwing * seconds / SecondsToStart);
            // One double step covers this much ground. It lies between the way from foot to foot and what the foot does right
            // under the body, where the eye notices sliding.
            float doubleStep = 5f * LegLength * Mathf.Sin(widest);
            step = swing > 0f ? Mathf.Repeat(step + speed * seconds / doubleStep, 1f) : 0f;

            // Leans into the walk, more at the start and a little back at the end, and into a curve.
            float wantedForwards = 0.018f * slowSpeed + 0.045f * (speed - slowSpeed);
            float wantedSideways = measured > 0f ? 0.008f * speed * turned / seconds : 0f;
            forwards = Follow(forwards, Mathf.Clamp(wantedForwards, -0.1f, MostLean), seconds, SecondsToLean);
            sideways = Follow(sideways, Mathf.Clamp(wantedSideways, -0.12f, 0.12f), seconds, SecondsToLean);
            if (measured == 0f && swing == 0f && speed < 0.02f && slowSpeed < 0.1f && Mathf.Abs(forwards) < 0.004f && Mathf.Abs(sideways) < 0.004f)
            {
                speed = slowSpeed = forwards = sideways = 0f; // Exactly at rest, so there is nothing left to work out.
            }
            if (hands != null) hands.localPosition = handsPlace + Vector3.up * Bounce;
        }

        private static float Follow(float from, float to, float seconds, float softness) =>
            Mathf.Lerp(to, from, Mathf.Exp(-seconds / softness));

        /// <summary>The same as in CozyWalk.hlsl, so what the owner carries moves with the arms.</summary>
        private float Bounce => 0.03f * swing * Mathf.Abs(Mathf.Cos(step * 2f * Mathf.PI))
            - 0.3f * LegLength * (1f - Mathf.Cos(swing * Mathf.Sin(step * 2f * Mathf.PI)));

        private bool HasFullHands
        {
            get
            {
                if (hands == null) return false;
                for (int i = 0; i < hands.childCount; i++)
                {
                    if (hands.GetChild(i).gameObject.activeSelf) return true;
                }
                return false;
            }
        }

        /// <summary>
        /// Everything in one number, because Unity keeps one for every renderer. A copy of the material for each person would cost
        /// memory, and other scripts compare the materials. CozyPerson in CozyLit.shader takes it apart again.
        /// </summary>
        private void Show()
        {
            uint number = 1u << 30; // Also keeps it a normal number for graphics chips that read it as one with a decimal point.
            number |= (uint)Mathf.Min(127, (int)(step * 128f));
            number |= (uint)Mathf.RoundToInt(Mathf.Clamp01(swing / WidestSwing) * 63f) << 7;
            number |= Signed(forwards) << 13;
            number |= Signed(sideways) << 19;
            number |= (uint)Mathf.RoundToInt(carries * 7f) << 25;
            number |= ((uint)style & 1u) << 28;
            number |= ((uint)style >> 1) << 31;
            if (number == shown) return;
            shown = number;
            body.SetShaderUserValue(number);
        }

        private static uint Signed(float lean) => (uint)(32 + Mathf.RoundToInt(Mathf.Clamp(lean / MostLean, -1f, 1f) * 31f));
    }
}
