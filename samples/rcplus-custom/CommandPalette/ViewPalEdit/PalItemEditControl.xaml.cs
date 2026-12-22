// -----------------------------------------------------------------------
// <copyright file="PalItemEditControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using System.Windows.Controls;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for PalItemEditControl.xaml
    /// </summary>
    public partial class PalItemEditControl : UserControl
    {
        public Action<int>? UpdatedAction { get ; set; }

        public PalItemEditControl()
        {
            InitializeComponent();

            _colorSelect.ColorChangedAction = NoticeChanged;
            _txtBoxDescription.TextChanged += (s, e) => NoticeChanged();
            _txtBoxCommand.TextChanged += (s, e) => NoticeChanged();

            _btnTestVocal.Click += async (s, e) =>
            {
                if (DataContext is PalItem pi)
                {
                    await Vocalization.Instance.Vocalize(pi.DispStr, true);
                }
            };
        }

        private void NoticeChanged()
        {
            if (DataContext is not PalItem pi)
            {
                return;
            }

            UpdatedAction?.Invoke(pi.GetIdx());
        }
    }
}
