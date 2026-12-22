// -----------------------------------------------------------------------
// <copyright file="InstructionEditWindow.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using System.Windows;

namespace CommandPalette.ViewWindows
{
    /// <summary>
    /// Interaction logic for InstructionEditWindow.xaml
    /// </summary>
    public partial class InstructionEditWindow : Window
    {
        public InstructionEditWindow()
        {
            InitializeComponent();

            _editPane.Init(this);

            _editPane.SetSet(GeneralManager.Instance.Conf.Set);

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
        }

        private void SaveSettings()
        {
            _editPane.Save();
            MainPanelCradle.Instance?.UpdateForConf();
        }
    }
}
