// -----------------------------------------------------------------------
// <copyright file="InstructionPaneControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using System.Windows.Controls;
using System.Windows.Media;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for InstructionPaneControl.xaml
    /// </summary>
    public partial class InstructionPaneControl : UserControl
    {
        private CommandPaletteConf.Settings? _st;
        private int _currentIdx;

        public InstructionPaneControl()
        {
            InitializeComponent();

            _btnPrevious.Click += (s, e) => ShowPage(_currentIdx - 1);
            _btnNext.Click += (s, e) => ShowPage(_currentIdx + 1);

            UpdateBtns();
        }

        private void UpdateBtns()
        {
            var valid = false;

            if (_st != null)
            {
                valid = _st.Instructions.Count > 0;
            }

            _btnPrevious.IsEnabled = valid;
            _btnNext.IsEnabled = valid;
        }

        public void SetInstruction(CommandPaletteConf.Settings st)
        {
            _st = st;

            UpdateBtns();
            ShowPage(0);
        }

        public void ShowPage(int idx)
        {
            if (_st == null) return;

            if (_st.Instructions.Count <= 0)
            {
                _txtBlockTitle.Text = "None";
                _txtBlockPage.Text = $"- / -";
                _instructionDoc.SetInstruction("", _st);
                return;
            }

            if (idx < 0) return;
            if (idx >= _st.Instructions.Count) return;

            _currentIdx = idx;
            var i = _st.Instructions[_currentIdx];

            _txtBlockTitle.Text = i.Name;
            _txtBlockPage.Text = $"{_currentIdx + 1} / {_st.Instructions.Count}";
            _instructionDoc.SetInstruction(i.InstructionText, _st);
        }
    }
}
