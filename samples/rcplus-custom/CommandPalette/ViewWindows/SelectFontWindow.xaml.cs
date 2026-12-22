// -----------------------------------------------------------------------
// <copyright file="SelectFontWindow.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CommandPalette.ViewWindows
{
    /// <summary>
    /// Interaction logic for SelectFontWindow.xaml
    /// </summary>
    public partial class SelectFontWindow : Window
    {
        public string SelectedWord { get; set; }

        public SelectFontWindow(string currentWord)
        {
            InitializeComponent();

            SelectedWord = currentWord;

            foreach (var font in Fonts.SystemFontFamilies)
            {
                _listBox.Items.Add(new TextBlock() { FontFamily = font, Text = font.Source });
            }

            Action okEnd = () =>
            {
                if (_listBox.SelectedItem is TextBlock tb)
                {
                    SelectedWord = tb.FontFamily.Source;
                }

                Close();
            };

            _listBox.MouseDoubleClick += (s, e) => okEnd();
            _btnOK.Click += (s, e) => okEnd();
            _btnCancel.Click += (s, e) => Close();
        }

        public static string SelectWord(string currentWord, Window? owner)
        {
            var win = new SelectFontWindow(currentWord) { Owner = owner };
            win.ShowDialog();
            return win.SelectedWord;
        }

        public static void SelectFont(Window? owner, Button btn, TextBox txtBox, Action<string> setWord)
        {
            btn.Click += (s, e) =>
            {
                var word = SelectFontWindow.SelectWord(
                    txtBox.Text,
                    owner);

                txtBox.Text = word;
                setWord(word);
            };
        }
    }
}
