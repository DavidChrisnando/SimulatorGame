using System.Collections;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>
    /// After a vehicle hit the owner: the picture goes dark, and the owner stands in front of the village clinic, where the midwife
    /// has a friendly word. It costs no money, no guest and no rating, only the walk back. The clock stands still meanwhile.
    /// </summary>
    public sealed class ClinicVisit : MonoBehaviour
    {
        private const float SecondsBefore = 1.1f; // The bump itself takes a second.
        private const float SecondsOfFading = 0.5f;
        private const float SecondsInTheDark = 0.7f;
        private const float StillThere = 0.3f; // Metres. After that the gateway is back, because its post is solid.
        private const int Opens = 7 * 60;
        private const int Closes = 17 * 60;

        [SerializeField] private HotelDirector director;
        [SerializeField] private FollowCamera followCamera;
        [SerializeField] private ChoicePanel panel;
        [Tooltip("Covers the whole screen, and also catches the taps.")]
        [SerializeField] private CanvasGroup dark;
        [SerializeField] private GameObject midwife;
        [Tooltip("Its post covers the sign of the clinic for someone who wakes up there.")]
        [SerializeField] private HideWhenBlocking gateway;

        /// <summary>On the pavement in front of the midwife. The post of the gateway reaches to x 19.35, and past x 20 the owner is outside.</summary>
        public static readonly Vector3 WakesAt = new Vector3(19.9f, 0f, 3.4f);

        private bool wasThere;
        private bool justWoke;

        /// <summary>True from the bump until the midwife speaks.</summary>
        public bool IsBusy { get; private set; }

        private OwnerBump bump;

        private void Awake() => bump = director.Owner.GetComponent<OwnerBump>();

        private void OnEnable() => bump.Happened += BringAfterHit;

        private void OnDisable() => bump.Happened -= BringAfterHit;

        private void Start() => dark.gameObject.SetActive(false);

        private void BringAfterHit(Vector3 vehicle) => Recover();

        private void Update()
        {
            int minute = director.Game.Clock.MinuteOfDay;
            // At night she comes out for the owner, and goes in again when the talk is over.
            bool isOut = IsBusy || panel.IsOpen && midwife.activeSelf || minute >= Opens && minute < Closes;
            if (midwife.activeSelf != isOut) midwife.SetActive(isOut);

            if (!justWoke || IsBusy || panel.IsOpen || Vector3.Distance(director.Owner.transform.position, WakesAt) < StillThere) return;
            justWoke = false;
            followCamera.AlsoHides = null;
        }

        /// <summary>Brings the owner to the clinic. Does nothing while it is already happening.</summary>
        public void Recover()
        {
            if (!IsBusy) StartCoroutine(BringThere());
        }

        private IEnumerator BringThere()
        {
            OwnerController owner = director.Owner;
            IsBusy = true;
            owner.SetBlocked(this, true);
            yield return new WaitForSeconds(SecondsBefore);
            dark.gameObject.SetActive(true);
            yield return Fade(0f, 1f);
            owner.MoveTo(WakesAt, Quaternion.identity); // Towards the clinic, so the player sees where they are.
            justWoke = true;
            followCamera.AlsoHides = gateway;
            followCamera.FaceNorth();
            followCamera.JumpToOwner();
            yield return new WaitForSeconds(SecondsInTheDark);
            yield return Fade(1f, 0f);
            dark.gameObject.SetActive(false);

            GameTexts texts = director.Texts;
            string words = wasThere ? director.RandomLine("clinic.say") : "clinic.first";
            wasThere = true;
            panel.Talk(texts.Get("clinic.midwife"), Portrait.None, texts.Get(words), texts.Get("talk.answer"), new Choice(texts.Get("clinic.thanks"), null));
            owner.SetBlocked(this, false);
            IsBusy = false;
        }

        private IEnumerator Fade(float from, float to)
        {
            for (float time = 0f; time < SecondsOfFading; time += Time.deltaTime)
            {
                dark.alpha = Mathf.Lerp(from, to, time / SecondsOfFading);
                yield return null;
            }
            dark.alpha = to;
        }
    }
}
