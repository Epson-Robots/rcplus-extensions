// -----------------------------------------------------------------------
// <copyright file="CommandHistoryItemControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for CommandHistoryItemControl.xaml
    /// </summary>
    public partial class CommandHistoryItemControl : UserControl
    {
        public CommandHistoryItemControl()
        {
            InitializeComponent();
        }

        public void RunAnimation()
        {
            var sb = FindResource("RunAnimation") as Storyboard;
            sb?.Begin();
        }
    }
}
