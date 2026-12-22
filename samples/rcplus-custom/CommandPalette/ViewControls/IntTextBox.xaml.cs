using System.Text.RegularExpressions;
// -----------------------------------------------------------------------
// <copyright file="IntTextBox.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using System.Windows;
using System.Windows.Controls;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for IntTextBox.xaml
    /// </summary>
    public partial class IntTextBox : UserControl
    {
        public int Val
        {
            get => (int)GetValue(ValProperty);
            set => SetValue(ValProperty, value);
        }

        public static readonly DependencyProperty ValProperty = DependencyProperty.Register(
            nameof(Val),
            typeof(int),
            typeof(IntTextBox),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValChanged));

        private static void OnValChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (IntTextBox)d;
            control.UpdateDisplay();
        }

        public int MinVal
        {
            get => _minVal;
            set => _minVal = value;
        }
        public int MaxVal
        {
            get => _maxVal;
            set
            {
                _maxVal = value;
                UpdateMaxLength();
            }
        }

        private int _minVal;
        private int _maxVal = 9999;

        public IntTextBox()
        {
            InitializeComponent();

            _txtVal.PreviewTextInput += (s, e) =>
            {
                Regex regex = new Regex("[^0-9]");
                e.Handled = regex.IsMatch(e.Text);
            };

            DataObject.AddPastingHandler(_txtVal, (s, e) =>
            {
                if (e.DataObject.GetDataPresent(typeof(string)))
                {
                    string text = (string)e.DataObject.GetData(typeof(string));
                    Regex regex = new Regex("[^0-9]");

                    if (regex.IsMatch(text))
                    {
                        e.CancelCommand();
                    }
                }
                else
                {
                    e.CancelCommand();
                }
            });

            _txtVal.TextChanged += (s, e) =>
            {
                if (_updating) return;

                try
                {
                    Val = int.Parse(_txtVal.Text);
                }
                catch
                {
                }
            };

            _btnUp.Click += (s, e) =>
            {
                Val = Math.Min(_maxVal, Val + 1);
            };

            _btnDown.Click += (s, e) =>
            {
                Val = Math.Max(_minVal, Val - 1);
            };
        }

        private void UpdateMaxLength()
        {
            _txtVal.MaxLength = _maxVal == 0 ? 1 : (int)Math.Log10(Math.Abs(_maxVal)) + 1;
        }

        private bool _updating = false;

        public void UpdateDisplay()
        {
            _updating = true;
            _txtVal.Text = $"{Val}";
            _updating = false;
        }
    }
}
