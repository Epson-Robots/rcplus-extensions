// -----------------------------------------------------------------------
// <copyright file="SelectVoiceWindow.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using System.Windows;

namespace CommandPalette.ViewWindows
{
    /// <summary>
    /// Interaction logic for SelectVoiceWindow.xaml
    /// </summary>
    public partial class SelectVoiceWindow : Window
    {
        public string SelectedCulture { get; set; }

        public string SelectedName { get; set; }

        private List<Vocalization.VoiceInfo> _voiceInfos = new List<Vocalization.VoiceInfo>();

        public SelectVoiceWindow(string currentCulture, string currentName)
        {
            InitializeComponent();

            SelectedCulture = currentCulture;
            SelectedName = currentName;

            _voiceInfos = Vocalization.Instance.GetVoiceList();

            var cultures = _voiceInfos.Select(vi => vi.Culture).Distinct().ToList();
            _comboBoxCulture.ItemsSource = cultures;

            _comboBoxCulture.SelectionChanged += (s, e) =>
            {
                if (_comboBoxCulture.SelectedItem is string culture)
                {
                    _listBox.ItemsSource = _voiceInfos.Where(vi => vi.Culture == culture);
                }
            };

            _comboBoxCulture.SelectedIndex = cultures.IndexOf(currentCulture);

            Action okEnd = () =>
            {
                if (_listBox.SelectedItem is Vocalization.VoiceInfo vi)
                {
                    SelectedCulture = vi.Culture;
                    SelectedName = vi.Name;
                }

                Close();
            };

            _listBox.MouseDoubleClick += (s, e) => okEnd();
            _btnOK.Click += (s, e) => okEnd();
            _btnCancel.Click += (s, e) => Close();
        }

        public static (string Culture, string Name) SelectWord(string currentCulture, string currentName, Window? owner)
        {
            var win = new SelectVoiceWindow(currentCulture, currentName) { Owner = owner };
            win.ShowDialog();
            return (win.SelectedCulture, win.SelectedName);
        }
    }
}
