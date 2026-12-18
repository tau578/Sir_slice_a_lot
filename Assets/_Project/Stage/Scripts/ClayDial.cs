using SliceALot.TwinsMotion;
using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>A kitchen scale for one customer. The motion comes from outside, step by step.</summary>
    public sealed class ClayDial : MonoBehaviour
    {
        /// <summary>The radius of the plate at size 1.</summary>
        public const float PlateRadius = 0.8f;
        const float PlateHeight = 1.14f;

        [SerializeField] Transform needle;
        [SerializeField] Transform plate;

        public Transform Plate => plate;

        /// <summary>Where the plate is when the scale stands at this place.</summary>
        public static Vector3 PlateAt(Vector3 place, float size) => place + Vector3.up * (PlateHeight * size);

        /// <param name="angle">Degrees from the mark at the top; positive is to the right, too much.</param>
        public void Show(Vector3 place, float size, float angle, float pressed = 0f)
        {
            gameObject.SetActive(true);
            transform.localPosition = Film.Place(place);
            transform.localScale = Vector3.one * size;
            needle.localRotation = Quaternion.Euler(0f, 0f, -angle);
            plate.localPosition = new Vector3(0f, PlateHeight - pressed, 0f);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
