using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>What knows how deep a point lies under the rind: the cheese shader draws the rind on every cut with it.</summary>
    public interface IRind
    {
        /// <summary>Above zero inside.</summary>
        float Depth(Vector3 p);
    }
}
