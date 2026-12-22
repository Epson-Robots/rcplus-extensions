using System.IO;
using System.Text.Json;
using System.Windows;

namespace CommandPalette.Model
{
    /// <summary>
    /// Command Palette configuration.
    /// </summary>
    public class CommandPaletteConf
    {
        /// <summary>
        /// Command Palette settings.
        /// </summary>
        public class Settings
        {
            // ********************
            // Basic

            public string SetName { get; set; } = "Sample";

            public string SetDescription { get; set; } = "Sample";

            // ********************
            // Launch

            public bool InitialLaunchMethodIsDialog { get; set; }

            public bool ConnectControllerAtLaunch { get; set; }

            public bool CommandHistoryRecStartAtLaunch { get; set; }

            // ********************
            // Docking Settings

            public bool DockingMaximumWidthLimit { get; set; }

            public int DockingMaximumWidth { get; set; } = 600;

            public bool DockingShowInstruction { get; set; } = true;

            public bool DockingShowCommandHistory { get; set; } = true;

            // ********************
            // Dialog Settings

            public bool DialogMaximized { get; set; }

            public bool DialogSizeVariable { get; set; }

            public int DialogSizeWidth { get; set; } = 600;

            public int DialogSizeHeight { get; set; } = 700;

            // ********************
            // Editing

            public bool SuppressEditing { get; set; }

            // ********************
            // Main Panel

            public string MainPanelBgColor { get; set; } = "White";

            public bool MainPanelBtnClickSound { get; set; }

            // ********************
            // Display Area

            public string DisplayAreaFont { get; set; } = "Arial";

            public int DisplayAreaFontSize { get; set; } = 11;

            public string DisplayAreaBgColor { get; set; } = "White";

            public string DisplayAreaFgColor { get; set; } = "Black";

            // ********************
            // Command Button

            public string CommandBtnFont { get; set; } = "Arial";

            public int CommandBtnFontSize { get; set; } = 11;

            // ********************
            // Speech

            public bool IsSpeechEnabled { get; set; } = true;

            public string SpeechVoiceCulture { get; set; } = "en-us";

            public string SpeechVoiceName { get; set; } = "";

            public string SpeechRunWord { get; set; } = "";

            public string SpeechErrorOccurredWord { get; set; } = "";

            // ********************
            // Palette Set

            public List<PalSet> PalSets { get; set; } = new List<PalSet>();

            // ********************
            // Instruction

            public string InstructionFont { get; set; } = "Arial";

            public List<Instruction> Instructions { get; set; } = new List<Instruction>();

            public void CopyToMe(Settings st)
            {
                InitialLaunchMethodIsDialog = st.InitialLaunchMethodIsDialog;
                ConnectControllerAtLaunch = st.ConnectControllerAtLaunch;
                CommandHistoryRecStartAtLaunch = st.CommandHistoryRecStartAtLaunch;
                DockingMaximumWidthLimit = st.DockingMaximumWidthLimit;
                DockingMaximumWidth = st.DockingMaximumWidth;
                DockingShowInstruction = st.DockingShowInstruction;
                DockingShowCommandHistory = st.DockingShowCommandHistory;
                DialogMaximized = st.DialogMaximized;
                DialogSizeVariable = st.DialogSizeVariable;
                DialogSizeWidth = st.DialogSizeWidth;
                DialogSizeHeight = st.DialogSizeHeight;
                DisplayAreaFont = st.DisplayAreaFont;
                DisplayAreaFontSize = st.DisplayAreaFontSize;
                CommandBtnFont = st.CommandBtnFont;
                CommandBtnFontSize = st.CommandBtnFontSize;
                MainPanelBtnClickSound = st.MainPanelBtnClickSound;
                SuppressEditing = st.SuppressEditing;
                MainPanelBgColor = st.MainPanelBgColor;
                DisplayAreaBgColor = st.DisplayAreaBgColor;
                DisplayAreaFgColor = st.DisplayAreaFgColor;
                IsSpeechEnabled = st.IsSpeechEnabled;
                SpeechVoiceCulture = st.SpeechVoiceCulture;
                SpeechVoiceName = st.SpeechVoiceName;
                SpeechRunWord = st.SpeechRunWord;
                SpeechErrorOccurredWord = st.SpeechErrorOccurredWord;
                InstructionFont = st.InstructionFont;
                SetName = st.SetName;
                SetDescription = st.SetDescription;

                Instructions.Clear();
                st.Instructions.ForEach(i => Instructions.Add(i));

                PalSets.Clear();
                st.PalSets.ForEach(ps => PalSets.Add(new PalSet(ps)));
            }

