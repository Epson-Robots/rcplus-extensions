// -----------------------------------------------------------------------
// <copyright file="ControllerStatusLabelControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for ControllerStatusLabelControl.xaml
    /// </summary>
    public partial class ControllerStatusLabelControl : UserControl
    {
        public string StatusName
        {
            get => (string)GetValue(StatusNameProperty);
            set => SetValue(StatusNameProperty, value);
        }
        public static readonly DependencyProperty StatusNameProperty = DependencyProperty.Register(
            nameof(StatusName),
            typeof(string),
            typeof(ControllerStatusLabelControl),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnStatusNameChanged));

        private static void OnStatusNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (ControllerStatusLabelControl)d;
            control.UpdateDisplay();
        }

        public ControllerStatusLabelControl()
        {
            InitializeComponent();
        }

        public void UpdateDisplay()
        {
            _txtBlock.Text = StatusName;
        }

        public void SetBgBrush(Brush brush)
        {
            _border.Background = brush;
        }
    }
}
