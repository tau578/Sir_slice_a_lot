using UnityEngine;

namespace SliceALot.TwinsMotion
{
    /// <summary>
    /// The Sir's right hand with the knife. The knife goes where the cut says; everything behind it answers: the glove turns
    /// round the handle to face the arm, the wrist takes the rest of the bend, the elbow trails behind.
    /// </summary>
    public sealed class KnifeHand : MonoBehaviour
    {
        public const float Size = 0.82f;
        /// <summary>The middle of the handle in the knife's own units: the glove turns round it.</summary>
        public static readonly Vector3 Grip = new(-0.36f, 0f, -0.2f);

        const float Forearm = 2.5f, WristLimit = 62f, LongestStep = 0.004f;
        static readonly Vector3 Shoulder = new(4.9f, -3.5f, 5.6f), Rest = new Vector3(0.8f, -0.6f, 0.1f).normalized;

        [SerializeField] Transform knife;
        [Tooltip("Inside the knife, its pivot is in the middle of the handle"), SerializeField] Transform glove;
        [Tooltip("Beside the knife, not inside it"), SerializeField] ClaySausage sleeve;

        bool _moving;
        float _roll, _rollSpeed, _tilt, _tiltSpeed;
        Vector3 _elbow, _elbowSpeed, _shoulder, _shoulderSpeed, _wrist, _cuff;
        Quaternion _turn;

        /// <summary>For checks from outside: how far the wrist is bent, in degrees.</summary>
        public float WristBend { get; private set; }

        /// <summary>Moves the cut on and shows the hand.</summary>
        public void Follow(SawCut cut, float seconds)
        {
            if (cut.IsOver)
            {
                Hide();
                return;
            }
            int steps = Mathf.CeilToInt(seconds / LongestStep);
            for (int i = 0; i < steps; i++)
            {
                cut.Advance(seconds / steps);
                Pull(cut.Position, cut.Rotation, cut.Turn, seconds / steps);
            }
            if (!_moving) return;

            knife.gameObject.SetActive(true);
            Film.Put(knife, cut.Position, cut.Rotation);
            knife.localScale = Vector3.one * Size;
            glove.localRotation = Film.Turn(_turn);
            sleeve.Show(_wrist + _cuff * 0.14f, _elbow, _shoulder, 0.25f, 0.33f, 0.46f, _cuff);
        }

        public void Hide()
        {
            _moving = false;
            knife.gameObject.SetActive(false);
            sleeve.Hide();
        }

        void Pull(Vector3 position, Quaternion rotation, float bladeTurn, float dt)
        {
            Vector3 handle = rotation * Vector3.up;
            Vector3 want = ((Shoulder - position).normalized * 0.35f + Rest * 0.65f).normalized;
            // The elbow swings out when the knife is upright and drops when it lies flat: the forearm stays across the handle.
            Vector3 across = (want - handle * Vector3.Dot(want, handle)).normalized;
            Vector3 inHand = Quaternion.Inverse(rotation * Film.About(Vector3.up, -bladeTurn)) * want;
            float roll = Mathf.Atan2(-inHand.z, inHand.x) * Mathf.Rad2Deg;
            // Always from the same side, or the hand would flip over in the middle of a level cut.
            if (roll < -70f) roll += 360f;
            roll = Mathf.Clamp(roll, -70f, 150f) * Mathf.Deg2Rad;
            float tilt = Mathf.Clamp(Mathf.Asin(Mathf.Clamp(inHand.y, -1f, 1f)) * 0.3f, -16f * Mathf.Deg2Rad, 16f * Mathf.Deg2Rad);
            if (!_moving) (_roll, _tilt, _rollSpeed, _tiltSpeed) = (roll, tilt, 0f, 0f);
            Film.Spring(ref _roll, ref _rollSpeed, roll, 5f, 0.8f, dt);
            Film.Spring(ref _tilt, ref _tiltSpeed, tilt, 4f, 0.55f, dt);

            _turn = Film.About(Vector3.up, _roll - bladeTurn) * Film.About(Vector3.forward, _tilt);
            _wrist = position + rotation * (Grip + _turn * (new Vector3(0.62f, -0.06f, 0f) - Grip)) * Size;
            _cuff = rotation * _turn * new Vector3(1f, -0.1f, 0f).normalized;

            Vector3 elbow = _wrist + (_cuff * 0.5f + across * 0.2f + want * 0.4f).normalized * Forearm + new Vector3(0.15f, -0.3f, 0.5f);
            // Low down it passes in front of the counter.
            elbow.z = Mathf.Max(elbow.z, Mathf.Lerp(3.1f, 1.5f, Mathf.SmoothStep(0f, 1f, (elbow.y - 0.6f) / 1.2f)));
            Vector3 shoulder = Shoulder + position * 0.12f;
            if (!_moving) (_elbow, _shoulder, _elbowSpeed, _shoulderSpeed) = (elbow, shoulder, Vector3.zero, Vector3.zero);
            Film.Spring(ref _elbow, ref _elbowSpeed, elbow, 2.8f, 0.5f, dt);
            Film.Spring(ref _shoulder, ref _shoulderSpeed, shoulder, 1.8f, 0.7f, dt);

            // The forearm keeps its length and the wrist never breaks.
            Vector3 forearm = _elbow - _wrist;
            float length = Mathf.Clamp(forearm.magnitude, Forearm * 0.85f, Forearm * 1.15f);
            forearm = Vector3.RotateTowards(_cuff, forearm.normalized, WristLimit * Mathf.Deg2Rad, 0f);
            _elbow = _wrist + forearm * length;
            WristBend = Vector3.Angle(_cuff, forearm);
            _moving = true;
        }
    }
}
