using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// The children on the square: three play football, two turn a rope for a third, and one has a kite. The owner can kick the ball by
    /// walking against it. It is only for fun and never brings money. Children and sellers come and go while the player doesn't look.
    /// </summary>
    public sealed class SquareLife : MonoBehaviour
    {
        private const float BallRadius = 0.14f;
        private const float BallSpeed = 4.2f;      // Metres per second when it leaves the foot.
        private const float SlowestBall = 0.8f;
        private const float BehindBall = 0.3f;
        private const float OwnerKicksAt = 0.55f;
        private const float OwnerKickMetres = 3.6f;
        private const float SecondsBetweenOwnerKicks = 0.6f;
        private const float PassMetres = 0.8f;     // How far from a child the ball may arrive.
        private const float SecondsPerTurn = 0.95f; // Of the rope.
        private const float JumpHeight = 0.24f;

        [SerializeField] private HotelDirector director;
        [Tooltip("Everything that goes home with the children: they, their things and the parents who watch.")]
        [SerializeField] private GameObject children;
        [Tooltip("The sellers beside the food carts.")]
        [SerializeField] private Transform[] sellers = new Transform[0];

        [Header("Football")]
        [SerializeField] private SquareKid[] players = new SquareKid[0];
        [SerializeField] private Transform ball;
        [Tooltip("The middle of the field and half its size, in the world.")]
        [SerializeField] private Vector3 field = new Vector3(2.2f, 0.08f, -27.4f);
        [SerializeField] private Vector3 fieldHalf = new Vector3(4.9f, 0f, 2.7f);

        [Header("Rope and kite")]
        [SerializeField] private Transform rope;
        [SerializeField] private SquareKid jumper;
        [SerializeField] private Transform kite;
        [SerializeField] private Transform kiteLine;
        [SerializeField] private Transform kiteHand;

        private Vector3[] homes;
        private Vector3 ballTarget;
        private float ballWay;
        private int next;
        private float nextOwnerKick;
        private Vector3 kiteHome;
        private Quaternion kiteTurn;

        private Vector3 Owner => director.OwnerPosition;

        /// <summary>Where the ball is now, in the world.</summary>
        public Vector3 Ball => ball.position;

        private void Start()
        {
            homes = new Vector3[players.Length];
            for (int i = 0; i < players.Length; i++) homes[i] = players[i].transform.position;
            ballTarget = ball.position;
            kiteHome = kite.position;
            kiteTurn = kite.rotation;
            ShowPeople(false); // Nobody has seen the square yet.
        }

        private void Update()
        {
            ShowPeople(true);
            if (!children.activeSelf || Time.deltaTime <= 0f) return;
            if (players.Length > 1) PlayFootball();
            JumpRope();
            FlyKite();
        }

        private void PlayFootball()
        {
            MoveBall();
            Vector3 away = ball.position - Owner;
            away.y = 0f;
            if (Time.time >= nextOwnerKick && away.magnitude < OwnerKicksAt && Mathf.Abs(ball.position.y - Owner.y) < 1f)
            {
                nextOwnerKick = Time.time + SecondsBetweenOwnerKicks;
                Vector3 direction = away.sqrMagnitude > 0.0001f ? away.normalized : director.Owner.transform.forward;
                Vector3 target = OnField(ball.position + direction * OwnerKickMetres);
                // At the edge it comes back past the owner.
                if ((target - ball.position).magnitude < 1f) target = OnField(ball.position + (field - ball.position).normalized * OwnerKickMetres);
                Send(target);
                next = ClosestTo(ballTarget);
            }

            for (int i = 0; i < players.Length; i++)
            {
                if (i != next)
                {
                    if (players[i].RunTo(homes[i], Owner)) players[i].LookAt(ball.position);
                    continue;
                }
                // Behind the ball, seen from whoever gets it afterwards.
                int after = (i + 1) % players.Length;
                Vector3 forwards = homes[after] - ballTarget;
                forwards.y = 0f;
                Vector3 place = ballTarget - forwards.normalized * BehindBall;
                place.y = players[i].transform.position.y;
                bool isThere = players[i].RunTo(place, Owner);
                if (!isThere) continue;
                players[i].LookAt(homes[after]);
                if (ballWay > 0.05f || Vector3.Angle(players[i].transform.forward, forwards) > 20f) continue;
                players[i].Kick();
                Vector2 aside = Random.insideUnitCircle * PassMetres;
                Send(OnField(homes[after] + new Vector3(aside.x, 0f, aside.y)));
                next = after;
            }
        }

        private void Send(Vector3 target)
        {
            ballTarget = target;
            ballWay = (target - ball.position).magnitude;
        }

        private void MoveBall()
        {
            Vector3 way = ballTarget - ball.position;
            float left = way.magnitude;
            if (left < 0.01f)
            {
                ballWay = 0f;
                return;
            }
            float speed = Mathf.Max(SlowestBall, BallSpeed * Mathf.Sqrt(Mathf.Clamp01(left / Mathf.Max(0.5f, ballWay))));
            float metres = Mathf.Min(left, speed * Time.deltaTime);
            ball.position += way / left * metres;
            ball.Rotate(Vector3.Cross(Vector3.up, way / left), metres / BallRadius * Mathf.Rad2Deg, Space.World);
            if (metres >= left) ballWay = 0f;
        }

        private Vector3 OnField(Vector3 place) => new Vector3(Mathf.Clamp(place.x, field.x - fieldHalf.x, field.x + fieldHalf.x), field.y + BallRadius,
            Mathf.Clamp(place.z, field.z - fieldHalf.z, field.z + fieldHalf.z));

        private int ClosestTo(Vector3 place)
        {
            int best = 0;
            for (int i = 1; i < players.Length; i++)
            {
                if ((players[i].transform.position - place).sqrMagnitude < (players[best].transform.position - place).sqrMagnitude) best = i;
            }
            return best;
        }

        private void JumpRope()
        {
            float turn = Time.time / SecondsPerTurn * 2f * Mathf.PI;
            rope.localRotation = Quaternion.Euler(turn * Mathf.Rad2Deg % 360f, 0f, 0f);
            jumper.Height = Mathf.Max(0f, Mathf.Cos(turn)) * JumpHeight; // In the air while the rope is under the feet.
        }

        private void FlyKite()
        {
            float time = Time.time;
            kite.position = kiteHome + new Vector3(0.7f * Mathf.Sin(time * 0.7f), 0.3f * Mathf.Sin(time * 1.1f), 0.25f * Mathf.Sin(time * 0.5f));
            kite.rotation = kiteTurn * Quaternion.Euler(0f, 0f, 14f * Mathf.Sin(time * 0.9f));
            Vector3 way = kite.position - kiteHand.position;
            kiteLine.SetPositionAndRotation(kiteHand.position + way * 0.5f, Quaternion.LookRotation(way));
            kiteLine.localScale = new Vector3(1f, 1f, way.magnitude);
        }

        private void ShowPeople(bool onlyOutOfSight)
        {
            Show(children, director.Game.AreChildrenOnSquare, onlyOutOfSight && IsAnyChildSeen());
            foreach (Transform seller in sellers)
            {
                if (seller != null) Show(seller.gameObject, director.Game.AreSquareCartsOpen, onlyOutOfSight && IsSeen(seller.position));
            }
        }

        private bool IsAnyChildSeen()
        {
            if (children.activeSelf == director.Game.AreChildrenOnSquare) return false; // Nothing changes, so it doesn't matter.
            foreach (SquareKid player in players) if (IsSeen(player.transform.position)) return true;
            return IsSeen(jumper.transform.position) || IsSeen(kiteHand.position) || IsSeen(kite.position);
        }

        private static bool IsSeen(Vector3 place) => QuietStreet.Here != null && QuietStreet.Here.IsSeen(place);

        private static void Show(GameObject thing, bool isThere, bool isSeen)
        {
            if (thing.activeSelf != isThere && !isSeen) thing.SetActive(isThere);
        }
    }
}
