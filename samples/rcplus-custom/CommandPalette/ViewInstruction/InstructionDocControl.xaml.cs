// -----------------------------------------------------------------------
// <copyright file="InstructionDocControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for InstructionDocControl.xaml
    /// </summary>
    public partial class InstructionDocControl : UserControl
    {
        private List<InstructionLineControl> _lines = new List<InstructionLineControl>();
        private bool _playing;
        private int _idxPlay;

        class InstructionContentsItem
        {
            public string Title { get; }
            public bool Selected { get; set; }
            public int Index { get; }
            public int Level { get; }
            public string DispTxt
            {
                get
                {
                    var prefix = "";

                    for (var i = 1; i < Level; i++)
                    {
                        prefix += "   ";
                    }

                    prefix += Selected ? ">" : " ";

                    return prefix + Title;
                }
            }

            public InstructionContentsItem(string title, int index, int level)
            {
                Title = title;
                Index = index;
                Level = level;
            }
        }

        private List<InstructionContentsItem> _contentsItems = new List<InstructionContentsItem>();

        private int _diffFontSize;

        public InstructionDocControl()
        {
            InitializeComponent();

            _borderContents.Visibility = Visibility.Collapsed;

            _btnContents.Click += (s, e) =>
            {
                if (_contentsItems.Count <= 0)
                {
                    return;
                }

                if (_borderContents.Visibility == Visibility.Visible)
                {
                    _borderContents.Visibility = Visibility.Collapsed;
                }
                else
                {
                    var flgAlready = false;

                    for (var i = 0; i < _listBoxContents.Items.Count; i++)
                    {
                        if (_listBoxContents.Items[i] is InstructionContentsItem item)
                        {
                            if (!flgAlready && item.Index >= _idxPlay)
                            {
                                item.Selected = true;
                                flgAlready = true;
                            }
                            else
                            {
                                item.Selected = false;
                            }
                        }
                    }

                    _listBoxContents.ItemsSource = null;
                    _listBoxContents.ItemsSource = _contentsItems;
                    _borderContents.Visibility = Visibility.Visible;
                }
            };

            _listBoxContents.SelectionChanged += (s, e) =>
            {
                if (_listBoxContents.SelectedItem is InstructionContentsItem item)
                {
                    SelectPlayIdx(item.Index, false, true);
                    _borderContents.Visibility = Visibility.Collapsed;
                }
            };

            _btnContentsClose.Click += (s, e) =>
            {
                _borderContents.Visibility = Visibility.Collapsed;
            };

            _btnPlay.Click += async (s, e) => await ReadAloud();
            _btnPause.Click += (s, e) => _playing = false;
            _btnToHead.Click += (s, e) => SelectPlayIdx(0, false, false);

            Action<int> zoom = diff =>
            {
                _diffFontSize += diff;
                _diffFontSize = Math.Clamp(_diffFontSize, -5, 20);
                UpdateFontSize();
            };

            _stackPanelInstruction.PreviewMouseWheel += (s, e) =>
            {
                if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    zoom(e.Delta > 0 ? 1 : -1);
                    e.Handled = true;
                }
            };

            _btnZoomMinus.Click += (s, e) => zoom(-1);
            _btnZoomPlus.Click += (s, e) => zoom(1);
        }

        private bool _vocalizing;

        private async Task ReadAloud()
        {
            if (_vocalizing)
            {
                return;
            }

            _playing = true;

            _vocalizing = true;
            for (var i = _idxPlay; i < _lines.Count; i++)
            {
                var ln = _lines[i];

                if (ln.RunType != InstructionLineControl.ERunType.None)
                {
                    SelectPlayIdx(i, true, false);

                    if (!_playing)
                    {
                        break;
                    }

                    await ln.Run(_checkBoxExecAction.IsChecked == true);
                }

                if (ln.RunType == InstructionLineControl.ERunType.Pause)
                {
                    _playing = false;
                }
            }
            _vocalizing = false;

            _playing = false;
        }

        private bool _viewOnly;

        public void SetViewOnly()
        {
            _checkBoxExecAction.Visibility = Visibility.Hidden;
            _viewOnly = true;
        }

        public void UpdateFontSize()
        {
            _lines.ForEach(line => line.UpdateFontSize(_diffFontSize));
        }

        public void SelectPlayIdx(int idx, bool showAnimation, bool scrollTop)
        {
            _idxPlay = idx;

            for (var i = 0; i < _lines.Count; i++)
            {
                _lines[i].Select(i == _idxPlay, showAnimation);

                if (i == _idxPlay)
                {
                    if (scrollTop)
                    {
                        var targetControl = _lines[i];
                        var transform = targetControl.TransformToVisual(_stackPanelInstruction);
                        var position = transform.Transform(new Point(0, 0));
                        double currentOffset = _scrollViewer.VerticalOffset;
                        _scrollViewer.ScrollToVerticalOffset(position.Y);
                    }
                    else
                    {
                        _lines[i].BringIntoView();
                    }
                }
            }
        }

        public void Clear()
        {
            _contentsItems.Clear();
            _lines.Clear();
            _stackPanelInstruction.Children.Clear();

            _listBoxContents.ItemsSource = null;
            _listBoxContents.ItemsSource = _contentsItems;
        }

        public void SetInstruction(string txt, CommandPaletteConf.Settings conf)
        {
            if (string.IsNullOrEmpty(txt))
            {
                Clear();
                return;
            }

            _contentsItems.Clear();
            _lines.Clear();
            _stackPanelInstruction.Children.Clear();

            foreach (var line in txt.Split("\r\n"))
            {
                var item = new InstructionLineControl(line, conf, _viewOnly);

                _lines.Add(item);

                var idx = _lines.Count - 1;

                item.MouseLeftButtonDown += (s, e) =>
                {
                    if (item.RunType != InstructionLineControl.ERunType.None)
                    {
                        SelectPlayIdx(idx, false, false);
                    }
                };

                item._gridMark.MouseLeftButtonDown += async (s, e) =>
                {
                    if (item._gridMark.Visibility == Visibility.Visible)
                    {
                        await ReadAloud();
                    }
                };

                if (item.Level > 0)
                {
                    _contentsItems.Add(new InstructionContentsItem(item.Text, idx, item.Level));
                }

                _stackPanelInstruction.Children.Add(item);
            }

            SelectPlayIdx(0, false, false);

            _listBoxContents.ItemsSource = null;
            _listBoxContents.ItemsSource = _contentsItems;
        }

        public bool ExecQuickUpdate(string txt, CommandPaletteConf.Settings conf)
        {
            if (string.IsNullOrEmpty(txt))
            {
                return false;
            }

            var linesNew = txt.Split("\r\n");

            if (_lines.Count != linesNew.Length)
            {
                return false;
            }

            var changedCnt = 0;
            var changedIdx = 0;

            for (var i = 0; i < _lines.Count; i++)
            {
                if (_lines[i].LineTxt != linesNew[i])
                {
                    changedCnt++;
                    changedIdx = i;
                }
            }

            if (changedCnt == 0)
            {
                return true;
            }

            if (changedCnt != 1)
            {
                return false;
            }

            _lines.RemoveAt(changedIdx);
            _stackPanelInstruction.Children.RemoveAt(changedIdx);

            var item = new InstructionLineControl(linesNew[changedIdx], conf, _viewOnly);

            item.MouseLeftButtonDown += (s, e) =>
            {
                if (item.RunType != InstructionLineControl.ERunType.None)
                {
                    SelectPlayIdx(changedIdx, false, false);
                }
            };

            item._gridMark.MouseLeftButtonDown += async (s, e) =>
            {
                if (item._gridMark.Visibility == Visibility.Visible)
                {
                    await ReadAloud();
                }
            };

            _lines.Insert(changedIdx, item);
            _stackPanelInstruction.Children.Insert(changedIdx, item);

            return true;
        }
    }
}
