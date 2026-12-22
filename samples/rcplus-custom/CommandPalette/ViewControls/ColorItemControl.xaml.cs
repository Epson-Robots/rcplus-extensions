// -----------------------------------------------------------------------
// <copyright file="ColorItemControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Common;
using System.Windows.Controls;

namespace CommandPalette.View
{
    /// <summary>
    /// Interaction logic for ColorItemControl.xaml
    /// </summary>
    public partial class ColorItemControl : UserControl
    {
        public string ColorName
        {
            get => _colorName;
            set
            {
                _colorName = value;
                _gridColor.Background = ColorFunctions.CreateColorBrush(_colorName);
                _txtColor.Text = _colorName;
            }
        }

        private string _colorName = "White";

        public ColorItemControl()
        {
            InitializeComponent();
        }
    }
}
