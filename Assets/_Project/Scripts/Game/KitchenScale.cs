using SliceALot.Core;
using UnityEngine;

namespace SliceALot.Game
{
    /// <summary>A scale for one customer. The mark at the top of the dial is the share this customer is owed.</summary>
    public sealed class KitchenScale : MonoBehaviour
    {
        [SerializeField] Transform needle;
        [Tooltip("The top of the plate: the piece lies here"), SerializeField] Transform plate;
        [Tooltip("Width of the plate at scale 1"), SerializeField] float plateWidth = 1.7f;

        [Header("Swing")]
        [SerializeField] float frequency = 5f;
        [SerializeField] float damping = 0.3f;
        [Tooltip("Largest push when the piece lands, degrees per second"), SerializeField] float landingKick = 250f;

        Swing _swing;
        double _fair;

        public Transform Plate => plate;
        public float PlateWidth => plateWidth;

        /// <summary>The plate is empty, so the needle shows that the customer has got nothing yet.</summary>
        public void Clear(double fair)
        {
            _fair = fair;
            float empty = (float)Dial.Angle(0, fair);
            _swing = new Swing { Angle = empty, Target = empty };
            Pose();
        }

        /// <summary>The push is random, so the first swing does not give the share away.</summary>
        public void Weigh(double share)
        {
            _swing.Target = (float)Dial.Angle(share, _fair);
            _swing.Velocity = Random.Range(-landingKick, landingKick);
        }

        void Update()
        {
            _swing.Advance(Time.deltaTime, frequency, damping);
            Pose();
        }

        void Pose() => needle.localRotation = Quaternion.Euler(0f, 0f, -_swing.Angle);
    }
}
