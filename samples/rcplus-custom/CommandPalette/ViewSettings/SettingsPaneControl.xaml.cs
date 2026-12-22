// -----------------------------------------------------------------------
// <copyright file="SettingsPaneControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using CommandPalette.ViewWindows;
using System.Windows;
using System.Windows.Controls;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for SettingsPaneControl.xaml
    /// </summary>
    public partial class SettingsPaneControl : UserControl
    {
        private CommandPaletteConf.Settings _st = GeneralManager.Instance.Conf.Set;

        public SettingsPaneControl()
        {
            InitializeComponent();

            _btnTestSpeechRunWord.Click += async (s, e) =>
            {
                await Vocalization.Instance.Vocalize(_st.SpeechRunWord, true);
            };

            _btnTestSpeechErrorOccurredWord.Click += async (s, e) =>
            {
                await Vocalization.Instance.Vocalize(_st.SpeechErrorOccurredWord, true);
            };
        }

        public void Init(Window? owner)
        {
            SelectFontWindow.SelectFont(owner, _btnDisplayAreaFont, _txtBoxDisplayAreaFont, word => { _st.DisplayAreaFont = word; });
            SelectFontWindow.SelectFont(owner, _btnCommandBtnFont, _txtBoxCommandBtnFont, word => { _st.CommandBtnFont = word; });

            _btnVoiceCulture.Click += (s, e) =>
            {
                _st.SpeechVoiceCulture = SelectWordWindow.SelectWord(
                    Main.Captions![Constants.Caption.Common_CultureSelect],
                    Vocalization.Instance.GetVoiceCultureList(),
                    _txtBoxVoiceCulture.Text,
                    owner);

                _txtBoxVoiceCulture.Text = _st.SpeechVoiceCulture;
            };

            _btnVoiceName.Click += (s, e) =>
            {
                var ret = SelectVoiceWindow.SelectWord(
                    _txtBoxVoiceCulture.Text,
                    _txtBoxVoiceName.Text,
                    owner);

                _st.SpeechVoiceCulture = ret.Culture;
                _st.SpeechVoiceName = ret.Name;

                _txtBoxVoiceCulture.Text = _st.SpeechVoiceCulture;
                _txtBoxVoiceName.Text = _st.SpeechVoiceName;
            };
        }

        public void SetSet(CommandPaletteConf.Settings st)
        {
            _st = st;
            DataContext = null;
            DataContext = _st;
        }
    }
}
