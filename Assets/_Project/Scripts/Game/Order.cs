using SliceALot.Core;
using UnityEngine;

namespace SliceALot.Game
{
    /// <summary>One order: who came, what is cut, who is owed how much. The table and the reasons are in docs/story.md.</summary>
    public sealed class Order
    {
        public static readonly Order[] All =
        {
            new("twins", ItemKind.EvenCheese, 1, Cheese, ("twin", 1), ("twin", 1)),
            new("dragon2", ItemKind.CrookedCheese, 1, Cheese, ("head", 1), ("head", 1)),
            new("musketeers", ItemKind.CrookedCheese, 2, Cheese,
                ("musketeer", 1), ("musketeer", 1), ("musketeer", 1), ("musketeer", 1)),
            new("lion", ItemKind.CrookedCheese, 1, Cheese, ("lion", 2), ("mouse", 1)),
            new("couple", ItemKind.Blanket, 1, Tilted(-50f, 0f), ("husband", 1), ("wife", 1)),
            new("dragon3", ItemKind.CrookedCheese, 2, Cheese, ("head", 1), ("head", 1), ("head", 1)),
            // The cuts must not cross: three of them give exactly four pieces.
            new("round", ItemKind.RoundOne, 3, Tilted(0f, 0f), ("round", 1), ("round", 1), ("round", 1), ("round", 1)),
            new("robbers", ItemKind.Nugget, 2, Tilted(-15f, 20f), ("boss", 3), ("safecracker", 2), ("lookout", 1)),
            new("kings", ItemKind.Island, 3, Tilted(-40f, 0f),
                ("king", 1), ("king", 1), ("king", 1), ("king", 1), ("king", 1), ("king", 1)),
            new("aliens", ItemKind.Galaxy, 1, Tilted(-50f, 0f), ("alien", 1), ("alien", 1)),
            // The epilogue: nobody is owed anything, so nothing is weighed.
            new("moon", ItemKind.Moon, 1, Tilted(0f, 0f))
        };

        /// <summary>Texts holds "id.who" and "id.ask" for every order.</summary>
        public readonly string Id;
        public readonly ItemKind Item;
        public readonly int Cuts;
        /// <summary>How the item is turned when it appears.</summary>
        public readonly Quaternion View;
        /// <summary>Text keys of the people, from left to right.</summary>
        public readonly string[] People;
        public readonly double[] Shares;

        Order(string id, ItemKind item, int cuts, Quaternion view, params (string person, double share)[] owed)
        {
            Id = id;
            Item = item;
            Cuts = cuts;
            View = view;
            People = new string[owed.Length];
            Shares = new double[owed.Length];
            for (int i = 0; i < owed.Length; i++) (People[i], Shares[i]) = owed[i];
        }

        public bool IsWeighed => Shares.Length > 0;

        /// <summary>Two equal shares: the scale with two pans can show them.</summary>
        public bool IsHalves => Shares.Length == 2 && Shares[0] == Shares[1];

        /// <summary>A lump is laid on its cut; an island or a blanket must stay the right way up.</summary>
        public bool LiesOnCut => Item is ItemKind.EvenCheese or ItemKind.CrookedCheese or ItemKind.Nugget;

        /// <summary>From a little above: both the rind and the cut side are seen.</summary>
        public static Quaternion Cheese => Tilted(-35f, 0f);

        static Quaternion Tilted(float pitch, float yaw) => Quaternion.Euler(pitch, 0f, 0f) * Quaternion.Euler(0f, yaw, 0f);
    }
}
