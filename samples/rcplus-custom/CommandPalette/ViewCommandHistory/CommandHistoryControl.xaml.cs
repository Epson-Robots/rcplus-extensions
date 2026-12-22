// -----------------------------------------------------------------------
// <copyright file="CommandHistoryControl.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using System.Windows.Controls;

namespace CommandPalette.ViewControls
{
    /// <summary>
    /// Interaction logic for CommandHistoryControl.xaml
    /// </summary>
    public partial class CommandHistoryControl : UserControl
    {
        private IEnumerable<CommandHistoryItem> _orgItemsSource = new List<CommandHistoryItem>();

        public CommandHistoryControl()
        {
            InitializeComponent();
        }

        public void SetItemsSource(IEnumerable<CommandHistoryItem> itemsSource)
        {
            _orgItemsSource = itemsSource;
            UpdateItemsSource();
        }

        private void UpdateItemsSource()
        {
            _listBox.Items.Clear();

            var listExclude = new List<string>();
            foreach (var ctl in _wrapPanelFilter.Children)
            {
                if (ctl is StatusFilterItemControl filterItem)
                {
                    if (!filterItem.IsChecked)
                    {
                        listExclude.Add(filterItem.StatusLabel);
                    }
                }
            }

            foreach (var item in _orgItemsSource.Where(item => !listExclude.Contains(item.Result)))
            {
                _listBox.Items.Add(new CommandHistoryItemControl() { DataContext = item });
            }
        }

        public void OnAddItem()
        {
            UpdateFilter();
            UpdateItemsSource();

            var idxLast = _listBox.Items.Count - 1;

            if (idxLast < 0)
            {
                return;
            }

            var itemLast = _listBox.Items[idxLast];
            _listBox.ScrollIntoView(itemLast);
            _listBox.SelectedIndex = idxLast;

            if (itemLast is CommandHistoryItemControl ctl)
            {
                ctl.RunAnimation();
            }
        }

        public void OnResetItems()
        {
            UpdateFilter();
            UpdateItemsSource();
        }

        public void UpdateFilter()
        {
            _txtBlockFilterTotalNum.Text = _orgItemsSource.Count() > 0 ? $"/ {_orgItemsSource.Count()}" : "";

            _wrapPanelFilter.Children.Clear();

            foreach (var group in _orgItemsSource.GroupBy(item => item.Result))
            {
                var ctrl = new StatusFilterItemControl();
                ctrl.SetData(group.Key, group.Count());
                ctrl.CheckChangedAction = () => UpdateItemsSource();
                _wrapPanelFilter.Children.Add(ctrl);
            }
        }
    }
}
