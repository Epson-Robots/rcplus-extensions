// -----------------------------------------------------------------------
// <copyright file="ViewManager.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.DockingWindow;
using CommandPalette.Model;
using Epson.RoboticsShared.ExtensionsAPI;
using System.Windows;

namespace CommandPalette.ViewMainPanel
{
    internal class ViewManager
    {
        public static ViewManager Instance { get; } = new ViewManager();

        public IRCXUserControlViewModel? DockingViewModel { get; set; }

        private ViewManager()
        {
        }

        public void ToDocking()
        {
            MainPanelWindow.StaticClose();
            MainPanelCradle.Instance._contentPresenter.Content = MainPanel.CreateInstance();
        }

        public Window? GetActiveWindow()
        {
            return Application.Current.Windows.OfType<Window>().SingleOrDefault(w => w.IsActive);
        }

        public void ToDialog()
        {
            GeneralManager.Instance.AddDataToCollect("ShowCommandPaletteDlg");

            if (DockingViewModel != null)
            {
                GeneralManager.Instance.CloseDockingWindow(DockingViewModel);
            }

            MainPanelCradle.Instance._contentPresenter.Content = null;
            MainPanelWindow.StaticShow(GetActiveWindow());
        }

        public async Task SwitchDockDlg()
        {
            GeneralManager.Instance.AddDataToCollect("SwitchDsp");

            if (MainPanelCradle.Instance._contentPresenter.Content == null)
            {
                ToDocking();
                await DockingWindowContentViewModel.Show();
            }
            else
            {
                ToDialog();
            }
        }

        public void UpdateForConf()
        {
            MainPanel.Instance?.PSetChanged();
            MainPanel.Instance?.UpdateForConf();
            MainPanelCradle.Instance?.UpdateForConf();
            MainPanelWindow.UpdateForConfStatic();
        }
    }
}
