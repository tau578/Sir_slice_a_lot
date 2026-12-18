using System;
using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// One item and everything it has been cut into. The pieces keep the item's coordinates, so one line
    /// cuts all of them in the same place.
    /// </summary>
    public sealed class Carving
    {
        // A thinner sliver cannot be seen: the piece stays whole instead of giving an invisible crumb.
        const double SliverShare = 0.002;
        // Where cuts meet on one axis, specks are left along it. They would show as "0.0%", so they are thrown away.
        const double SpeckShare = 0.0005;

        readonly List<Solid> _pieces = new();
        readonly HashSet<Solid> _left = new();
        readonly double _volume;

        public Carving(Solid whole)
        {
            Whole = whole;
            _volume = whole.Volume();
            _pieces.Add(whole);
        }

        public Solid Whole { get; }

        /// <summary>A piece the line did not touch stays the same object.</summary>
        public IReadOnlyList<Solid> Pieces => _pieces;

        /// <summary>
        /// Cuts every piece the line passes over; the ends of the line must be outside the whole item.
        /// Returns false and changes nothing if less than minimumShare of the item would be cut off:
        /// the knife only grazed the edge or went along an earlier cut.
        /// </summary>
        public bool Cut(Viewpoint viewpoint, IReadOnlyList<Vector2> line, double minimumShare)
        {
            var after = new List<Solid>();
            var onLeft = new HashSet<Solid>();
            List<Solid> left = new(), right = new();
            double cutOff = 0;
            foreach (Solid piece in _pieces)
            {
                SolidSlicer.Cut(piece, viewpoint, line, left, right);
                double smaller = Math.Min(Volume(left), Volume(right));
                cutOff += smaller;
                if (smaller < SliverShare * _volume)
                {
                    after.Add(piece);
                    continue;
                }
                foreach (Solid part in left)
                    if (part.Volume() >= SpeckShare * _volume)
                    {
                        after.Add(part);
                        onLeft.Add(part);
                    }
                foreach (Solid part in right) if (part.Volume() >= SpeckShare * _volume) after.Add(part);
            }
            if (cutOff < minimumShare * _volume) return false;
            _pieces.Clear();
            _pieces.AddRange(after);
            _left.Clear();
            _left.UnionWith(onLeft);
            return true;
        }

        /// <summary>Whether the last cut left this piece to the left of its line.</summary>
        public bool IsLeft(Solid piece) => _left.Contains(piece);

        /// <summary>How many pieces are at least this share of the item. Smaller ones are crumbs: nobody can be served with them.</summary>
        public int CountPieces(double smallestShare)
        {
            int count = 0;
            foreach (Solid piece in _pieces)
                if (piece.Volume() >= smallestShare * _volume) count++;
            return count;
        }

        static double Volume(List<Solid> solids)
        {
            double sum = 0;
            foreach (Solid solid in solids) sum += solid.Volume();
            return sum;
        }
    }
}
