// -----------------------------------------------------------------------
// <copyright file="SelectWordWindow.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using System.Windows;

namespace CommandPalette.ViewWindows
{
    /// <summary>
    /// Interaction logic for SelectWordWindow.xaml
    /// </summary>
    public partial class SelectWordWindow : Window
    {
        public string SelectedWord { get; set; }

        public SelectWordWindow(string title, List<string> words, string currentWord)
        {
            InitializeComponent();

            Title = title;
            _listBox.ItemsSource = words;
            SelectedWord = currentWord;

            Action okEnd = () =>
            {
                if (_listBox.SelectedItem is string word)
                {
                    SelectedWord = word;
                }

                Close();
            };

            _listBox.MouseDoubleClick += (s, e) => okEnd();
            _btnOK.Click += (s, e) => okEnd();
            _btnCancel.Click += (s, e) => Close();
        }

        public static string SelectWord(string title, List<string> words, string currentWord, Window? owner)
        {
            var win = new SelectWordWindow(title, words, currentWord) { Owner = owner };
            win.ShowDialog();
            return win.SelectedWord;
        }
    }
}
