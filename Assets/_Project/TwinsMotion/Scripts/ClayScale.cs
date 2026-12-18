using UnityEngine;

namespace SliceALot.TwinsMotion
{
    /// <summary>The two-pan scale as rigid parts. The motion comes from outside, frame by frame.</summary>
    public sealed class ClayScale : MonoBehaviour
    {
        const float Arm = 2.05f;

        [SerializeField] Transform beam;
        [SerializeField] Transform leftPan;
        [SerializeField] Transform rightPan;
        [Tooltip("Where it stands, in mock-up units"), SerializeField] float counter = 0.2f;

        public Transform LeftPan => leftPan;
        public Transform RightPan => rightPan;
        /// <summary>The height of the pans when the beam is level.</summary>
        public float Level => counter + 0.45f;

        /// <param name="tilt">Radians; the right pan is lower if it is positive.</param>
        /// <param name="up">Height above the place on the counter.</param>
        /// <param name="near">How much closer to the viewer.</param>
        public void Show(float tilt, float up, float near)
        {
            gameObject.SetActive(true);
            transform.localPosition = Film.Place(new Vector3(0f, counter + up, 0.75f + near));
            beam.localRotation = Film.Turn(Film.Euler(0f, 0f, -tilt));
            leftPan.localPosition = new Vector3(-Arm * Mathf.Cos(tilt), 0.45f + Arm * Mathf.Sin(tilt), 0f);
            rightPan.localPosition = new Vector3(Arm * Mathf.Cos(tilt), 0.45f - Arm * Mathf.Sin(tilt), 0f);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
