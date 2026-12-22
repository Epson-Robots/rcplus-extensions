// -----------------------------------------------------------------------
// <copyright file="MainMenuItem.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using System.ComponentModel.Composition;
using CommandPalette.DockingWindow;
using CommandPalette.Model;
using CommandPalette.ViewMainPanel;
using Epson.RoboticsShared.ExtensionsAPI;
using static CommandPalette.Constants;

namespace CommandPalette
{
    /// <summary>
    /// Extension : Menu Item
    /// </summary>
    [Export(typeof(IRCXMainMenuItemProvider))]
    public partial class MainMenuItem : IRCXMainMenuItemProvider
    {
        /// <inheritdoc />
        public string Id => Main.CommonId;

        /// <inheritdoc />
        public string MenuItemId => $"{Id}.MainMenuItem";

        /// <inheritdoc />
        public IRCXMainMenuItemProvider.MenuItem MainMenuRootItem
        {
            get
            {
                return new IRCXMainMenuItemProvider.MenuItem
                {
                    Caption = new RCXCaption(Main.CommonId, Caption.ExtensionName),
                    Icon = Main.CommonIcon,
                    CommandName = "Main",
                    ToolTip = new RCXCaption(Main.CommonId, Caption.ExtensionName),
                };
            }
        }

        /// <inheritdoc />
        public IRCXMainMenuItemProvider.TopLevelMenu TopLevel => IRCXMainMenuItemProvider.TopLevelMenu.Default;


        /// <inheritdoc />
        public async Task ExecuteMainMenuItemCommandAsync(
            string commandName,
            bool fromToolBar
        )
        {
            // (Code here)
            var st = GeneralManager.Instance.Conf.Set;

            if (st.InitialLaunchMethodIsDialog)
            {
                ViewManager.Instance.ToDialog();
            }
            else
            {
                await DockingWindowContentViewModel.Show();
            }

            if (st.ConnectControllerAtLaunch)
            {
                await GeneralManager.Instance.ConnectController();
            }
        }


    }
}
