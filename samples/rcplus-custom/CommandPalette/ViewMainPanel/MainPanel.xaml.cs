// -----------------------------------------------------------------------
// <copyright file="MainPanel.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Common;
using CommandPalette.Model;
using CommandPalette.View;
using CommandPalette.ViewMainPanel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CommandPalette
{
    /// <summary>
    /// Interaction logic for MainPanel.xaml
    /// </summary>
    public partial class MainPanel : UserControl
    {
        private static MainPanel? _instance;

        /// <summary>
        /// Singleton instance
        /// </summary>
        public static MainPanel? Instance => _instance;

        /// <summary>
        /// Create instance.
        /// </summary>
        /// <returns>Instance</returns>
        public static MainPanel CreateInstance()
        {
            if (_instance == null)
            {
                _instance = new MainPanel();
            }

            return _instance;
        }

        private List<PalSetButton> _setBtns = new List<PalSetButton>();
        private PalItemButton[,] _cmdBtns = new PalItemButton[CommonDef.NumRow, CommonDef.NumCol];

        private PalSetButton _currentPSetBtn;

        private bool _isEditing;

        public MainPanel()
        {
            InitializeComponent();

            CommandHistory.Instance.Rec = GeneralManager.Instance.Conf.Set.CommandHistoryRecStartAtLaunch;

            _btnDispSw.ClickedFunc = async () => await ViewManager.Instance.SwitchDockDlg();

            _btnAbort.ClickedFunc = async () =>
            {
                Vocalization.Instance.Pause();
                await GeneralManager.Instance.AbortSPELCmdEx();
            };

            GeneralManager.Instance.SpeechOutRequest = () => _checkBoxSpeechOutRequest.IsChecked == true;
            GeneralManager.Instance.SpeechOutReply = () => _checkBoxSpeechOutReply.IsChecked == true;
            Vocalization.Instance.GetConfRate = () => (int)_sliderSpeechOutRate.Value;
            Vocalization.Instance.GetConfVolume = () => (int)_sliderSpeechOutVolume.Value;

            Action<string, bool> txtToDisplay = (txt, error) =>
            {
                _txtDisplay.Foreground = error ? Brushes.Red : _brushDisplayFg;
                _txtDisplay.Text = txt;
            };

            GeneralManager.Instance.ExecAppCommandAction = (cmd, description) =>
            {
                if (!ExCommands.Instance.IsTargetCmdCat(cmd))
                {
                    return false;
                }

                var txt = "";

                if (!string.IsNullOrEmpty(description))
                {
                    txt = $"> {description} ({cmd})";
                }
                else
                {
                    txt = $"> {cmd}";
                }

                txtToDisplay(txt, false);
                var ret = ExCommands.Instance.Run(cmd, description, Window.GetWindow(this));
                txtToDisplay(txt + $"\n{ret.Reply}", false);

                return true;
            };

            GeneralManager.Instance.TxtToDisplayAction = txtToDisplay;

            for (var i = 0; i < GeneralManager.Instance.Conf.PalSets.Count; i++)
            {
                _gridSet.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                var btn = new PalSetButton()
                {
                    PSet = GeneralManager.Instance.Conf.PalSets[i]
                };
                btn.ClickedAction = obj =>
                {
                    _currentPSetBtn = obj;
                    PSetChanged();
                };
                _gridSet.Children.Add(btn);
                Grid.SetColumn(btn, i);
                btn.UpdateDisplay();

                _setBtns.Add(btn);
            }

            for (var row = 0; row < CommonDef.NumRow; row++)
            {
                _gridCmds.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            }

            for (var col = 0; col < CommonDef.NumCol; col++)
            {
                _gridCmds.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            }

            for (var row = 0; row < CommonDef.NumRow; row++)
            {
                for (var col = 0; col < CommonDef.NumCol; col++)
                {
                    var btn = new PalItemButton()
                    {
                        LocateRow = row,
                        LocateCol = col,
                    };
                    _gridCmds.Children.Add(btn);
                    Grid.SetRow(btn, row);
                    Grid.SetColumn(btn, col);
                    btn.UpdateDisplay();

                    _cmdBtns[row, col] = btn;
                }
            }

            _currentPSetBtn = _setBtns[0];
            PSetChanged();

            UpdateToEditBtn();

            _btnEdit.Click += (s, e) =>
            {
                _isEditing = !_isEditing;
                UpdateToEditBtn();

                _setBtns.ForEach(btn =>
                {
                    if (_isEditing)
                    {
                        btn.ToEdit();
                    }
                    else
                    {
                        btn.EndEdit();
                    }
                });

                foreach (var btn in _cmdBtns)
                {
                    if (_isEditing)
                    {
                        btn.ToEdit();
                    }
                    else
                    {
                        btn.EndEdit();
                    }
                }

                if (!_isEditing) // End Edit
                {
                    GeneralManager.Instance.Conf.SetPalSetsToSettingData();
                    GeneralManager.Instance.Conf.SaveAppSettingsToRCXConfiguration();
                }
            };

            _btnImport.Click += (s, e) => ImportSettings();
            _btnExport.Click += (s, e) => ExportSettings();

            {
                var st = GeneralManager.Instance.Conf.AppSet;

                _checkBoxSpeechOutRequest.IsChecked = st.SpeechOutputRequest;
                _checkBoxSpeechOutReply.IsChecked = st.SpeechOutputReply;

                _sliderSpeechOutRate.Value = st.SpeechOutRate;
                _sliderSpeechOutVolume.Value = st.SpeechOutVolume;
            }

            UpdateForConf();
        }

        public void End()
        {
            var st = GeneralManager.Instance.Conf.AppSet;

            st.SpeechOutputRequest = _checkBoxSpeechOutRequest.IsChecked == true;
            st.SpeechOutputReply = _checkBoxSpeechOutReply.IsChecked == true;

            st.SpeechOutRate = (int)_sliderSpeechOutRate.Value;
            st.SpeechOutVolume = (int)_sliderSpeechOutVolume.Value;

            GeneralManager.Instance.Conf.SaveAppSettingsToRCXConfiguration();
        }

        public void UpdateToEditBtn()
        {
            _btnEdit.Content = Main.Captions![_isEditing ? Constants.Caption.MainPanel_EndEdit : Constants.Caption.MainPanel_ToEdit];
        }

        public void UpdateCaptions()
        {
            _controllerConnection.UpdateCaptions();
            UpdateToEditBtn();
        }

        public void UpdateDisplay()
        {
            _setBtns.ForEach(btn => btn.UpdateDisplay());

            for (var row = 0; row < CommonDef.NumRow; row++)
            {
                for (var col = 0; col < CommonDef.NumCol; col++)
                {
                    var btn = _cmdBtns[row, col];
                    btn.UpdateDisplay();
                }
            }
        }

        public void PSetChanged()
        {
            var st = GeneralManager.Instance.Conf.Set;

            _txtBlockConfName.Text = st.SetName;

            _setBtns.ForEach(btn => btn.IsSelected = btn == _currentPSetBtn);

            for (var row = 0; row < CommonDef.NumRow; row++)
            {
                for (var col = 0; col < CommonDef.NumCol; col++)
                {
                    var btn = _cmdBtns[row, col];
                    btn.Apply();
                    btn.PItem = _currentPSetBtn!.PSet!.PalItems.FirstOrDefault(item => item.LocateRow == row && item.LocateCol == col);
                    btn.UpdateDisplay();
                }
            }
        }

        private void ImportSettings()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog()
            {
                FileName = "CommandPaletteConf",
                DefaultExt = ".txt",
                Filter = "Text documents (.txt)|*.txt",
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            var commandPaletteConf = new CommandPaletteConf();
            commandPaletteConf.LoadSettingsFromFile(dialog.FileName);
            GeneralManager.Instance.Conf.SetCommandPaletteConfSettings(commandPaletteConf.Set);
            GeneralManager.Instance.Conf.SetPalSetsFromSettingData();
            GeneralManager.Instance.Conf.SaveAppSettingsToRCXConfiguration();
            ViewManager.Instance.UpdateForConf();
        }

        private void ExportSettings()
        {
            var dialog = new Microsoft.Win32.SaveFileDialog()
            {
                FileName = "CommandPaletteConf",
                DefaultExt = ".txt",
                Filter = "Text documents (.txt)|*.txt",
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            var commandPaletteConf = new CommandPaletteConf(GeneralManager.Instance.Conf.Set);
            commandPaletteConf.SaveSettingsToFile(dialog.FileName);
        }

        private Brush _brushDisplayFg = Brushes.Black;

        public void UpdateForConf()
        {
            var st = GeneralManager.Instance.Conf.Set;

            _txtBlockConfName.Text = st.SetName;

            Background = ColorFunctions.CreateColorBrush(st.MainPanelBgColor);

            _txtDisplay.Background = ColorFunctions.CreateColorBrush(st.DisplayAreaBgColor);
            _brushDisplayFg = ColorFunctions.CreateColorBrush(st.DisplayAreaFgColor);
            _txtDisplay.Foreground = _brushDisplayFg;
            _txtDisplay.FontFamily = new FontFamily(st.DisplayAreaFont);
            _txtDisplay.FontSize = st.DisplayAreaFontSize;

            _frameSpeech.Visibility = st.IsSpeechEnabled ? Visibility.Visible : Visibility.Collapsed;

            _btnEdit.IsEnabled = !st.SuppressEditing;

            {
                var font = new FontFamily(st.CommandBtnFont);

                for (var row = 0; row < CommonDef.NumRow; row++)
                {
                    for (var col = 0; col < CommonDef.NumCol; col++)
                    {
                        var btn = _cmdBtns[row, col];
                        btn._txtDisp.FontFamily = font;
                        btn._txtDisp.FontSize = st.CommandBtnFontSize;
                    }
                }
            }
        }

        public async Task ExecAction(int setNo, int itemLocRow, int itemLocCol)
        {
            if (setNo < 0)
            {
                return;
            }

            _currentPSetBtn = _setBtns[setNo];
            PSetChanged();

            if (itemLocRow < 0) return;
            if (itemLocCol < 0) return;

            await _cmdBtns[itemLocRow, itemLocCol].ExecCmd();
        }
    }
}
