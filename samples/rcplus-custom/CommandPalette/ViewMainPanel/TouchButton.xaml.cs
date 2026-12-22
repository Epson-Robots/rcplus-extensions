// -----------------------------------------------------------------------
// <copyright file="TouchButton.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for TouchButton.xaml
    /// </summary>
    public partial class TouchButton : UserControl
    {
        public string Txt
        {
            get => (string)GetValue(TxtProperty);
            set => SetValue(TxtProperty, value);
        }

        public static readonly DependencyProperty TxtProperty = DependencyProperty.Register(
            nameof(Txt),
            typeof(string),
            typeof(TouchButton),
            new FrameworkPropertyMetadata(string.Empty, OnTxtChanged));

        private static void OnTxtChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TouchButton control && e.NewValue is string newText)
            {
                control._btn.Content = newText;
            }
        }

        public Func<Task>? ClickedFunc { get; set; }

        public TouchButton()
        {
            InitializeComponent();

            _btn.Click += async (s, e) =>
            {
                var sb = FindResource("RunAnimation") as Storyboard;
                sb?.Begin();

                if (GeneralManager.Instance.Conf.Set.MainPanelBtnClickSound)
                {
                    await SoundManager.Instance.Play(!GeneralManager.Instance.IsRunning);
                }

                if (ClickedFunc != null)
                {
                    await ClickedFunc();
                }

                await Task.Delay(400);

                sb?.Stop();
            };
        }
    }
}