            public string GetCollectDatTxt()
            {
                var ret = "Settings";

                Action<string, string> addItem = (n, v) =>
                {
                    ret += $"/{n}:{v}";
                };

                addItem("InitDlg", $"{InitialLaunchMethodIsDialog}");
                addItem("ShowInst", $"{DockingShowInstruction}");
                addItem("ShowHist", $"{DockingShowCommandHistory}");
                addItem("BtnN", string.Join("-", PalSets.Select(ps => ps.PalItems.Count(pi => !string.IsNullOrEmpty(pi.Command)))));
                addItem("InstN", $"{Instructions.Count}");
                addItem("Speech", $"{IsSpeechEnabled}");

                return ret;
            }
        }

        /// <summary>
        /// Command Palette settings.
        /// </summary>
        public Settings Set => _settings;

        private Settings _settings = new Settings();

        /// <summary>
        /// Constructor.
        /// </summary>
        public CommandPaletteConf()
        {
        }

        /// <summary>
        /// Parameterized constructor.
        /// </summary>
        /// <param name="settings">Settings instance.</param>
        public CommandPaletteConf(Settings settings)
        {
            _settings = settings;
        }

        /// <summary>
        /// Creates a settings instance from a JSON string.
        /// </summary>
        /// <param name="json">JSON string.</param>
        /// <returns>Settings instance.</returns>
        public static Settings CreateSettingsFromJson(string json)
        {
            var settings = new Settings();

            try
            {
                settings = JsonSerializer.Deserialize<Settings>(json)!;
            }
            catch (JsonException)
            {
            }

            return settings;
        }

        /// <summary>
        /// Get default settings.
        /// </summary>
        /// <returns>Default settings.</returns>
        public static Settings GetDefaultSettings()
        {
            var settings = new Settings();

            var resourceUri = new Uri($"pack://application:,,,/{Main.CommonId};component/Resources/CommandPaletteConfDef.txt");
            var streamInfo = Application.GetResourceStream(resourceUri);

            using (var reader = new StreamReader(streamInfo.Stream))
            {
                settings = CreateSettingsFromJson(reader.ReadToEnd());
            }

            return settings;
        }

        /// <summary>
        /// Load default settings.
        /// </summary>
        public void LoadDefault()
        {
            _settings = GetDefaultSettings();
        }

        /// <summary>
        /// Create settings JSON string.
        /// </summary>
        /// <returns>JSON string.</returns>
        public string CreateSettingsJson()
        {
            var json = "";

            try
            {
                json = JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (JsonException)
            {
            }

            return json;
        }

        /// <summary>
        /// Save settings to a file.
        /// </summary>
        /// <param name="filepath">File path.</param>
        public void SaveSettingsToFile(string filepath)
        {
            var json = CreateSettingsJson();
            System.IO.File.WriteAllText(filepath, json);
        }

        /// <summary>
        /// Load settings from a file.
        /// </summary>
        /// <param name="filepath">File path.</param>
        public void LoadSettingsFromFile(string filepath)
        {
            _settings = CreateSettingsFromJson(System.IO.File.ReadAllText(filepath));
        }
    }
}
