// -----------------------------------------------------------------------
// <copyright file="CommandHistoryItem.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using System.Collections.ObjectModel;
using System.Reactive.Linq;
using System.Text;
using System.Windows;

namespace CommandPalette.Model
{
    /// <summary>
    /// Command History item.
    /// </summary>
    public class CommandHistoryItem
    {
        public DateTime StartTime { get; set; } = DateTime.Now;

        public string StartTimeTxt => StartTime.ToString("yyyy/MM/dd HH:mm:ss");

        public DateTime EndTime { get; set; } = DateTime.Now;

        public string EndTimeTxt => EndTime.ToString("yyyy/MM/dd HH:mm:ss");

        public string BtnInfo { get; set; } = "0 0 0";

        public string Request { get; set; } = "";

        public string Result { get; set; } = "";

        public string Reply { get; set; } = "";

        public Visibility ReplyVisibility => string.IsNullOrEmpty(Reply.Trim()) ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>
    /// Command History.
    /// </summary>
    internal class CommandHistory
    {
        /// <summary>
        /// Singleton instance.
        /// </summary>
        public static CommandHistory Instance { get; } = new CommandHistory();

        /// <summary>
        /// Recording state changed Action.
        /// </summary>
        public Action? RecChangedAction { get; set; }

        /// <summary>
        /// Recording state.
        /// </summary>
        public bool Rec
        {
            get => _rec;
            set
            {
                _rec = value;
                RecChangedAction?.Invoke();
            }
        }

        /// <summary>
        /// Command History items.
        /// </summary>
        public ObservableCollection<CommandHistoryItem> Items { get; } = new ObservableCollection<CommandHistoryItem>();

        private const int _ITEM_MAX_COUNT = 200;
        private bool _rec = false;

        private class TxtWriter
        {
            private StringBuilder _sb = new StringBuilder();

            public void Write(string text)
            {
                _sb.Append(text);
            }

            public void WriteLine(string text)
            {
                _sb.Append(text + "\n");
            }

            public string GetTxt()
            {
                return _sb.ToString();
            }
        }

        private CommandHistory()
        {
        }

        /// <summary>
        /// Add item.
        /// </summary>
        /// <param name="item">Command History item.</param>
        public void AddItem(CommandHistoryItem item)
        {
            if (Items.Count >= _ITEM_MAX_COUNT)
            {
                return;
            }

            Items.Add(item);
        }

        /// <summary>
        /// Create Command History text.
        /// </summary>
        /// <returns>Command History text.</returns>
        public string CreateHistoryTxt()
        {
            var tw = new TxtWriter();

            foreach(var item in Items)
            {
                tw.WriteLine("---");
                tw.WriteLine(item.StartTimeTxt);
                tw.WriteLine(item.EndTimeTxt);
                tw.WriteLine(item.BtnInfo);
                tw.WriteLine(item.Request);
                tw.WriteLine(item.Result);
                tw.WriteLine(item.Reply);
            }

            return tw.GetTxt();
        }

        private DateTime TxtToDateTime(string text)
        {
            var ret = DateTime.Now;
            DateTime.TryParse(text, out ret);
            return ret;
        }

        /// <summary>
        /// Load Command History from a text file.
        /// </summary>
        /// <param name="filepath">File path.</param>
        /// <returns>Command History items list.</returns>
        public List<CommandHistoryItem> LoadHistoryTxt(string filepath)
        {
            var list = new List<CommandHistoryItem>();

            try
            {
                var blocks = new List<List<string>>();

                foreach (string line in System.IO.File.ReadLines(filepath))
                {
                    if (line == "---")
                    {
                        blocks.Add(new List<string>());
                    }
                    else
                    {
                        if (blocks.Count > 0)
                        {
                            blocks.Last().Add(line);
                        }
                    }
                }

                foreach (var block in blocks)
                {
                    var item = new CommandHistoryItem();
                    item.StartTime = TxtToDateTime(block[0]);
                    item.EndTime = TxtToDateTime(block[1]);
                    item.BtnInfo = block[2];
                    item.Request = block[3];
                    item.Result = block[4];

                    var reply = "";
                    var idxStart = 5;

                    for (var i = idxStart; i < block.Count; i++)
                    {
                        if (i > idxStart)
                        {
                            reply += "\r\n";
                        }

                        reply += block[i];
                    }

                    item.Reply = reply;

                    list.Add(item);
                }
            }
            catch
            {
            }

            return list;
        }

        /// <summary>
        /// Save Command History to a text file.
        /// </summary>
        /// <param name="filepath">File path.</param>
        public void SaveCommandHistoryToFile(string filepath)
        {
            System.IO.File.WriteAllText(filepath, CreateHistoryTxt());
        }
    }
}
