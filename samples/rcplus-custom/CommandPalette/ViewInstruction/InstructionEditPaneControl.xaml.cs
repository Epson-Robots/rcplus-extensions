// -----------------------------------------------------------------------
// <copyright file="InstructionEditPaneControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Common;
using CommandPalette.Model;
using CommandPalette.ViewWindows;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for InstructionEditPaneControl.xaml
    /// </summary>
    public partial class InstructionEditPaneControl : UserControl
    {
        private CommandPaletteConf.Settings? _st;
        private ObservableCollection<Instruction> _instructions = new ObservableCollection<Instruction>();
        private Instruction? _currentInstruction;
        private bool _setting;
        private bool _selecting;

        public InstructionEditPaneControl()
        {
            InitializeComponent();

            _instructionDoc.SetViewOnly();

            _btnAdd.Click += (s, e) =>
            {
                if (_instructions.Count >= CommonDef.MaxInstruction)
                {
                    return;
                }

                var i = new Instruction();
                var txt = $"Instruction{_instructions.Count + 1}";
                i.Name = txt;
                i.InstructionText = $"# {txt}\n";
                _instructions.Add(i);

                _listBox.SelectedItem = i;
                
                UpdateBtns();
            };

            _btnRemove.Click += (s, e) =>
            {
                if (_listBox.SelectedItem is not Instruction i)
                {
                    return;
                }

                var idx = _listBox.SelectedIndex;
                _instructions.Remove(i);

                UpdateBtns();

                if (_instructions.Count <= 0)
                {
                    return;
                }

                if (idx < _instructions.Count)
                {
                    _listBox.SelectedIndex = idx;
                }
                else
                {
                    _listBox.SelectedIndex = _instructions.Count - 1;
                }
            };

            _btnUp.Click += (s, e) =>
            {
                var idx = _listBox.SelectedIndex;
                var idxMove = idx - 1;

                if (idxMove < 0)
                {
                    return;
                }

                var i = _instructions[idxMove];
                _instructions.Remove(i);
                _instructions.Insert(idx, i);

                UpdateBtns();
            };

            _btnDown.Click += (s, e) =>
            {
                var idx = _listBox.SelectedIndex;
                var idxMove = idx + 1;

                if (idxMove >= _instructions.Count)
                {
                    return;
                }

                var i = _instructions[idxMove];
                _instructions.Remove(i);
                _instructions.Insert(idx, i);

                UpdateBtns();
            };

            UpdateEditCtlsValid(false);

            _listBox.ItemsSource = _instructions;

            _listBox.SelectionChanged += (s, e) =>
            {
                if (_listBox.SelectedItem is not Instruction i)
                {
                    UpdateEditCtlsValid(false);
                    return;
                }

                UpdateBtns();
                UpdateEditCtlsValid(true);

                _selecting = true;

                if (_currentInstruction != i)
                {
                    ApplyInstructionText();
                }

                _txtBoxName.Text = i.Name;
                _txtBoxContentTxt.Text = i.InstructionText;
                _currentInstruction = i;
                ApplyInstructionText();

                _selecting = false;
            };

            _txtBoxName.TextChanged += (s, e) =>
            {
                if (_listBox.SelectedItem is not Instruction i)
                {
                    return;
                }

                i.Name = _txtBoxName.Text;
                CollectionViewSource.GetDefaultView(_listBox.ItemsSource).Refresh();
            };

            _btnPreview.Click += (s, e) => ApplyInstructionText();

            _txtBoxContentTxt.TextChanged += (s, e) =>
            {
                if (_chkBoxPreview.IsChecked != true) return;
                if (_setting) return;
                if (_selecting) return;

                if (!ExecQuickUpdate())
                {
                    ApplyInstructionText();
                }
            };

            Action<int> zoom = diff =>
            {
                _txtBoxContentTxt.FontSize = Math.Clamp(_txtBoxContentTxt.FontSize + diff, 9, 20);
            };

            _txtBoxContentTxt.PreviewMouseWheel += (s, e) =>
            {
                if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    zoom(e.Delta > 0 ? 1 : -1);
                    e.Handled = true;
                }
            };

            UpdateBtns();

            _borderEditReplacePanel.Visibility = Visibility.Collapsed;

            _txtBoxContentTxt.PreviewKeyDown += (s, e) =>
            {
                if (e.Key == Key.F && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    _borderEditReplacePanel.Visibility = Visibility.Visible;
                    _txtBoxEditReplaceSrc.Focus();
                }
            };

            _btnEditReplacePanelClose.Click += (s, e) =>
            {
                _borderEditReplacePanel.Visibility= Visibility.Collapsed;
            };

            _btnEditReplace.Click += (s, e) =>
            {
                var src = _txtBoxEditReplaceSrc.Text;
                var dst = _txtBoxEditReplaceDst.Text;

                if (string.IsNullOrEmpty(src))
                {
                    return;
                }

                _txtBoxContentTxt.Text = _txtBoxContentTxt.Text.Replace(src, dst);
            };
        }

        private void UpdateEditCtlsValid(bool valid)
        {
            _txtBoxName.IsEnabled = valid;
            _txtBoxContentTxt.IsEnabled = valid;
            _btnPreview.IsEnabled = valid;

            if (!valid)
            {
                _txtBoxName.Text = "";
                _txtBoxContentTxt.Text = "";
                _instructionDoc.Clear();
            }
        }

        private void UpdateBtns()
        {
            var cnt = _instructions.Count;
            var idx = _listBox.SelectedIndex;

            _btnAdd.IsEnabled = cnt < CommonDef.MaxInstruction;
            _btnRemove.IsEnabled = cnt > 0;

            if (idx < 0)
            {
                _btnUp.IsEnabled = false;
                _btnDown.IsEnabled = false;
            }
            else
            {
                _btnUp.IsEnabled = idx > 0;
                _btnDown.IsEnabled = idx < cnt - 1;
            }
        }

        public void Init(Window? owner)
        {
            SelectFontWindow.SelectFont(owner, _btnInstructionFont, _txtBoxInstructionFont, word =>
            {
                if (_st != null)
                {
                    _st.InstructionFont = word;
                }

                ApplyInstructionText();
            });
        }

        public void SetSet(CommandPaletteConf.Settings st)
        {
            _setting = true;
            
            _st = st;
            DataContext = null;
            DataContext = _st;

            _instructions.Clear();
            _st.Instructions.ForEach(i => _instructions.Add(new Instruction(i)));

            if (_listBox.Items.Count > 0)
            {
                _listBox.SelectedIndex = 0;
            }

            _setting = false;

            UpdateBtns();
        }

        public void Save()
        {
            if (_st == null)
            {
                return;
            }

            ApplyInstructionText();
            _st.Instructions.Clear();

            foreach (var i in _instructions)
            {
                _st.Instructions.Add(new Instruction(i));
            }
        }

        private bool ExecQuickUpdate()
        {
            if (_st == null) return false;
            if (_currentInstruction == null) return false;

            _currentInstruction.InstructionText = _txtBoxContentTxt.Text;
            return _instructionDoc.ExecQuickUpdate(_currentInstruction.InstructionText, _st);
        }

        public void ApplyInstructionText()
        {
            if (_st == null) return;

            if (_currentInstruction == null)
            {
                _instructionDoc.Clear();
                return;
            }

            _currentInstruction.InstructionText = _txtBoxContentTxt.Text;
            _instructionDoc.SetInstruction(_currentInstruction.InstructionText, _st);
        }
    }
}
