// -----------------------------------------------------------------------
// <copyright file="ColorSelectControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Common;
using System.Windows;
using System.Windows.Controls;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for ColorSelectControl.xaml
    /// </summary>
    public partial class ColorSelectControl : UserControl
    {
        public string ColorName
        {
            get => (string)GetValue(ColorNameProperty);
            set => SetValue(ColorNameProperty, value);
        }

        public static readonly DependencyProperty ColorNameProperty = DependencyProperty.Register(
            nameof(ColorName),
            typeof(string),
            typeof(ColorSelectControl),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnColorNameChanged));

        private static void OnColorNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (ColorSelectControl)d;
            control.UpdateDisplay();
        }

        public Action? ColorChangedAction { get; set; }

        public ColorSelectControl()
        {
            InitializeComponent();

            _gridColor.MouseLeftButtonDown += (s, e) =>
            {
                var win = new SelectColorWindow(ColorName) { Owner = Window.GetWindow(this) };
                win.ShowDialog();
                ColorName = win.SelectedColorName;
                ColorChangedAction?.Invoke();
            };
        }

        public void UpdateDisplay()
        {
            _gridColor.Background = ColorFunctions.CreateColorBrush(ColorName);
            _txtColor.Text = ColorName;
        }
    }
}
