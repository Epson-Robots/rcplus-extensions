// -----------------------------------------------------------------------
// <copyright file="SelectColorWindow.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Common;
using CommandPalette.View;
using System.Windows;

namespace CommandPalette
{
    /// <summary>
    /// Interaction logic for SelectColorWindow.xaml
    /// </summary>
    public partial class SelectColorWindow : Window
    {
        public string SelectedColorName { get; private set; }

        public SelectColorWindow(string selectedColorName)
        {
            SelectedColorName = selectedColorName;

            InitializeComponent();

            var selectedIdx = 0;

            foreach (var colorName in ColorFunctions.GetKnownColorNames())
            {
                if (colorName == SelectedColorName)
                {
                    selectedIdx = _listBox.Items.Count;
                }

                _listBox.Items.Add(new ColorItemControl() { ColorName = colorName, });
            }

            _listBox.SelectedIndex = (SelectedColorName == "White") ? 0 : selectedIdx;
            _listBox.ScrollIntoView(_listBox.SelectedItem);

            _btnClear.Click += (s, e) =>
            {
                SelectedColorName = "White";
                Close();
            };

            Action okClose = () =>
            {
                if (_listBox.SelectedItem is ColorItemControl ctl)
                {
                    SelectedColorName = ctl.ColorName;
                }

                Close();
            };

            _listBox.MouseDoubleClick += (s, e) => okClose();

            _btnCancel.Click += (s, e) => Close();
            _btnOK.Click += (s, e) => okClose();
        }
    }
}
