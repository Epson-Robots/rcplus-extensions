// -----------------------------------------------------------------------
// <copyright file="StatusLabelControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for StatusLabelControl.xaml
    /// </summary>
    public partial class StatusLabelControl : UserControl
    {
        public string StatusName
        {
            get => (string)GetValue(StatusNameProperty);
            set => SetValue(StatusNameProperty, value);
        }
        public static readonly DependencyProperty StatusNameProperty = DependencyProperty.Register(
            nameof(StatusName),
            typeof(string),
            typeof(StatusLabelControl),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnStatusNameChanged));

        private static void OnStatusNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (StatusLabelControl)d;
            control.UpdateDisplay();
        }

        public StatusLabelControl()
        {
            InitializeComponent();
        }

        public void UpdateDisplay()
        {
            var brush = Brushes.Orange;

            if (StatusName == "Success")
            {
                brush = Brushes.Green;
            }
            else if (StatusName == "Failure")
            {
                brush = Brushes.Red;
            }

            SetBgBrush(brush);
            _txtBlock.Text = StatusName;
        }

        public void SetBgBrush(Brush brush)
        {
            _border.Background = brush;
        }
    }
}
