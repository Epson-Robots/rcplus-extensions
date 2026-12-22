// -----------------------------------------------------------------------
// <copyright file="StatusFilterItemControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using System.Windows.Controls;
using System.Windows.Media;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for StatusFilterItemControl.xaml
    /// </summary>
    public partial class StatusFilterItemControl : UserControl
    {
        public Action? CheckChangedAction;

        public string StatusLabel => _txtBlockStatusLabel.Text;

        public bool IsChecked => _chkBox.IsChecked == true;

        public StatusFilterItemControl()
        {
            InitializeComponent();
        }

        public void SetData(string label, int num)
        {
            var brush = Brushes.Orange;

            if (label == "Success")
            {
                brush = Brushes.Green;
            }
            else if (label == "Failure")
            {
                brush = Brushes.Red;
            }

            _border.Background = brush;

            _txtBlockStatusLabel.Text = label;
            _txtBlockNum.Text = $"{num}";

            _chkBox.Checked += (s, e) => CheckChangedAction?.Invoke();
            _chkBox.Unchecked += (s, e) => CheckChangedAction?.Invoke();
        }
    }
}
