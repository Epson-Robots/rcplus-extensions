// -----------------------------------------------------------------------
// <copyright file="InstructionLineControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for InstructionLineControl.xaml
    /// </summary>
    public partial class InstructionLineControl : UserControl
    {
        public string Text
        {
            get => _txtBlock.Text;
            set
            {
                _txtBlock.Text = value;
            }
        }

        public int Level { get; }

        public Func<Task>? HeadMarkClickAsync { get; set; }

        private double _defFontSize = 10;

        public enum ERunType
        {
            None,
            AloudText,
            Pause,
            ExecAction,
        }

        public ERunType RunType { get; }

        public string LineTxt { get; }

        public InstructionLineControl(string line, CommandPaletteConf.Settings conf, bool viewOnly)
        {
            LineTxt = line;

            InitializeComponent();

            _img.Visibility = Visibility.Collapsed;
            _gridMark.Visibility = Visibility.Hidden;
            _txtBlock.FontFamily = new FontFamily(conf.InstructionFont);

            Action<double, bool> setFont = (sz, bold) =>
            {
                _defFontSize = sz;
                _txtBlock.FontSize = sz;

                if (bold)
                {
                    FontWeight = FontWeights.Bold;
                }
            };

            if (line.StartsWith("$Illust ") || line.StartsWith("$Palette "))
            {
                _img.Visibility = Visibility.Visible;
                _grid.Visibility = Visibility.Collapsed;

                var setNo = 0;
                var itemLocRow = -1;
                var itemLocCol = -1;

                try
                {
                    var words = line.Split(' ');

                    if (words.Length > 1)
                    {
                        setNo = int.Parse(words[1]);
                    }

                    if (words.Length > 2)
                    {
                        itemLocRow = int.Parse(words[2]);
                    }

                    if (words.Length > 3)
                    {
                        itemLocCol = int.Parse(words[3]);
                    }

                    var action = line.StartsWith("$Palette ");

                    if (action)
                    {
                        RunType = ERunType.ExecAction;
                    }

                    _img.SetTarget(setNo, itemLocRow, itemLocCol, action, viewOnly, conf);
                }
                catch(Exception)
                {

                }
            }
            else if (line.StartsWith("$Pause"))
            {
                Text = "Pause";
                setFont(14, true);
                _txtBlock.Foreground = Brushes.Orange;
                RunType = ERunType.Pause;
            }
            else if (line.StartsWith("#### "))
            {
                Level = 4;
                Text = line.Substring(5);
                setFont(14, true);
                RunType = ERunType.AloudText;
            }
            else if (line.StartsWith("### "))
            {
                Level = 3;
                Text = line.Substring(4);
                setFont(16, true);
                RunType = ERunType.AloudText;
            }
            else if (line.StartsWith("## "))
            {
                Level = 2;
                Text = line.Substring(3);
                setFont(20, true);
                RunType = ERunType.AloudText;
            }
            else if (line.StartsWith("# "))
            {
                Level = 1;
                Text = line.Substring(2);
                setFont(24, true);
                RunType = ERunType.AloudText;
            }
            else if (line.StartsWith("- "))
            {
                Text = line.Substring(2);
                _content.Content = new Ellipse() { Width = 5, Height = 5, Margin = new Thickness(4, 0, 4, 0), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Fill = Brushes.Black };
                setFont(12, false);
                RunType = ERunType.AloudText;
            }
            else
            {
                Text = line;
                setFont(12, false);

                if (!string.IsNullOrEmpty(Text))
                {
                    RunType = ERunType.AloudText;
                }
            }

            _gridMark.MouseLeftButtonDown += async (s, e) =>
            {
                if (_gridMark.Visibility == Visibility.Visible && HeadMarkClickAsync != null)
                {
                    await HeadMarkClickAsync();
                }
            };
        }

        public void UpdateFontSize(int diff)
        {
            _txtBlock.FontSize = _defFontSize + diff;
        }

        public void Select(bool select, bool showAnimation = false)
        {
            _gridMark.Visibility = select ? Visibility.Visible : Visibility.Hidden;

            if (select && showAnimation)
            {
                var sb = FindResource("RunAnimation") as Storyboard;
                sb?.Begin();
            }
        }

        public async Task Run(bool execAction)
        {
            if (RunType == ERunType.AloudText)
            {
                await Vocalization.Instance.Vocalize(Text, true);
            }
            else if (RunType == ERunType.ExecAction)
            {
                if (execAction)
                {
                    await _img.Run();
                }

                await Task.Delay(2000);
            }
        }
    }
}
