// -----------------------------------------------------------------------
// <copyright file="GeneralConf.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Common;
using CommandPalette.Properties;
using Epson.RoboticsShared.ExtensionsAPI;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace CommandPalette.Model
{
    /// <summary>
    /// General configuration.
    /// </summary>
    public class GeneralConf
    {
        /// <summary>
        /// Application settings.
        /// </summary>
        public class AppSettings
        {
            // ********************
            // Edit Files

            public string CommandPaletteSetFilesFolder { get; set; } = "";

            // ********************
            // Speech

            public bool SpeechOutputRequest { get; set; }

            public bool SpeechOutputReply { get; set; }

            public int SpeechOutRate { get; set; }

            public int SpeechOutVolume { get; set; } = 100;

            // ****************************************
            // Export/Import Target

            public CommandPaletteConf.Settings CommandPaletteConfSettings { get; set; } = new CommandPaletteConf.Settings();
        }

        /// <summary>
        /// Application settings.
        /// </summary>
        public AppSettings AppSet => _appSettings;

        /// <summary>
        /// Command Palette settings.
        /// </summary>
        public CommandPaletteConf.Settings Set => _appSettings.CommandPaletteConfSettings;

        /// <summary>
        /// Palette sets.
        /// </summary>
        public List<PalSet> PalSets { get; } = new List<PalSet>();

        private IRCXConfiguration? _configuration;
        private AppSettings _appSettings = new AppSettings();

        /// <summary>
        /// Constructor.
        /// </summary>
        public GeneralConf()
        {
            _configuration = Main.Settings;

            for (var i = 0; i < CommonDef.NumSet; i++)
            {
                var dstSet = new PalSet();
                dstSet.No = i;

                for (var row = 0; row < CommonDef.NumRow; row++)
                {
                    for (var col = 0; col < CommonDef.NumCol; col++)
                    {
                        var dstItem = new PalItem();
                        dstItem.LocateRow = row;
                        dstItem.LocateCol = col;

                        dstSet.PalItems.Add(dstItem);
                    }
                }

                PalSets.Add(dstSet);
            }

            _appSettings.CommandPaletteConfSettings = CommandPaletteConf.GetDefaultSettings();
            LoadAppSettingsFromRCXConfiguration();
            SetPalSetsFromSettingData();
        }

        /// <summary>
        /// Load application settings from RCXConfiguration.
        /// </summary>
        public void LoadAppSettingsFromRCXConfiguration()
        {
            if (_configuration == null) return;

            var buf = _configuration.Read();
            if (buf == null) return;
            if (buf.Length <= 0) return;

            try
            {
                _appSettings = JsonSerializer.Deserialize<AppSettings>(System.Text.Encoding.UTF8.GetString(buf))!;
            }
            catch (JsonException)
            {
            }
        }

        /// <summary>
        /// Save application settings to RCXConfiguration.
        /// </summary>
        public void SaveAppSettingsToRCXConfiguration()
        {
            if (_configuration == null) return;

            try
            {
                var json = JsonSerializer.Serialize(_appSettings, new JsonSerializerOptions { WriteIndented = true });
                _configuration.Write(System.Text.Encoding.UTF8.GetBytes(json));
            }
            catch (JsonException)
            {
            }
        }

        /// <summary>
        /// Set Command Palette settings.
        /// </summary>
        /// <param name="settings">Command Palette settings.</param>
        public void SetCommandPaletteConfSettings(CommandPaletteConf.Settings settings)
        {
            _appSettings.CommandPaletteConfSettings = settings;
        }

        /// <summary>
        /// Set Palette sets from settings data.
        /// </summary>
        public void SetPalSetsFromSettingData()
        {
            var palSets = PalSets;

            for (var i = 0; i < CommonDef.NumSet; i++)
            {
                var dstSet = palSets.FirstOrDefault(s => s.No == i);
                if (dstSet == null) continue;
                dstSet.Clear();

                var srcSet = _appSettings.CommandPaletteConfSettings.PalSets.FirstOrDefault(s => s.No == i);

                if (srcSet != null)
                {
                    dstSet.Description = srcSet.Description;
                }

                for (var row = 0; row < CommonDef.NumRow; row++)
                {
                    for (var col = 0; col < CommonDef.NumCol; col++)
                    {
                        var dstItem = dstSet.PalItems.FirstOrDefault(item => item.LocateRow == row && item.LocateCol == col);
                        if (dstItem == null) continue;
                        dstItem.Clear();

                        if (srcSet != null)
                        {
                            var srcItem = srcSet.PalItems.FirstOrDefault(item => item.LocateRow == row && item.LocateCol == col);

                            if (srcItem != null)
                            {
                                dstItem.CopyToMe(srcItem);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Set Palette sets to settings data.
        /// </summary>
        public void SetPalSetsToSettingData()
        {
            _appSettings.CommandPaletteConfSettings.PalSets.Clear();

            foreach (var palSet in PalSets)
            {
                _appSettings.CommandPaletteConfSettings.PalSets.Add(new PalSet(palSet));
            }
        }
    }
}
