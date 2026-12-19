using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>What a piece of the round customer grows into on the scale: a body in one of the poses and a head with one of the faces.</summary>
    public sealed class RoundFigure : MonoBehaviour
    {
        public enum Pose { Hang, Hips, Protest, Think, Wave }

        public enum Face { Bored, Smug, Angry, Pout, Envy, Talk }

        [Tooltip("By Pose"), SerializeField] Mesh[] bodies;
        [Tooltip("By Face"), SerializeField] Mesh[] faces;
        [Tooltip("What is seen and its shadow"), SerializeField] MeshFilter[] body;
        [Tooltip("What is seen and its shadow"), SerializeField] MeshFilter[] face;
        [SerializeField] Transform head;

        /// <param name="nod">Degrees to the side.</param>
        public void Show(Pose pose, Face look, float nod)
        {
            foreach (MeshFilter each in body) each.sharedMesh = bodies[(int)pose];
            foreach (MeshFilter each in face) each.sharedMesh = faces[(int)look];
            head.localRotation = Quaternion.Euler(0f, 0f, nod);
        }
    }
}
