using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>How the legs and arms of a model may move. CozyWalk.hlsl has the same list.</summary>
    public enum WalkStyle { Trousers, Skirt, BagAtHip, Sits }

    /// <summary>
    /// What a person can do while they stand. CozyMoves.hlsl has the same list.
    /// Pet strokes something 0.2 m high whose middle is 0.35 m in front and 0.1 m to the right. Wash holds the hands 0.8 m high and 0.35 m in front.
    /// PlayGuitar fits the guitar of StreetGathering, which has the same place as the body.
    /// Sit needs a seat 0.45 m high under the object, whose front edge is at most 0.2 m in front of it.
    /// Sleep lies on the back with the object's place under the head and the feet behind it (along -Z), at the height of the object,
    /// the same as the models that end in "_Sleep".
    /// </summary>
    public enum PersonMove { None, Pet, Wash, Sit, Sleep, Dance, Sing, Exercise, Stretch, Wave, Clap, Sweep, Drink, LookAround, PlayGuitar }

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

        private const float SecondsToMove = 0.25f;
        private const float SecondsToSit = 0.4f;
        private const float SecondsToLieDown = 0.8f;
        private const float SecondsToWalkAway = 0.12f;
        private const float WayThatEndsMove = 0.1f; // Metres in one go.
        private const float WayBeforeMove = 1f;     // Someone who still walks when a move is asked for may finish this much.
        private const float MoveSeconds = 12.8f;    // CozyMoves.hlsl has the same number. All moves repeat after it.

        [Tooltip("Only for the owner: the things in the hands. Both arms hold them.")]
        [SerializeField] private Transform hands;
        [Tooltip("The simple shapes for the shadows. Empty: the model makes its shadow itself.")]
        [SerializeField] private LighterShapes shadows;

        private MeshRenderer body;
        private BodyShadow shadow; // Null for the exact shadow of the model, or for none.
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
        private Vector3 handsSize;
        private uint shown;
        private float playUntil;
        private PersonMove visible; // What the picture shows, also while it still ends.
        private float strength;
        private bool hasOwnBounds;
        private float since;
        private float walked;
        private float eyes;
        private uint broad;

        /// <summary>How far the legs swing now, from 0 for standing to 1 for running.</summary>
        public float Swing => swing / WidestSwing;

        /// <summary>Counts whole double steps up to 1 and starts again.</summary>
        public float Step => step;

        /// <summary>What the shader gets, or 0 before the first picture.</summary>
        public uint Shown => shown;

        public WalkStyle Style => style;

        /// <summary>What they do now, besides walking or standing.</summary>
        public PersonMove Playing { get; private set; }

        /// <summary>What the picture shows, also while the move still ends, and how much of it, from 0 to 1.</summary>
        public PersonMove Visible => visible;
        public float Strength => strength;

        /// <summary>The seconds in the move, as the shader counts them.</summary>
        public float MoveTime => Mathf.Repeat(Time.time - Detail * 0.1f, MoveSeconds);

        /// <summary>The place of the owner's model, or null.</summary>
        public static Transform Owner { get; private set; }

        /// <summary>Which move is packed into a number for the shader. CozyPerson in CozyLit.shader reads it the same way.</summary>
        public static PersonMove MoveIn(uint number) => ((number >> 7) & 63) == 0 ? (PersonMove)(number & 127) : PersonMove.None;

        /// <summary>The moving model of this person, or null.</summary>
        public static WalkMotion Of(Component person) => person == null ? null : person.GetComponentInChildren<WalkMotion>();

        /// <summary>Starts a movement. Without seconds it goes on until Stop, or until they walk away.</summary>
        public void Play(PersonMove move, float seconds = 0f)
        {
            Playing = move;
            walked = 0f;
            playUntil = seconds > 0f ? Time.time + seconds : float.PositiveInfinity;
        }

        public void Stop() => Playing = PersonMove.None;

        private void Awake()
        {
            body = GetComponent<MeshRenderer>();
            if (shadows != null) shadow = BodyShadow.For(body);
            if (hands != null)
            {
                handsPlace = hands.localPosition;
                handsSize = hands.localScale;
            }
            else if (!TryGetComponent(out MoveNow _)) gameObject.AddComponent<MoveNow>(); // Everybody but the owner, whom the player moves.
            Fit(GetComponent<MeshFilter>().sharedMesh);
        }

        /// <summary>GuestLook calls this when someone gets another model, for example to sit down.</summary>
        public void Fit(Mesh model)
        {
            string id = model != null ? model.name : "";
            if (shadow != null)
            {
                shadow.Fit(shadows.For(model));
                shadow.Show(shown); // A shadow that is new now doesn't know yet how the person stands.
            }
            if (hasOwnBounds && visible != PersonMove.Sleep) UseBoundsOfModel();
            eyes = EyesOf(id);
            broad = BroadOf(id);
            WalkStyle fitting = StyleOf(id);
            if (style == fitting) return;
            style = fitting;
            EndMoveAtOnce();
            StandStill();
        }

        /// <summary>Most models wear trousers. A new model with a skirt or a bag needs a place here.</summary>
        public static WalkStyle StyleOf(string model)
        {
            if (model.EndsWith("_Sit") || model.EndsWith("_Sleep")) return WalkStyle.Sits;
            if (model == "Character_Owner_01" || model == "Character_BuSri_01") return WalkStyle.Skirt;
            return model == "Character_Guest_02" ? WalkStyle.BagAtHip : WalkStyle.Trousers;
        }

        /// <summary>The height of the eyes, so they can close. 0 for glasses, for eyes that are closed already and for unknown models.</summary>
        private static float EyesOf(string model)
        {
            switch (model)
            {
                case "Character_Owner_01": return 1.306f;
                case "Character_Owner_02": return 1.303f;
                case "Character_Guest_01": return 1.364f;
                case "Character_Guest_01_Room": return 1.33f;
                case "Character_Guest_02": return 1.318f;
                case "Character_Guest_02_Room": return 1.285f;
                case "Character_PakJoko_01": return 1.303f;
                case "Character_Dimas_01":
                case "Character_Dimas_02": return 1.33f;
                default: return 0f;
            }
        }

        /// <summary>Whose body comes close to the arms. CozyMove explains the numbers. A new model may need a place here.</summary>
        private static uint BroadOf(string model)
        {
            switch (model)
            {
                case "Character_BuSri_01": return 1;
                case "Character_PakRT_01":
                case "Character_Dimas_01":
                case "Character_Dimas_02": return 2;
                case "Character_PakJoko_01": return 3;
                default: return 0;
            }
        }

        /// <summary>A body that is used again starts standing.</summary>
        private void OnEnable()
        {
            if (hands != null) Owner = transform;
            StandStill();
        }

        private void OnDisable()
        {
            if (Owner == transform) Owner = null;
            Stop();
            EndMoveAtOnce();
            StandStill();
            shown = 0;
            Tell(0);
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
            // At the start both models of the owner are on for a moment, and the one that is switched off takes the place with it.
            if (hands != null && Owner == null) Owner = transform;
            float seconds = Time.deltaTime;
            if (seconds <= 0f) return; // The title and the pause screen.
            if (Time.time >= playUntil) Stop();
            if (!body.isVisible && (shadow == null || !shadow.IsVisible))
            {
                if (swing > 0f) StandStill();
                if (Playing != PersonMove.None || visible != PersonMove.None)
                {
                    // They are in the middle of it when they come into the picture.
                    WatchWay(Measure(seconds), seconds);
                    Move(MoveNowWanted, 100f);
                    Show();
                }
                lastPlace = transform.position;
                lastTurn = transform.eulerAngles.y;
                return;
            }
            if (style != WalkStyle.Sits) Walk(seconds);
            Show();
        }

        private float Measure(float seconds)
        {
            Vector3 way = transform.position - lastPlace;
            way.y = 0f;
            float measured = way.magnitude / seconds;
            return measured < SlowestWalk || measured > FastestWalk ? 0f : measured;
        }

        /// <summary>Whoever walks away stops what they were doing. A small push does not count.</summary>
        private void WatchWay(float measured, float seconds)
        {
            walked = measured > 0f ? walked + measured * seconds : 0f;
            if (Playing != PersonMove.None && walked > (visible != PersonMove.None ? WayThatEndsMove : WayBeforeMove)) Stop();
        }

        // For a move they put everything down for a moment.
        private bool HandsAreBusy => HasFullHands && Playing == PersonMove.None;

        private PersonMove MoveNowWanted => style == WalkStyle.Sits ? PersonMove.None : Playing;

        private void ShowCarried(bool isShown)
        {
            if (hands != null) hands.localScale = isShown ? handsSize : Vector3.zero;
        }

        /// <summary>Goes a part of the way into a move, or out of the one before.</summary>
        private void Move(PersonMove wanted, float part)
        {
            if (visible != wanted)
            {
                float seconds = walked > 0f ? SecondsToWalkAway : SecondsFor(visible);
                strength = Mathf.MoveTowards(strength, 0f, part / seconds);
                // As soon as nothing of it is left in the picture. Otherwise the person stands already while the rest still waits for it.
                if (Steps(strength) > 0) return;
                strength = 0f;
                if (visible == PersonMove.Sleep) UseBoundsOfModel();
                visible = wanted;
                since = Time.time;
                ShowCarried(visible == PersonMove.None);
                HandThings.Give(this);
                // Someone who lies takes up another place than the model, and would vanish at the edge of the picture.
                if (visible == PersonMove.Sleep) SetBounds(new Bounds(new Vector3(0f, 0.85f, -0.5f), new Vector3(1.4f, 1.9f, 2.4f)));
            }
            if (visible != PersonMove.None) strength = Mathf.MoveTowards(strength, 1f, part / SecondsFor(visible));
        }

        /// <summary>How much of a move the shader shows. The number for it has room for 31 steps.</summary>
        private static int Steps(float strength) => Mathf.RoundToInt(strength * 31f);

        private static float SecondsFor(PersonMove move) =>
            move == PersonMove.Sleep ? SecondsToLieDown : move == PersonMove.Sit || move == PersonMove.Pet ? SecondsToSit : SecondsToMove;

        /// <summary>Someone who gets up takes as much room as their model again, and so does their shadow.</summary>
        private void UseBoundsOfModel()
        {
            Mesh model = GetComponent<MeshFilter>().sharedMesh;
            if (model != null) SetBounds(model.bounds);
            hasOwnBounds = true; // From now on Unity doesn't follow the model by itself.
        }

        private void EndMoveAtOnce()
        {
            if (visible == PersonMove.Sleep) UseBoundsOfModel();
            visible = PersonMove.None;
            strength = 0f;
            ShowCarried(true);
        }

        private void Walk(float seconds)
        {
            float measured = Measure(seconds);
            float turn = transform.eulerAngles.y;
            float turned = Mathf.DeltaAngle(lastTurn, turn) * Mathf.Deg2Rad;
            lastPlace = transform.position;
            lastTurn = turn;
            WatchWay(measured, seconds);

            carries = Mathf.MoveTowards(carries, HandsAreBusy && visible == PersonMove.None ? 1f : 0f, seconds / SecondsToStart);
            // The legs wait for the end of a move, and a move waits until they stand.
            bool stands = swing == 0f && forwards == 0f && sideways == 0f;
            if (visible != PersonMove.None || (stands && measured == 0f && carries == 0f)) Move(MoveNowWanted, seconds);
            if (visible != PersonMove.None || (stands && measured == 0f)) return;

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
            uint legs = (uint)Mathf.RoundToInt(Mathf.Clamp01(swing / WidestSwing) * 63f);
            uint much = visible == PersonMove.None ? 0u : (uint)Steps(strength);
            if (legs == 0 && much > 0)
            {
                number |= (uint)visible;
                number |= much << 13;
                number |= Detail << 18;
                number |= broad << 25;
            }
            else
            {
                // Without a swing the step stays 0, because then its place says which move it is.
                if (legs > 0) number |= (uint)Mathf.Min(127, (int)(step * 128f));
                number |= legs << 7;
                number |= Signed(forwards) << 13;
                number |= Signed(sideways) << 19;
                number |= (uint)Mathf.RoundToInt(carries * 7f) << 25;
            }
            number |= ((uint)style & 1u) << 28;
            number |= ((uint)style >> 1) << 31;
            if (number == shown) return;
            shown = number;
            Tell(number);
        }

        private void Tell(uint number)
        {
            body.SetShaderUserValue(number);
            if (shadow != null) shadow.Show(number);
        }

        private void SetBounds(Bounds bounds)
        {
            body.localBounds = bounds;
            if (shadow != null) shadow.Reach(bounds);
        }

        /// <summary>When a move began, in tenths of a second. Everybody dances in one beat. For sleepers it is the height of the eyes.</summary>
        private uint Detail
        {
            get
            {
                if (visible == PersonMove.Sleep) return eyes > 0f ? (uint)Mathf.RoundToInt((eyes - 1.2f) / 0.0015f) : 0u;
                if (visible == PersonMove.Dance || visible == PersonMove.Exercise || visible == PersonMove.Clap || visible == PersonMove.PlayGuitar) return 0u;
                return (uint)Mathf.Min(127, (int)(Mathf.Repeat(since, MoveSeconds) * 10f));
            }
        }

        private static uint Signed(float lean) => (uint)(32 + Mathf.RoundToInt(Mathf.Clamp(lean / MostLean, -1f, 1f) * 31f));
    }
}
