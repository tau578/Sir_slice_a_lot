using UnityEngine;

namespace SliceALot.Game
{
    /// <summary>A label under a piece: whose it is, its share and the fair share.</summary>
    public readonly struct ShareTag
    {
        /// <summary>Text key.</summary>
        public readonly string Person;
        public readonly double Share;
        /// <summary>0 for crumbs: they are owed to nobody.</summary>
        public readonly double Fair;
        public readonly Vector3 Position;

        public ShareTag(string person, double share, double fair, Vector3 position)
        {
            Person = person;
            Share = share;
            Fair = fair;
            Position = position;
        }
    }
}
