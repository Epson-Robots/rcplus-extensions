// -----------------------------------------------------------------------
// <copyright file="SettingsWindow.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using CommandPalette.ViewMainPanel;
using System.Windows;

namespace CommandPalette.ViewWindows
{
    /// <summary>
    /// Interaction logic for SettingsWindow.xaml
    /// </summary>
    public partial class SettingsWindow : Window
    {
        private CommandPaletteConf.Settings _set { get; } = new CommandPaletteConf.Settings();

        public SettingsWindow()
        {
            InitializeComponent();

            _settingsPane.Init(this);
            _set.CopyToMe(GeneralManager.Instance.Conf.Set);
            _settingsPane.SetSet(_set);

            Action apply = () =>
            {
                GeneralManager.Instance.Conf.Set.CopyToMe(_set);
                ViewManager.Instance.UpdateForConf();
            };

            _btnApply.Click += (s, e) =>
            {
                apply();
            };

            _btnOK.Click += (s, e) =>
            {
                apply();
                Close();
            };

            _btnCancel.Click += (s, e) =>
            {
                Close();
            };
        }
    }
}
