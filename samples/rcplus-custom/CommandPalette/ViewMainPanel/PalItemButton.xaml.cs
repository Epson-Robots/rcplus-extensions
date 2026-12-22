// -----------------------------------------------------------------------
// <copyright file="PalItemButton.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Common;
using CommandPalette.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace CommandPalette.View
{
    /// <summary>
    /// Interaction logic for PalItemButton.xaml
    /// </summary>
    public partial class PalItemButton : UserControl
    {
        public int LocateRow { get; set; }
        public int LocateCol { get; set; }

        public PalItem? PItem { get; set; }

        private bool _isEditing;
        private bool _isRunning;

        public PalItemButton()
        {
            InitializeComponent();

            _border.PreviewMouseLeftButtonDown += async (s, e) => await ExecCmd();
            _btnColor.Click += (s, e) =>
            {
                if (PItem == null)
                {
                    return;
                }

                var win = new SelectColorWindow(PItem.ColorName) { Owner = Window.GetWindow(this) };
                win.ShowDialog();
                PItem.ColorName = win.SelectedColorName;
                Apply();
                UpdateDisplay();
            };
        }

        public async Task ExecCmd()
        {
            if (_isEditing)
            {
                return;
            }

            if (_isRunning)
            {
                return;
            }

            if (PItem == null)
            {
                return;
            }

            if (!PItem.IsEnable)
            {
                return;
            }

            if (GeneralManager.Instance.Conf.Set.MainPanelBtnClickSound)
            {
                await SoundManager.Instance.Play(!GeneralManager.Instance.IsRunning);
            }

            if (GeneralManager.Instance.IsRunning)
            {
                return;
            }

            var sb = FindResource("RunAnimation") as Storyboard;
            sb?.Begin(); ;
            _isRunning = true;
            await GeneralManager.Instance.ReqCmd(PItem.Command, PItem.Description);
            _isRunning = false;
            await Task.Delay(400);
            sb?.Stop();
        }

        public void UpdateDisplay()
        {
            _txtLoc.Text = $"{LocateRow} {LocateCol}";

            _gridNormalMode.Visibility = !_isEditing ? Visibility.Visible : Visibility.Hidden;
            _gridEditMode.Visibility = _isEditing ? Visibility.Visible : Visibility.Hidden;

            Brush? brush = null;

            if (PItem != null)
            {
                if (PItem.IsEnable)
                {
                    brush = ColorFunctions.CreateColorBrush(PItem.ColorName);
                }

                _txtDisp.Text = PItem.DispStr;
                _txtBoxDesc.Text = PItem.Description;
                _txtBoxCmd.Text = PItem.Command;
            }
            else
            {
                _txtDisp.Text = "";
                _txtBoxDesc.Text = "";
                _txtBoxCmd.Text = "";
            }

            _border.Background = brush ?? Brushes.White;
            _btnColor.Background = brush ?? Brushes.LightGray;
        }

        public void Apply()
        {
            if (PItem != null && _isEditing)
            {
                PItem.Description = _txtBoxDesc.Text;
                PItem.Command = _txtBoxCmd.Text;
            }
        }

        public void ToEdit()
        {
            _isEditing = true;
            UpdateDisplay();
        }

        public void EndEdit()
        {
            Apply();
            _isEditing = false;
            UpdateDisplay();
        }
    }
}
