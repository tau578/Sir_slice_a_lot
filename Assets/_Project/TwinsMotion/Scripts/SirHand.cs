using UnityEngine;

namespace SliceALot.TwinsMotion
{
    /// <summary>One hand of the Sir: a glove in one of its poses and a sleeve that goes out of the frame.</summary>
    public sealed class SirHand : MonoBehaviour
    {
        [Tooltip("1 is the right hand, -1 the left one"), SerializeField] int side = 1;
        [SerializeField] Transform glove;
        [Tooltip("Only one is visible at a time"), SerializeField] GameObject[] poses;
        [Tooltip("Beside the glove, not inside it: its far end stays outside the frame"), SerializeField] ClaySausage sleeve;

        /// <param name="shoulder">Where the sleeve ends, outside the frame.</param>
        public void Show(Vector3 position, Quaternion rotation, float size, int pose, Vector3 shoulder)
        {
            glove.gameObject.SetActive(true);
            Film.Put(glove, position, rotation);
            glove.localScale = new Vector3(side * size, size, size);
            for (int i = 0; i < poses.Length; i++) poses[i].SetActive(i == pose);

            Vector3 wrist = position + rotation * new Vector3(side * 0.62f, -0.06f, 0f) * size;
            Vector3 way = (shoulder - wrist).normalized * 0.6f + rotation * new Vector3(side, -0.1f, 0f) * 0.4f;
            way.Normalize();
            float length = (shoulder - wrist).magnitude;
            sleeve.Show(wrist + way * 0.2f, Vector3.Lerp(wrist + way * length * 0.4f, (wrist + shoulder) / 2f, 0.6f), shoulder, 0.25f, 0.34f, 0.44f);
        }

        public void Hide()
        {
            glove.gameObject.SetActive(false);
            sleeve.Hide();
        }
    }
}
