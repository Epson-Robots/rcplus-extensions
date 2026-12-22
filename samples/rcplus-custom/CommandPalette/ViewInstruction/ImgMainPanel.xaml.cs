// -----------------------------------------------------------------------
// <copyright file="ImgMainPanel.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for ImgMainPanel.xaml
    /// </summary>
    public partial class ImgMainPanel : UserControl
    {
        private List<Border> _setBtns = new List<Border>();
        private List<Border> _cmdBtns = new List<Border>();

        public ImgMainPanel()
        {
            InitializeComponent();

            _gridSetBtns.Children.Clear();

            for (var i = 0; i < 8; i++)
            {
                var bdr = new Border();
                _setBtns.Add(bdr);
                _gridSetBtns.Children.Add(bdr);
                Grid.SetColumn(bdr, i);
            }

            _gridCmdBtns.Children.Clear();

            for (var i = 0; i < 64; i++)
            {
                var bdr = new Border();
                _cmdBtns.Add(bdr);
                _gridCmdBtns.Children.Add(bdr);
                Grid.SetColumn(bdr, i % 8);
                Grid.SetRow(bdr, i / 8);
            }

            _gridMark.MouseLeftButtonDown += async (s, e) => await Run();
        }

        public int SetNo { get; set; } = -1;
        public int ItemLocRow { get; set; } = -1;
        public int ItemLocCol { get; set; } = -1;

        public void SetTarget(int setNo, int itemLocRow, int itemLocCol, bool action, bool viewOnly, CommandPaletteConf.Settings conf)
        {
            SetNo = setNo;
            ItemLocRow = itemLocRow;
            ItemLocCol = itemLocCol;

            Action<Border> setActive = bdr =>
            {
                bdr.BorderBrush = Brushes.DodgerBlue;
                bdr.BorderThickness = new Thickness(2);
            };

            setActive(_setBtns[setNo]);

            var ps = conf.PalSets[setNo];
            _txtBlockSet.Text = $"{ps.No} {ps.Description}";

            if (itemLocRow >= 0 && itemLocCol >= 0)
            {
                setActive(_cmdBtns[itemLocRow * 8 + itemLocCol]);

                var item = ps.GetPalItem(itemLocRow, itemLocCol);

                if (item != null)
                {
                    _txtBlockCmd.Text = item.DispStr;
                }
            }

            if (action)
            {
                _gridAction.Visibility = Visibility.Visible;
                _gridMark.Visibility = viewOnly ? Visibility.Hidden : Visibility.Visible;
            }
            else
            {
                _gridAction.Visibility = Visibility.Hidden;
            }
        }

        public async Task Run()
        {
            await MainPanel.Instance!.ExecAction(SetNo, ItemLocRow, ItemLocCol);
        }
    }
}
