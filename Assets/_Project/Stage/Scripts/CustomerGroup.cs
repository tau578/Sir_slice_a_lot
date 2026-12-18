using System;
using System.Collections.Generic;
using SliceALot.TwinsMotion;
using UnityEngine;

namespace SliceALot.Stage
{
    /// <summary>Everybody who comes with one order, in the order of Order.People: from left to right at the scales.</summary>
    public sealed class CustomerGroup : MonoBehaviour
    {
        [Tooltip("Order.Id"), SerializeField] string order;
        [SerializeField] Customer[] customers = Array.Empty<Customer>();
        [Tooltip("What they share: the dragon's body"), SerializeField] Transform body;
        [SerializeField] Vector3 bodyPlace;

        public string Order => order;
        public IReadOnlyList<Customer> Customers => customers;

        /// <param name="sunk">1 is out of sight behind the counter.</param>
        public void ShowBody(float sunk)
        {
            if (body != null) body.localPosition = Film.Place(bodyPlace + Vector3.down * (4f * sunk));
        }
    }
}
