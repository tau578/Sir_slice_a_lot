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

        float _angle, _velocity, _target;

        public Transform LeftPan => leftPan;
        public Transform RightPan => rightPan;

        public void Clear()
        {
            _angle = _velocity = _target = 0f;
            Pose();
        }

        /// <summary>Shares from 0 to 1. The first push is random and does not give away which piece is heavier.</summary>
        public void Weigh(float left, float right)
        {
            float difference = Mathf.Clamp((left - right) / fullTiltDifference, -1f, 1f);
            // The square root makes a small difference visible too.
            _target = Mathf.Sign(difference) * Mathf.Sqrt(Mathf.Abs(difference)) * maximumAngle;
            _velocity = Random.value < 0.5f ? landingKick : -landingKick;
        }

        void Awake() => Pose();

        void Update()
        {
            // A small fixed step: the spring does not blow up after a frame drop.
            float time = Mathf.Min(Time.deltaTime, 0.1f);
            while (time > 0f)
            {
                float step = Mathf.Min(time, 1f / 120f);
                _velocity += (frequency * frequency * (_target - _angle) - 2f * damping * frequency * _velocity) * step;
                _angle += _velocity * step;
                time -= step;
            }
            Pose();
        }

        void Pose()
        {
            beam.localRotation = Quaternion.Euler(0f, 0f, _angle);
            leftPan.position = beam.TransformPoint(Vector3.left * armLength) + Vector3.down * panDrop;
            rightPan.position = beam.TransformPoint(Vector3.right * armLength) + Vector3.down * panDrop;
        }
    }
}
