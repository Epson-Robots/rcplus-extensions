// -----------------------------------------------------------------------
// <copyright file="PalEditWindow.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using System.Windows;

namespace CommandPalette.ViewWindows
{
    /// <summary>
    /// Interaction logic for PalEditWindow.xaml
    /// </summary>
    public partial class PalEditWindow : Window
    {
        public PalEditWindow() : base()
        {
            InitializeComponent();

            _btnSave.Click += (s, e) =>
            {
                SaveSettings();
            };

            _btnOK.Click += (s, e) =>
            {
                SaveSettings();
                Close();
            };

            _btnCancel.Click += (s, e) =>
            {
                Close();
            };

            _editPane.SetEditDat(GeneralManager.Instance.Conf.Set);
            _editPane.Init();
        }

        private void SaveSettings()
        {
            _editPane.Save();
            GeneralManager.Instance.Conf.SetPalSetsFromSettingData();
            MainPanel.Instance?.PSetChanged();
        }
    }
}
