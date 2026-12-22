// -----------------------------------------------------------------------
// <copyright file="MainPanelCradle.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using CommandPalette.ViewControls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CommandPalette
{
    /// <summary>
    /// Interaction logic for MainPanelCradle.xaml
    /// </summary>
    public partial class MainPanelCradle : UserControl
    {
        public static MainPanelCradle Instance { get; } = new MainPanelCradle();

        private InstructionPaneControl _instructionPane = new InstructionPaneControl() { Margin = new Thickness(8, 8, 0, 8), };
        private CommandHistoryControl _commandHistory = new CommandHistoryControl() { Margin = new Thickness(0, 8, 0, 8), };

        private MainPanelCradle()
        {
            InitializeComponent();

            _commandHistory.SetItemsSource(CommandHistory.Instance.Items);

            CommandHistory.Instance.Items.CollectionChanged += (s, e) =>
            {
                if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
                {
                    _commandHistory.OnAddItem();
                }
                else if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Reset)
                {
                    _commandHistory.OnResetItems();
                }
            };

            UpdateForConf();
        }

        private class ItemsVisibilityStat
        {
            private bool _setted;
            private bool _showInstruction;
            private bool _showCommandHistory;

            public bool SetStat(CommandPaletteConf.Settings st)
            {
                var showInstruction = st.DockingShowInstruction;
                var showCommandHistory = st.DockingShowCommandHistory;

                var changed = false;

                if (_setted)
                {
                    changed = (_showInstruction != showInstruction) || (_showCommandHistory != showCommandHistory);
                }
                else
                {
                    changed = true;
                }

                _setted = true;
                _showInstruction = showInstruction;
                _showCommandHistory = showCommandHistory;

                return changed;
            }
        }

        private ItemsVisibilityStat _itemsVisibilityStat = new ItemsVisibilityStat();

        public void UpdateForConf()
        {
            var st = GeneralManager.Instance.Conf.Set;

            if (_itemsVisibilityStat.SetStat(st))
            {
                _gridLeft.Children.Clear();
                _gridLeft.ColumnDefinitions.Clear();

                if (st.DockingShowInstruction)
                {
                    _gridLeft.Children.Add(_instructionPane);
                    _gridLeft.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star), });
                    Grid.SetColumn(_instructionPane, 0);
                }

                if (st.DockingShowCommandHistory)
                {
                    var marginLeft = 8;

                    if (_gridLeft.ColumnDefinitions.Count > 0)
                    {
                        marginLeft = 0;
                        var splitter = new GridSplitter()
                        {
                            Width = 8,
                            Background = Brushes.Transparent,
                            VerticalAlignment = VerticalAlignment.Stretch,
                            HorizontalAlignment = HorizontalAlignment.Center,
                            Cursor = Cursors.SizeWE,
                        };
                        _gridLeft.Children.Add(splitter);
                        _gridLeft.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(), });
                        Grid.SetColumn(splitter, _gridLeft.ColumnDefinitions.Count - 1);
                    }

                    _commandHistory.Margin = new Thickness(marginLeft, 8, 0, 8);
                    _gridLeft.Children.Add(_commandHistory);
                    _gridLeft.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star), });
                    Grid.SetColumn(_commandHistory, _gridLeft.ColumnDefinitions.Count - 1);
                }
            }

            if (st.DockingMaximumWidthLimit)
            {
                _columnDefLeft.Width = new GridLength(1, GridUnitType.Star);
                _columnDefRight.MaxWidth = st.DockingMaximumWidth;
                _gridSplitter.Visibility = Visibility.Visible;
            }
            else
            {
                _columnDefLeft.Width = new GridLength(0, GridUnitType.Star);
                _columnDefRight.MaxWidth = double.PositiveInfinity;
                _gridSplitter.Visibility = Visibility.Collapsed;
            }

            _instructionPane.SetInstruction(st);
        }
    }
}
