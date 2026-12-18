using UnityEngine;

namespace SliceALot.TwinsMotion
{
    /// <summary>A twin made of rigid parts. Show puts all of them into one held pose; nothing moves in between.</summary>
    public sealed class TwinPuppet : MonoBehaviour
    {
        [Tooltip("How far behind the counter it stands, in mock-up units"), SerializeField] float standingDepth = -1.3f;

        [Tooltip("-1 is the left twin, 1 is the right one"), SerializeField] int side;
        [SerializeField] Transform head;
        [Header("Face: left, right")]
        [SerializeField] Transform[] brows;
        [SerializeField] Transform[] eyes;
        [SerializeField] Transform[] pupils;
        [SerializeField] Transform[] shutEyes;
        [SerializeField] Transform[] lids;
        [Header("Mouths")]
        [SerializeField] GameObject smile;
        [SerializeField] GameObject sad;
        [SerializeField] GameObject flat;
        [SerializeField] GameObject gape;
        [SerializeField] GameObject grin;
        [SerializeField] GameObject tongue;
        [Header("Arms: left, right")]
        [SerializeField] ClaySausage[] arms;
        [SerializeField] Transform[] hands;
        [Tooltip("Three fingers of the hand that drums"), SerializeField] Transform[] fingers;

        Vector3[] _browRest, _lidRest, _fingerRest;

        public int Side => side;

        void Awake()
        {
            _browRest = System.Array.ConvertAll(brows, t => t.localPosition);
            _lidRest = System.Array.ConvertAll(lids, t => t.localPosition);
            _fingerRest = System.Array.ConvertAll(fingers, t => t.localPosition);
        }

        public void Show(TwinPose p)
        {
            Film.Put(transform, new Vector3(p.At.x + p.Dx, p.At.y + p.Dy, standingDepth), Film.Euler(0f, -side * 0.28f, p.Lean));
            Film.Put(head, p.HeadShift, Film.Euler(p.HeadPitch, p.HeadYaw, p.HeadRoll));

            Quaternion gaze = Film.Euler(-Mathf.Asin(p.Look.y * 0.6f), Mathf.Asin(p.Look.x * 0.6f), 0f);
            for (int i = 0; i < 2; i++)
            {
                int e = i == 0 ? -1 : 1;
                brows[i].localPosition = _browRest[i] + Vector3.up * ((i == 0 ? p.BrowLeft : p.BrowRight) + 0.18f * (p.Eyes - 1f));
                brows[i].localRotation = Film.Turn(Film.Euler(0f, 0f, e * p.BrowTilt));
                eyes[i].localScale = Vector3.one * p.Eyes;
                eyes[i].gameObject.SetActive(!p.Blink);
                pupils[i].localRotation = Film.Turn(gaze);
                shutEyes[i].gameObject.SetActive(p.Blink);
                lids[i].gameObject.SetActive(p.Lid > 0f && !p.Blink);
                lids[i].localPosition = _lidRest[i] + Vector3.up * (0.18f * p.Eyes * (1.35f - p.Lid));
                lids[i].localScale = Vector3.one * p.Eyes;
            }

            bool open = p.Grin > 0f || p.Gape > 0f;
            grin.SetActive(p.Grin > 0f);
            grin.transform.localScale = new Vector3(1f, p.Grin, 1f);
            gape.SetActive(p.Grin <= 0f && p.Gape > 0f);
            gape.transform.localScale = new Vector3((0.08f + 0.05f * p.Gape) / 0.13f, p.Gape * 0.87f, 1f);
            smile.SetActive(!open && p.Mood > 0);
            sad.SetActive(!open && p.Mood < 0);
            flat.SetActive(!open && p.Mood == 0);
            tongue.SetActive(p.Tongue);

            // A head of the dragon has no arms.
            for (int i = 0; i < arms.Length; i++)
            {
                int s = i == 0 ? -1 : 1;
                TwinPose.Arm arm = (i == 0 ? p.Left : p.Right)
                                   ?? new(new(s * p.Rest.x, p.Rest.y, 0.86f), new(s * 0.95f, -1.82f, 0.3f));
                arms[i].Show(new Vector3(s * 0.56f, -1.08f, 0.02f), arm.Elbow, arm.Hand, 0.2f, 0.18f, 0.14f);
                hands[i].localPosition = Film.Place(arm.Hand + new Vector3(0f, 0.02f, 0.1f));
            }
            for (int i = 0; i < fingers.Length; i++)
                fingers[i].localPosition = _fingerRest[i] + (p.Finger == i ? Vector3.up * 0.09f : Vector3.zero);
        }
    }
}
