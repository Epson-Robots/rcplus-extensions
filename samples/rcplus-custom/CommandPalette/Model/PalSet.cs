// -----------------------------------------------------------------------
// <copyright file="PalSet.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace CommandPalette.Model
{
    /// <summary>
    /// Palette Set.
    /// </summary>
    public class PalSet
    {
        /// <summary>
        /// Number.
        /// </summary>
        public int No { get; set; }

        /// <summary>
        /// Description.
        /// </summary>
        public string Description { get; set; } = "";

        /// <summary>
        /// Palette items.
        /// </summary>
        public List<PalItem> PalItems { get; set; } = new List<PalItem>();

        /// <summary>
        /// Constructor.
        /// </summary>
        public PalSet() { }

        /// <summary>
        /// Copy constructor.
        /// </summary>
        /// <param name="src">Source instance.</param>
        public PalSet(PalSet src)
        {
            No = src.No;
            Description = src.Description;

            src.PalItems.ForEach(item =>
            {
                if (item.IsEnable)
                {
                    PalItems.Add(new PalItem(item));
                }
            });
        }

        /// <summary>
        /// Clear.
        /// </summary>
        public void Clear()
        {
            Description = "";
            PalItems.ForEach(item => item.Clear());
        }

        /// <summary>
        /// Get Palette item for the specified location.
        /// </summary>
        /// <param name="row">Row.</param>
        /// <param name="col">Column.</param>
        /// <returns>Palette item.</returns>
        public PalItem? GetPalItem(int row, int col)
        {
            return PalItems.FirstOrDefault(item => item.LocateRow == row && item.LocateCol == col);
        }
    }
}
