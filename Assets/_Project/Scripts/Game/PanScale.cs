using UnityEngine;

namespace SliceALot.Game
{
    /// <summary>A scale with two pans. It swings like a pendulum and takes a while to settle.</summary>
    public sealed class PanScale : MonoBehaviour
    {
        [SerializeField] Transform beam;
        [SerializeField] Transform leftPan;
        [SerializeField] Transform rightPan;
        [SerializeField] float armLength = 1.9f;
        [SerializeField] float panDrop = 1.2f;

        [Header("Swing")]
        [SerializeField] float maximumAngle = 14f;
        [Tooltip("Difference in shares at which the beam is fully tilted"), SerializeField] float fullTiltDifference = 0.3f;
        [SerializeField] float frequency = 4.5f;
        [SerializeField] float damping = 0.2f;
        [Tooltip("Push when the pieces land, degrees per second"), SerializeField] float landingKick = 70f;

        Swing _swing;

        public Transform LeftPan => leftPan;
        public Transform RightPan => rightPan;

        public void Clear()
        {
            _swing = default;
            Pose();
        }

        /// <summary>Shares from 0 to 1. The first push is random and does not give away which piece is heavier.</summary>
        public void Weigh(float left, float right)
        {
            float difference = Mathf.Clamp((left - right) / fullTiltDifference, -1f, 1f);
            // The square root makes a small difference visible too.
            _swing.Target = Mathf.Sign(difference) * Mathf.Sqrt(Mathf.Abs(difference)) * maximumAngle;
            _swing.Velocity = Random.value < 0.5f ? landingKick : -landingKick;
        }

        void Awake() => Pose();

        void Update()
        {
            _swing.Advance(Time.deltaTime, frequency, damping);
            Pose();
        }

        void Pose()
        {
            beam.localRotation = Quaternion.Euler(0f, 0f, _swing.Angle);
            leftPan.position = beam.TransformPoint(Vector3.left * armLength) + Vector3.down * panDrop;
            rightPan.position = beam.TransformPoint(Vector3.right * armLength) + Vector3.down * panDrop;
        }
    }
}
