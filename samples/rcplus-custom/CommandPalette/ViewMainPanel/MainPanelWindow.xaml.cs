// -----------------------------------------------------------------------
// <copyright file="MainPanelWindow.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.DockingWindow;
using CommandPalette.Model;
using CommandPalette.ViewMainPanel;
using System.Windows;

namespace CommandPalette
{
    /// <summary>
    /// Interaction logic for MainPanelWindow.xaml
    /// </summary>
    public partial class MainPanelWindow : Window
    {
        private static MainPanelWindow? _win { get; set; }

        public static void StaticShow(Window? owner)
        {
            _win = new MainPanelWindow();
            _win.UpdateForConf();
            _win.Owner = owner;
            _win.Show();
            _win._contentPresenter.Content = MainPanel.CreateInstance();
        }

        public static void StaticClose()
        {
            _win?.Close();
        }

        public static void UpdateForConfStatic()
        {
            _win?.UpdateForConf();
        }

        private MainPanelWindow()
        {
            InitializeComponent();

            Closing += async(s, e) =>
            {
                _contentPresenter.Content = null;
                _win = null;
                ViewManager.Instance.ToDocking();
                await DockingWindowContentViewModel.Show();
            };
        }

        public void UpdateForConf()
        {
            var st = GeneralManager.Instance.Conf.Set;

            WindowState = st.DialogMaximized ? WindowState.Maximized : WindowState.Normal;

            ResizeMode = st.DialogSizeVariable ? ResizeMode.CanResize : ResizeMode.NoResize;

            Width = st.DialogSizeWidth;
            Height = st.DialogSizeHeight;
        }
    }
}
