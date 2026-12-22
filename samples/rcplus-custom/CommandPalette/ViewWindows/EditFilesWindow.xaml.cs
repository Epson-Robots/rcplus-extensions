// -----------------------------------------------------------------------
// <copyright file="EditFilesWindow.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using CommandPalette.ViewMainPanel;
using System.IO;
using System.Windows;

namespace CommandPalette.ViewWindows
{
    /// <summary>
    /// Interaction logic for EditFilesWindow.xaml
    /// </summary>
    public partial class EditFilesWindow : Window
    {
        public EditFilesWindow()
        {
            InitializeComponent();

            _instructionEditPane.Init(this);
            _settingsPane.Init(this);

            _btnSelectFolder.Click += (s, e) =>
            {
                var st = GeneralManager.Instance.Conf.AppSet;

                var dlg = new Microsoft.Win32.OpenFolderDialog { Title = "CommandPalette" };

                if (!string.IsNullOrEmpty(st.CommandPaletteSetFilesFolder))
                {
                    dlg.InitialDirectory = st.CommandPaletteSetFilesFolder;
                }

                if (dlg.ShowDialog() != true)
                {
                    return;
                }

                st.CommandPaletteSetFilesFolder = dlg.FolderName;
                UpdateDisplay();
            };

            _btnUpdateFromCurrent.Click += (s, e) =>
            {
                LoadSettings();
                SetSet();
            };

            _btnImport.Click += (s, e) =>
            {
                if (!GeneralManager.Instance.ShowConfirmMsg(Main.Captions![Constants.Caption.Msg_ConfirmImport]))
                {
                    return;
                }

                var st = GeneralManager.Instance.Conf.Set;

                if (_listBoxFiles.SelectedIndex == 0)
                {
                    return;
                }

                DispToConf();
                ConfToCurrent();
                _listBoxFiles.SelectedIndex = 0;
            };

            _btnExport.Click += (s, e) =>
            {
                var st = GeneralManager.Instance.Conf.AppSet;

                if (_listBoxFiles.SelectedIndex != 0)
                {
                    return;
                }

                if (!System.IO.Directory.Exists(st.CommandPaletteSetFilesFolder))
                {
                    GeneralManager.Instance.ShowMsg(Main.Captions![Constants.Caption.Msg_FolderNotExist]);
                    return;
                }

                DispToConf();

                var filepath = st.CommandPaletteSetFilesFolder + "\\" + $"CommandPaletteConf_{_conf.Set.SetName}.txt";

                if (System.IO.File.Exists(filepath))
                {
                    GeneralManager.Instance.ShowMsg(Main.Captions![Constants.Caption.Msg_FileAlreadyExist]);
                    return;
                }

                _conf.SaveSettingsToFile(filepath);

                UpdateDisplay();
            };

            _btnSave.Click += (s, e) =>
            {
                if (_listBoxFiles.SelectedIndex < 0)
                {
                    return;
                }

                if (_listBoxFiles.SelectedItem is not string filename)
                {
                    return;
                }

                DispToConf();

                if (_listBoxFiles.SelectedIndex == 0)
                {
                    ConfToCurrent();
                }
                else
                {
                    var st = GeneralManager.Instance.Conf.AppSet;

                    var filepath = st.CommandPaletteSetFilesFolder + "\\" + filename;

                    if (!System.IO.File.Exists(filepath))
                    {
                        GeneralManager.Instance.ShowMsg(Main.Captions![Constants.Caption.Msg_FileNotExist]);
                        return;
                    }

                    var json = _conf.CreateSettingsJson();
                    System.IO.File.WriteAllText(filepath, json);
                }
            };

            _listBoxFiles.SelectionChanged += (s, e) =>
            {
                var st = GeneralManager.Instance.Conf.AppSet;

                if (_listBoxFiles.SelectedIndex < 0)
                {
                    return;
                }

                if (_listBoxFiles.SelectedIndex == 0)
                {
                    LoadSettings();
                    SetSet();
                    _btnUpdateFromCurrent.IsEnabled = false;
                    _btnImport.IsEnabled = false;
                    _btnExport.IsEnabled = true;
                }
                else
                {
                    _btnUpdateFromCurrent.IsEnabled = true;
                    _btnImport.IsEnabled = true;
                    _btnExport.IsEnabled = false;

                    if (_listBoxFiles.SelectedItem is not string filename)
                    {
                        return;
                    }

                    var filepath = st.CommandPaletteSetFilesFolder + "\\" + filename;

                    if (!System.IO.File.Exists(filepath))
                    {
                        GeneralManager.Instance.ShowMsg(Main.Captions![Constants.Caption.Msg_FileNotExist]);
                        return;
                    }

                    try
                    {
                        _conf.LoadSettingsFromFile(filepath);
                        SetSet();
                    }
                    catch (Exception ex)
                    {
                        GeneralManager.Instance.ShowMsg(ex.Message);
                    }
                }
            };

            _btnClose.Click += (s, e) =>
            {
                Close();
            };

            LoadSettings();
            _editPane.Init();

            UpdateDisplay();
        }

        private CommandPaletteConf _conf { get; } = new CommandPaletteConf();
        private const string _strCurrent = "Current";

        private void LoadSettings()
        {
            _conf.Set.CopyToMe(GeneralManager.Instance.Conf.Set);
        }

        private void SetSet()
        {
            _editPane.SetEditDat(_conf.Set);
            _editPane._listBoxPalSet.SelectedIndex = 0;
            _instructionEditPane.SetSet(_conf.Set);
            _settingsPane.SetSet(_conf.Set);
        }

        private void DispToConf()
        {
            _editPane.Save();
            _instructionEditPane.Save();
        }

        private void ConfToCurrent()
        {
            GeneralManager.Instance.Conf.Set.CopyToMe(_conf.Set);
            GeneralManager.Instance.Conf.SetPalSetsFromSettingData();

            ViewManager.Instance.UpdateForConf();
        }

        private void UpdateDisplay()
        {
            var st = GeneralManager.Instance.Conf.AppSet;

            _txtBlockFolder.Text = st.CommandPaletteSetFilesFolder;

            _listBoxFiles.Items.Clear();

            _listBoxFiles.Items.Add(_strCurrent);

            if (System.IO.Directory.Exists(st.CommandPaletteSetFilesFolder))
            {
                var files = Directory.GetFiles(st.CommandPaletteSetFilesFolder, "*.txt");

                foreach (string file in files)
                {
                    _listBoxFiles.Items.Add(System.IO.Path.GetFileName(file));
                }
            }

            _listBoxFiles.SelectedIndex = 0;
        }
    }
}
