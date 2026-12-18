using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>The shelves tell the day: after every order one of the goods is sold and a gift stands in its place.</summary>
    public sealed class Shelves : MonoBehaviour
    {
        [Tooltip("In the order of the orders"), SerializeField] GameObject[] sold;
        [SerializeField] GameObject[] gifts;
        [Tooltip("The garlic, the sausages and the lamp: with six customers they cover the faces"), SerializeField] GameObject[] hanging;

        /// <param name="orders">How many orders are done.</param>
        public void Show(int orders)
        {
            for (int i = 0; i < sold.Length; i++) sold[i].SetActive(i >= orders);
            for (int i = 0; i < gifts.Length; i++) gifts[i].SetActive(i < orders);
        }

        public void Hang(bool visible)
        {
            foreach (GameObject thing in hanging) thing.SetActive(visible);
        }
    }
}
