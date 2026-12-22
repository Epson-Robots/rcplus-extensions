// -----------------------------------------------------------------------
// <copyright file="PalSetButton.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CommandPalette.View
{
    /// <summary>
    /// Interaction logic for SelectButton.xaml
    /// </summary>
    public partial class PalSetButton : UserControl
    {
        public int No { get; set; }

        public PalSet? PSet { get; set; }

        public Action<PalSetButton>? ClickedAction { get; set; }

        private bool _isEditing;

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                UpdateDisplay();
            }
        }

        private bool _isSelected;

        public PalSetButton()
        {
            InitializeComponent();

            _border.PreviewMouseLeftButtonDown += async (s, e) =>
            {
                if (GeneralManager.Instance.Conf.Set.MainPanelBtnClickSound)
                {
                    await SoundManager.Instance.Play(!GeneralManager.Instance.IsRunning);
                }
                ClickedAction?.Invoke(this);
            };
        }

        public void UpdateDisplay()
        {
            _border.BorderBrush = _isSelected ? Brushes.DodgerBlue : Brushes.LightGray;
            _txtBoxDesc.Visibility = _isEditing ? Visibility.Visible : Visibility.Hidden;

            if (PSet != null)
            {
                _txtNo.Text = $"{PSet.No}";
                _txtDesc.Text = $"{PSet.Description}";
                _txtBoxDesc.Text = $"{PSet.Description}";
            }
        }

        public void ToEdit()
        {
            _isEditing = true;
            UpdateDisplay();
        }

        public void EndEdit()
        {
            _isEditing = false;

            if (PSet != null)
            {
                PSet.Description = _txtBoxDesc.Text;
            }

            UpdateDisplay();
        }
    }
}
