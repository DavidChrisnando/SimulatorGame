using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Gives a guest's model the clothes that belong to the shirt of the hidden simple shape, so the rest of the game
    /// can keep choosing a shirt without knowing about the model. The shirt also decides between the man and the woman.
    /// </summary>
    [RequireComponent(typeof(Renderer))]
    public sealed class GuestLook : MonoBehaviour
    {
        [SerializeField] private Renderer shirt;
        [Tooltip("The shirts of the simple shape, in the same order as the looks.")]
        [SerializeField] private Material[] shirts = new Material[0];
        [SerializeField] private Material[] looks = new Material[0];

        [SerializeField] private Mesh man;
        [SerializeField] private Mesh woman;
        [Tooltip("Only for guests who can sit down. The origin of these is the seat.")]
        [SerializeField] private Mesh manSitting;
        [SerializeField] private Mesh womanSitting;

        private Renderer model;
        private Material shown;
        private bool sits;
        private Vector3 standingPlace;
        private Quaternion standingTurn;

        public bool CanSit => manSitting != null && womanSitting != null;

        public void SitAt(Transform seat)
        {
            if (sits || !CanSit) return;
            sits = true;
            standingPlace = transform.localPosition;
            standingTurn = transform.localRotation;
            transform.SetPositionAndRotation(seat.position, seat.rotation * standingTurn);
            ShowBody();
        }

        public void StandUp()
        {
            if (!sits) return;
            sits = false;
            transform.localPosition = standingPlace;
            transform.localRotation = standingTurn;
            ShowBody();
        }

        private void OnEnable() => Match();

        private void LateUpdate() => Match();

        private void Match()
        {
            if (shirt == null || shirt.sharedMaterial == shown) return;
            if (model == null) model = GetComponent<Renderer>();
            shown = shirt.sharedMaterial;
            int index = System.Array.IndexOf(shirts, shown);
            if (index < 0 || index >= looks.Length) return;
            model.sharedMaterial = looks[index];
            ShowBody();
        }

        private void ShowBody()
        {
            bool isMan = System.Array.IndexOf(shirts, shown) < GuestActor.FirstWoman;
            Mesh body = sits ? (isMan ? manSitting : womanSitting) : isMan ? man : woman;
            if (body == null) return;
            GetComponent<MeshFilter>().sharedMesh = body;
            if (TryGetComponent(out WalkMotion motion)) motion.Fit(body);
        }
    }
}
