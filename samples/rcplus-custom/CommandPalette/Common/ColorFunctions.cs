// -----------------------------------------------------------------------
// <copyright file="ColorFunctions.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using System.Reflection;
using System.Windows.Media;

namespace CommandPalette.Common
{
    /// <summary>
    /// Color functions.
    /// </summary>
    internal static class ColorFunctions
    {
        /// <summary>
        /// Get known color names.
        /// </summary>
        /// <returns>Color names.</returns>
        public static IReadOnlyList<string> GetKnownColorNames()
        {
            return typeof(Colors)
                .GetProperties(BindingFlags.Public | BindingFlags.Static)
                .Select(info => (info.Name))
                .ToArray();
        }

        /// <summary>
        /// To color or null.
        /// </summary>
        /// <param name="colorName">Color name.</param>
        /// <returns></returns>
        public static Color? ToColorOrNull(string colorName)
        {
            try
            {
                return (Color)ColorConverter.ConvertFromString(colorName);
            }
            catch (FormatException)
            {
                return null;
            }
        }

        /// <summary>
        /// Create color brush.
        /// </summary>
        /// <param name="colorName">Color name.</param>
        /// <returns>Color brush.</returns>
        public static SolidColorBrush CreateColorBrush(string colorName)
        {
            if (ToColorOrNull(colorName) is not Color color)
            {
                return Brushes.White;
            }

            return new SolidColorBrush(color);
        }
    }
}
