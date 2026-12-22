// -----------------------------------------------------------------------
// <copyright file="InstructionWindow.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using System.Windows;

namespace CommandPalette.ViewWindows
{
    /// <summary>
    /// Interaction logic for InstructionWindow.xaml
    /// </summary>
    public partial class InstructionWindow : Window
    {
        public InstructionWindow()
        {
            InitializeComponent();

            var st = GeneralManager.Instance.Conf.Set;

            _instructionPane.SetInstruction(st);

            _btnClose.Click += (s, e) => Close();
        }
    }
}
