// -----------------------------------------------------------------------
// <copyright file="DockiingWindowContent.xaml.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.ViewMainPanel;
using System.Windows.Controls;

namespace CommandPalette.DockingWindow
{
    /// <summary>
    /// Code Behind of DockingWindowContent Control
    /// </summary>
    public partial class DockingWindowContent : UserControl
    {
        public DockingWindowContent()
        {
            InitializeComponent();

            _contentPresenter.Content = MainPanelCradle.Instance;
            ViewManager.Instance.ToDocking();
        }
    }
}
