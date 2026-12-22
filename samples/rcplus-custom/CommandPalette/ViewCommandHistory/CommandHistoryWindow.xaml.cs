// -----------------------------------------------------------------------
// <copyright file="CommandHistoryWindow.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using System.Windows;

namespace CommandPalette.ViewWindows
{
    /// <summary>
    /// Interaction logic for CommandHistoryWindow.xaml
    /// </summary>
    public partial class CommandHistoryWindow : Window
    {
        public CommandHistoryWindow(string filepath = "")
        {
            InitializeComponent();

            if (!string.IsNullOrEmpty(filepath))
            {
                _txtBlockHeader.Text = filepath;
                _txtBlockHeader.Visibility = Visibility.Visible;
                _commandHistory.SetItemsSource(CommandHistory.Instance.LoadHistoryTxt(filepath));
            }
            else
            {
                _txtBlockHeader.Visibility = Visibility.Collapsed;
                _commandHistory.SetItemsSource(CommandHistory.Instance.Items);
            }

            _commandHistory.UpdateFilter();

            _btnClose.Click += (s, e) => Close();
        }
    }
}
