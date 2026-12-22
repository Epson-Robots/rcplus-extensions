// -----------------------------------------------------------------------
// <copyright file="PalItem.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Common;
using System.Text.Json.Serialization;

namespace CommandPalette.Model
{
    /// <summary>
    /// Palette Item.
    /// </summary>
    public class PalItem
    {
        /// <summary>
        /// Location row.
        /// </summary>
        public int LocateRow { get; set; }

        /// <summary>
        /// Location column.
        /// </summary>
        public int LocateCol { get; set; }

        /// <summary>
        /// Color name.
        /// </summary>
        public string ColorName { get; set; } = "White";

        /// <summary>
        /// Description.
        /// </summary>
        public string Description { get; set; } = "";
        
        /// <summary>
        /// Command text.
        /// </summary>
        public string Command { get; set; } = "";

        [JsonIgnore]
        public bool IsEnable => !string.IsNullOrEmpty(Command);

        [JsonIgnore]
        public string DispStr => string.IsNullOrEmpty(Description) ? Command : Description;

        /// <summary>
        /// Constructor.
        /// </summary>
        public PalItem() { }

        /// <summary>
        /// Copy constructor.
        /// </summary>
        /// <param name="src">Source instance.</param>
        public PalItem(PalItem src)
        {
            CopyToMe(src);
        }

        /// <summary>
        /// Copy to me.
        /// </summary>
        /// <param name="src">Source instance.</param>
        public void CopyToMe(PalItem src)
        {
            LocateRow = src.LocateRow;
            LocateCol = src.LocateCol;
            CopyToMeDat(src);
        }

        /// <summary>
        /// Copy to me. Data only.
        /// </summary>
        /// <param name="src">Source instance.</param>
        public void CopyToMeDat(PalItem src)
        {
            ColorName = src.ColorName;
            Description = src.Description;
            Command = src.Command;
        }

        /// <summary>
        /// Clear.
        /// </summary>
        public void Clear()
        {
            ColorName = "White";
            Description = "";
            Command = "";
        }

        /// <summary>
        /// Get index.
        /// </summary>
        /// <returns>Index.</returns>
        public int GetIdx()
        {
            return LocateRow * CommonDef.NumCol + LocateCol;
        }
    }
}
