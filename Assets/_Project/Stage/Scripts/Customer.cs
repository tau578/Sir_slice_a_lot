using SliceALot.TwinsMotion;
using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>One customer: a puppet with the twins' poses, its own size and its own places. Mock-up units, z towards the player.</summary>
    public sealed class Customer : MonoBehaviour
    {
        // Where hands lie on the counter, how far its edge is, and how far down and forward an arm of size 1 reaches.
        const float Counter = 0.4f, Edge = -0.9f, Reach = -2.9f, Forward = 0.86f;

        [SerializeField] TwinPuppet puppet;
        [Header("The centre of the head")]
        [Tooltip("At the side of the item"), SerializeField] Vector3 waiting = new(2.25f, 2.42f, -1.3f);
        [Tooltip("Behind the scale"), SerializeField] Vector3 weighing = new(1.02f, 2.95f, -1.3f);
        [SerializeField] float size = 1f;
        [SerializeField] float weighingSize = 1f;
        [Tooltip("Steps by which the waiting is shifted, so that nobody moves together"), SerializeField] int shift;
        [Tooltip("When the counter is too far for the hands"), SerializeField] Stance stance;
        [Header("Only a head of the dragon has a neck")]
        [SerializeField] ClaySausage neck;
        [Tooltip("Where the neck leaves the body"), SerializeField] Vector3 neckRoot;

        public int Side => puppet.Side;
        public int Shift => shift;
        public Stance Stance => stance;
        /// <summary>The pitch of the voice: whoever is bigger speaks lower.</summary>
        public float Voice => Mathf.Pow(size, -0.5f);

        public Vector3 Place(float middle) => Vector3.Lerp(waiting, weighing, middle);

        /// <summary>The gaze to a point in the scene.</summary>
        public Vector2 GazeTo(Vector2 point, float middle)
        {
            Vector3 at = Place(middle);
            return new Vector2(Mathf.Clamp((point.x - at.x) * 0.36f, -0.95f, 0.95f), Mathf.Clamp((point.y - at.y) * 0.6f, -0.9f, 0.85f));
        }

        /// <param name="middle">0 at the side of the item, 1 behind the scale.</param>
        /// <param name="sunk">1 is out of sight behind the counter.</param>
        public void Show(TwinPose pose, float middle, float sunk = 0f) => Stand(pose, Place(middle), Mathf.Lerp(size, weighingSize, middle), sunk);

        /// <summary>Anywhere else: in the main menu and at the end.</summary>
        /// <param name="at">The centre of the head.</param>
        public void Stand(TwinPose pose, Vector3 at, float s, float sunk = 0f)
        {
            gameObject.SetActive(sunk < 1f);
            if (sunk >= 1f)
            {
                if (neck != null) neck.Hide();
                return;
            }
            float down = sunk * (at.y + 1.6f * s);
            pose.At = Vector2.zero;
            float rest = (Counter - at.y) / s;
            pose.Rest.y = rest;
            if (rest < Reach || at.z + Forward * s < Edge)
            {
                pose.Left = Folded(pose.Left, -1);
                pose.Right = Folded(pose.Right, 1);
            }
            Film.Put(transform, at + Vector3.down * down, Quaternion.identity);
            transform.localScale = Vector3.one * s;
            puppet.Show(pose);
            if (neck != null) ShowNeck(pose, at, s, down);
        }

        TwinPose.Arm Folded(TwinPose.Arm? arm, int which) => arm is { } raised && raised.Hand.y > -1.8f ? raised : Stances.Idle(stance, Side, which);

        // Out of the body to the side and up to the head, round the item.
        void ShowNeck(TwinPose pose, Vector3 at, float s, float down)
        {
            Quaternion lean = Film.About(Vector3.forward, pose.Lean);
            Vector3 head = at + new Vector3(pose.Dx, pose.Dy, 0f) * s + lean * (pose.HeadShift + new Vector3(0f, -0.3f, -0.12f)) * s;
            var middle = new Vector3(Mathf.Lerp(neckRoot.x, at.x, 0.92f) + pose.Dx * s * 0.4f, Mathf.Lerp(neckRoot.y, head.y, 0.3f), Mathf.Lerp(neckRoot.z, head.z, 0.5f));
            Vector3 sink = Vector3.down * down;
            neck.Show(head + sink, middle + sink, neckRoot + sink, 0.26f * s, 0.36f * s, 0.5f * s);
        }
    }
}
