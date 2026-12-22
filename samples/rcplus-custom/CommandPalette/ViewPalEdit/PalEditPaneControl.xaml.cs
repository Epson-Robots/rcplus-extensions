// -----------------------------------------------------------------------
// <copyright file="PalEditPaneControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Common;
using CommandPalette.Model;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for PalEditPaneControl.xaml
    /// </summary>
    public partial class PalEditPaneControl : UserControl
    {
        private CommandPaletteConf.Settings? _st;

        class PalItemBtn : Button
        {
            public int Idx { get; set; }

            public int LocateRow => Idx / 8;
            public int LocateCol => Idx % 8;

            public bool IsSelected
            {
                get => _isSelected;
                set
                {
                    _isSelected = value;
                    UpdateDisplay();
                }
            }

            public Brush BgBrush
            {
                get => _bgBrush;
                set
                {
                    _bgBrush = value;
                    UpdateDisplay();
                }
            }

            private bool _isSelected;

            private Brush _bgBrush = Brushes.LightGray;

            public PalItemBtn()
            {
            }

            public void UpdateDisplay()
            {
                Background = _bgBrush;
                BorderBrush = _isSelected ? Brushes.DodgerBlue : Brushes.Gray;
                BorderThickness = _isSelected ? new Thickness(3) : new Thickness(1);
            }
        }

        private List<PalItemBtn> _buttons = new List<PalItemBtn>();

        public class LocalPalSet
        {
            public int No { get; set; }
            public string Description { get; set; } = "";
            public string DisplayText => $"{No} {Description}";
            public List<PalItem> PalItems { get; set; } = new List<PalItem>();
        }

        public ObservableCollection<LocalPalSet> _listPalSet = new ObservableCollection<LocalPalSet>();

        private ContextMenu _contextMenu = new ContextMenu();
        private List<PalItem> _copiedPalItems = new List<PalItem>();

        public PalEditPaneControl()
        {
            InitializeComponent();

            Action<string, Action> addContextMenu = (name, action) =>
            {
                var menu = new MenuItem() { Header = name, };
                menu.Click += (s, e) => action();
                _contextMenu.Items.Add(menu);
            };

            addContextMenu("Cut", () =>
            {
                _copiedPalItems.Clear();

                foreach (var item in _listBoxPalItem.SelectedItems)
                {
                    if (item is PalItemEditControl ctl && ctl.DataContext is PalItem pi)
                    {
                        _copiedPalItems.Add(new PalItem(pi));
                        pi.Clear();
                        ctl.DataContext = null;
                        ctl.DataContext = pi; // Refresh
                    }
                }

                UpdatePalItemBtns();
            });

            addContextMenu("Copy", () =>
            {
                _copiedPalItems.Clear();

                foreach (var item in _listBoxPalItem.SelectedItems)
                {
                    if (item is PalItemEditControl ctl && ctl.DataContext is PalItem pi)
                    {
                        _copiedPalItems.Add(new PalItem(pi));
                    }
                }
            });

            addContextMenu("Paste", () =>
            {
                if (_listBoxPalItem.SelectedIndex < 0)
                {
                    return;
                }

                for (var idxSrc = 0; idxSrc < _copiedPalItems.Count; idxSrc++)
                {
                    var idxDst = _listBoxPalItem.SelectedIndex + idxSrc;

                    if (idxDst >= _listBoxPalItem.Items.Count)
                    {
                        break;
                    }

                    if (_listBoxPalItem.Items[idxDst] is  PalItemEditControl ctl && ctl.DataContext is PalItem pi)
                    {
                        pi.CopyToMeDat(_copiedPalItems[idxSrc]);
                        ctl.DataContext = null;
                        ctl.DataContext = pi; // Refresh
                    }
                }

                UpdatePalItemBtns();
            });

            _gridPalItemBtns.Children.Clear();

            for (var i = 0; i < 64; i++)
            {
                var btn = new PalItemBtn() { Idx = i };
                _buttons.Add(btn);
                _gridPalItemBtns.Children.Add(btn);

                btn.Click += (s, e) =>
                {
                    if (s is not PalItemBtn pib)
                    {
                        return;
                    }

                    if (_radioBtnOrderHorizontal.IsChecked == true)
                    {
                        _listBoxPalItem.SelectedIndex = pib.Idx;
                    }
                    else
                    {
                        _listBoxPalItem.SelectedIndex = pib.LocateCol * 8 + pib.LocateRow;
                    }

                    _listBoxPalItem.ScrollIntoView(_listBoxPalItem.SelectedItem);
                };
            }

            _listBoxPalItem.SelectionChanged += (s, e) =>
            {
                if (_listBoxPalItem.SelectedIndex < 0)
                {
                    return;
                }

                var idx = 0;

                if (_radioBtnOrderHorizontal.IsChecked == true)
                {
                    idx = _listBoxPalItem.SelectedIndex;
                }
                else
                {
                    var row = _listBoxPalItem.SelectedIndex % 8;
                    var col = _listBoxPalItem.SelectedIndex / 8;
                    idx = row * 8 + col;
                }

                UpdateOneBtnDisplay(idx);
                UpdatePalItemBtns();
                SelectPalItemBtn(idx);
            };

            _listBoxPalSet.SelectionChanged += (s, e) =>
            {
                if (_listBoxPalSet.SelectedIndex < 0)
                {
                    return;
                }

                UpdatePalSet();
            };

            _radioBtnOrderHorizontal.Checked += (s, e) => UpdatePalSet();
            _radioBtnOrderVertical.Checked += (s, e) => UpdatePalSet();

            _btnLeft.Click += (s, e) =>
            {
                if (_radioBtnOrderHorizontal.IsChecked == true)
                {
                    _listBoxPalItem.SelectedIndex = (_listBoxPalItem.Items.Count + _listBoxPalItem.SelectedIndex - 1) % _listBoxPalItem.Items.Count;
                }
                else
                {
                    var row = _listBoxPalItem.SelectedIndex / 8;
                    var col = _listBoxPalItem.SelectedIndex % 8;
                    row -= 1;

                    if (row < 0)
                    {
                        row = 7;
                        col -= 1;
                    }

                    if (col < 0)
                    {
                        col = 7;
                    }

                    _listBoxPalItem.SelectedIndex = row * 8 + col;
                }
                
                _listBoxPalItem.ScrollIntoView(_listBoxPalItem.SelectedItem);
            };

            _btnRight.Click += (s, e) =>
            {
                if (_radioBtnOrderHorizontal.IsChecked == true)
                {
                    _listBoxPalItem.SelectedIndex = (_listBoxPalItem.SelectedIndex + 1) % _listBoxPalItem.Items.Count;
                }
                else
                {
                    var row = _listBoxPalItem.SelectedIndex / 8;
                    var col = _listBoxPalItem.SelectedIndex % 8;
                    row += 1;

                    if (row > 7)
                    {
                        row = 0;
                        col += 1;
                    }

                    if (col > 7)
                    {
                        col = 0;
                    }

                    _listBoxPalItem.SelectedIndex = row * 8 + col;
                }
                
                _listBoxPalItem.ScrollIntoView(_listBoxPalItem.SelectedItem);
            };

            _btnUp.Click += (s, e) =>
            {
                if (_radioBtnOrderHorizontal.IsChecked == true)
                {
                    var row = _listBoxPalItem.SelectedIndex / 8;
                    var col = _listBoxPalItem.SelectedIndex % 8;
                    row -= 1;

                    if (row < 0)
                    {
                        row = 7;
                        col -= 1;
                    }

                    if (col < 0)
                    {
                        col = 7;
                    }

                    _listBoxPalItem.SelectedIndex = row * 8 + col;
                }
                else
                {
                    _listBoxPalItem.SelectedIndex = (_listBoxPalItem.Items.Count + _listBoxPalItem.SelectedIndex - 1) % _listBoxPalItem.Items.Count;
                }
                
                _listBoxPalItem.ScrollIntoView(_listBoxPalItem.SelectedItem);
            };

            _btnDown.Click += (s, e) =>
            {
                if (_radioBtnOrderHorizontal.IsChecked == true)
                {
                    var row = _listBoxPalItem.SelectedIndex / 8;
                    var col = _listBoxPalItem.SelectedIndex % 8;
                    row += 1;

                    if (row > 7)
                    {
                        row = 0;
                        col += 1;
                    }

                    if (col > 7)
                    {
                        col = 0;
                    }

                    _listBoxPalItem.SelectedIndex = row * 8 + col;
                }
                else
                {
                    _listBoxPalItem.SelectedIndex = (_listBoxPalItem.SelectedIndex + 1) % _listBoxPalItem.Items.Count;
                }

                _listBoxPalItem.ScrollIntoView(_listBoxPalItem.SelectedItem);
            };

            _btnClearAll.Click += (s, e) =>
            {
                if (!GeneralManager.Instance.ShowConfirmMsg(Main.Captions![Constants.Caption.Msg_ConfirmClear]))
                {
                    return;
                }

                foreach (var lps in _listPalSet)
                {
                    lps.PalItems.ForEach(pi => pi.Clear());
                    UpdatePalSet();
                }
            };

            _btnClear.Click += (s, e) =>
            {
                if (!GeneralManager.Instance.ShowConfirmMsg(Main.Captions![Constants.Caption.Msg_ConfirmClear]))
                {
                    return;
                }

                var lps = _listPalSet[_listBoxPalSet.SelectedIndex];
                lps.PalItems.ForEach(pi => pi.Clear());
                UpdatePalSet();
            };

            _txtBoxPSetDescription.TextChanged += (s, e) =>
            {
                UpdateDataPSetDescription();
            };
        }

        public void Init()
        {
            _listBoxPalSet.ItemsSource = _listPalSet;
            _listBoxPalSet.SelectedIndex = 0;
        }

        public void UpdateDataPSetDescription()
        {
            var lps = _listPalSet[_listBoxPalSet.SelectedIndex];
            lps.Description = _txtBoxPSetDescription.Text;
            CollectionViewSource.GetDefaultView(_listBoxPalSet.ItemsSource).Refresh();
        }

        public void SetEditDat(CommandPaletteConf.Settings st)
        {
            _st = st;

            _txtBoxName.Text = _st.SetName;
            _txtBoxDescription.Text = _st.SetDescription;

            var font = new FontFamily(st.CommandBtnFont);
            _txtBlockBtnSurface.FontFamily =font;
            _txtBlockBtnSurface.FontSize = _st.CommandBtnFontSize;

            for (var i = 0; i < _buttons.Count; i++)
            {
                _buttons[i].FontFamily = font;
                _buttons[i].FontSize = 9;
            }

            _listPalSet.Clear();

            _st.PalSets.ForEach(ps =>
            {
                var lps = new LocalPalSet()
                {
                    No = ps.No,
                    Description = ps.Description,
                };

                for (var row = 0; row < CommonDef.NumRow; row++)
                {
                    for (var col = 0; col < CommonDef.NumCol; col++)
                    {
                        var item = new PalItem() { LocateRow = row, LocateCol = col };

                        foreach (var pi in ps.PalItems)
                        {
                            if (pi.LocateRow == item.LocateRow && pi.LocateCol == item.LocateCol)
                            {
                                item.CopyToMe(pi);
                                break;
                            }
                        }

                        lps.PalItems.Add(item);
                    }
                }

                _listPalSet.Add(lps);
            });
        }

        public void Save()
        {
            if (_st == null)
            {
                return;
            }

            _st.SetName = _txtBoxName.Text;
            _st.SetDescription = _txtBoxDescription.Text;

            for (var i = 0; i < _st.PalSets.Count; i++)
            {
                var ps = _st.PalSets[i];
                var lps = _listPalSet[i];

                ps.Description = lps.Description;
                ps.PalItems.Clear();

                lps.PalItems.ForEach(pi =>
                {
                    if (!string.IsNullOrEmpty(pi.Command))
                    {
                        var item = new PalItem();
                        ps.PalItems.Add(new PalItem(pi));
                    }
                });
            }
        }

        private void UpdateOneBtnDisplay(int idx)
        {
            var lps = _listPalSet[_listBoxPalSet.SelectedIndex];
            var pi = lps.PalItems[idx];

            _gridBtnSurface.Background = string.IsNullOrEmpty(pi.Command) ? Brushes.LightGray : ColorFunctions.CreateColorBrush(pi.ColorName);
            _txtBlockBtnSurface.Text = pi.DispStr;
            _txtBlockBtnCmd.Text = pi.Command;
        }

        private void UpdateTargetBtnDisplay(int i)
        {
            var lps = _listPalSet[_listBoxPalSet.SelectedIndex];
            _buttons[i].Content = lps.PalItems[i].DispStr;
            _buttons[i].BgBrush = string.IsNullOrEmpty(lps.PalItems[i].Command) ? Brushes.LightGray : ColorFunctions.CreateColorBrush(lps.PalItems[i].ColorName);

            UpdateOneBtnDisplay(i);
        }

        private void UpdatePalSet()
        {
            var lps = _listPalSet[_listBoxPalSet.SelectedIndex];
            _txtBoxPSetDescription.Text = lps.Description;

            _listBoxPalItem.Items.Clear();

            Action<PalItem> addItem = item =>
            {
                _listBoxPalItem.Items.Add(new PalItemEditControl() { DataContext = item, ContextMenu = _contextMenu, UpdatedAction = UpdateTargetBtnDisplay, });
            };

            if (_radioBtnOrderHorizontal.IsChecked == true)
            {
                lps.PalItems.ForEach(item => addItem(item));
            }
            else
            {
                lps.PalItems.OrderBy(item => item.LocateCol).ToList().ForEach(item => addItem(item));
            }

            //_listBoxPalItem.SelectedIndex = 0;

            UpdatePalItemBtns();
        }

        public void UpdatePalItemBtns()
        {
            if (_listBoxPalSet.SelectedIndex < 0)
            {
                return;
            }

            var lps = _listPalSet[_listBoxPalSet.SelectedIndex];

            for (var i = 0; i < _buttons.Count; i++)
            {
                _buttons[i].Content = lps.PalItems[i].DispStr;
                _buttons[i].BgBrush = string.IsNullOrEmpty(lps.PalItems[i].Command) ? Brushes.LightGray : ColorFunctions.CreateColorBrush(lps.PalItems[i].ColorName);
            }
        }

        public void SelectPalItemBtn(int idx)
        {
            _buttons.ForEach(btn =>
            {
                btn.IsSelected = btn.Idx == idx;
            });
        }
    }
}
