// -----------------------------------------------------------------------
// <copyright file="ExCommands.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using CommandPalette.Model;
using CommandPalette.ViewWindows;
using Epson.RoboticsShared.ExtensionsAPI;
using System.Windows;

namespace CommandPalette.ViewMainPanel
{
    internal class ExCommands
    {
        public static ExCommands Instance { get; } = new ExCommands();

        public List<ExCommand> Commands { get; set; } = new List<ExCommand>();

        private ExCommands()
        {
            GetType().GetNestedTypes(System.Reflection.BindingFlags.NonPublic).Where(t => t.IsSubclassOf(typeof(ExCommand))).ToList().ForEach(t =>
            {
                if (Activator.CreateInstance(t) is ExCommand cmd)
                {
                    cmd.Name = t.Name;
                    Commands.Add(cmd);
                }
            });
        }

        public bool IsTargetCmdCat(string cmd)
        {
            if (cmd.StartsWith("CommandPalette_CMD"))
            {
                return true;
            }

            if (cmd.StartsWith("Extension_CMD") && !cmd.StartsWith("Extension_CMD_Jog"))
            {
                return true;
            }

            return false;
        }

        public ExCommand.Ret Run(string cmd, string description, Window owner)
        {
            var ret = new ExCommand.Ret();

            var historyItem = new CommandHistoryItem();

            if (!string.IsNullOrEmpty(description))
            {
                historyItem.Request = $"{description} ({cmd})";
            }
            else
            {
                historyItem.Request = cmd;
            }

            var rec = false;

            if (Commands.FirstOrDefault(c => c.IsMe(cmd)) is ExCommand ec)
            {
                ret = ec.Run(cmd, owner);
                rec = ec.IsRecCommandHistory;
            }
            else
            {
                ret.Error = true;
                ret.Result = "Failure";
                ret.Reply = "Unknown Command.";
            }

            historyItem.Result = ret.Result;
            historyItem.EndTime = DateTime.Now;

            if (CommandHistory.Instance.Rec && rec)
            {
                CommandHistory.Instance.AddItem(historyItem);
            }

            return ret;
        }

        class Extension_CMD_TaskStart : ExCommand
        {
            public override string Description => "Start SPEL program function.";

            public override Ret Run(string cmd, Window owner)
            {
                RCXCommon.RCXResult result = RCXCommon.RCXResult.Success;

                Application.Current.Dispatcher.Invoke(async () =>
                {
                    var func = "main";
                    var words = cmd.Split(" ");

                    if (words.Length >= 2)
                    {
                        func = words[1].Trim().Trim('"');
                    }

                    result = await GeneralManager.Instance.StartTask(func);
                });

                return new Ret(result != RCXCommon.RCXResult.Success , $"{result}", $"{result}");
            }
        }

        class Extension_CMD_TaskEnd : ExCommand
        {
            public override string Description => "End task.";

            public override Ret Run(string cmd, Window owner)
            {
                RCXCommon.RCXResult result = RCXCommon.RCXResult.Success;

                Application.Current.Dispatcher.Invoke(async () =>
                {
                    result = await GeneralManager.Instance.StopTask();
                });

                return new Ret(result != RCXCommon.RCXResult.Success, $"{result}", $"{result}");
            }
        }

        class Extension_CMD_SetJogSpeedLow : ExCommand
        {
            public override string Description => "Set jog speed low.";

            public override Ret Run(string cmd, Window owner)
            {
                GeneralManager.Instance.SetJogSpeed(false);

                return new Ret();
            }
        }

        class Extension_CMD_SetJogSpeedHigh : ExCommand
        {
            public override string Description => "Set jog speed high.";

            public override Ret Run(string cmd, Window owner)
            {
                GeneralManager.Instance.SetJogSpeed(true);

                return new Ret();
            }
        }

        class CommandPalette_CMD_ShowCommandHistoryWindow : ExCommand
        {
            public override string Description => "Show command history window.";

            public override Ret Run(string cmd, Window owner)
            {
                new CommandHistoryWindow() { Owner = owner }.ShowDialog();

                return new Ret();
            }
        }

        class CommandPalette_CMD_ShowCommandHistoryFileWindow : ExCommand
        {
            public override string Description => "Show command history file window.";

            public override Ret Run(string cmd, Window owner)
            {
                var dialog = new Microsoft.Win32.OpenFileDialog()
                {
                    FileName = "CommandHistory",
                    DefaultExt = ".txt",
                    Filter = "Text documents (.txt)|*.txt",
                };

                if (dialog.ShowDialog() != true)
                {
                    return new Ret();
                }

                new CommandHistoryWindow(dialog.FileName) { Owner = owner }.ShowDialog();

                return new Ret();
            }
        }

        class CommandPalette_CMD_ShowInstructionWindow : ExCommand
        {
            public override string Description => "Show instruction window.";

            public override Ret Run(string cmd, Window owner)
            {
                new InstructionWindow() { Owner = owner }.ShowDialog();

                return new Ret();
            }
        }

        class CommandPalette_CMD_ShowInstructionEditWindow : ExCommand
        {
            public override string Description => "Show instruction edit window.";

            public override Ret Run(string cmd, Window owner)
            {
                new InstructionEditWindow() { Owner = owner }.ShowDialog();

                return new Ret();
            }
        }

        class CommandPalette_CMD_ShowCommandSetEditWindow : ExCommand
        {
            public override string Description => "Show command set edit window.";

            public override Ret Run(string cmd, Window owner)
            {
                new PalEditWindow() { Owner = owner }.ShowDialog();

                return new Ret();
            }
        }

        class CommandPalette_CMD_ShowSettingsWindow : ExCommand
        {
            public override string Description => "Show settings window.";

            public override Ret Run(string cmd, Window owner)
            {
                new SettingsWindow() { Owner = owner }.ShowDialog();

                return new Ret();
            }
        }

        class CommandPalette_CMD_ShowEditFilesWindow : ExCommand
        {
            public override string Description => "Show edit files window.";

            public override Ret Run(string cmd, Window owner)
            {
                new EditFilesWindow() { Owner = owner }.ShowDialog();

                return new Ret();
            }
        }

        class CommandPalette_CMD_CommandHistoryRecStart : ExCommand
        {
            public override string Description => "Command history record start.";

            public override Ret Run(string cmd, Window owner)
            {
                GeneralManager.Instance.AddDataToCollect("CommandHistoryRecStart");
                CommandHistory.Instance.Rec = true;

                return new Ret();
            }
        }

        class CommandPalette_CMD_CommandHistoryRecEnd : ExCommand
        {
            public override string Description => "Command history record end.";

            public override Ret Run(string cmd, Window owner)
            {
                GeneralManager.Instance.AddDataToCollect("CommandHistoryRecEnd");
                CommandHistory.Instance.Rec = false;

                return new Ret();
            }
        }

        class CommandPalette_CMD_CommandHistoryClear : ExCommand
        {
            public override string Description => "Command history record clear.";

            public override bool IsRecCommandHistory => false;

            public override Ret Run(string cmd, Window owner)
            {
                GeneralManager.Instance.AddDataToCollect("CommandHistoryClear");
                CommandHistory.Instance.Items.Clear();

                return new Ret();
            }
        }

        class CommandPalette_CMD_CommandHistorySave : ExCommand
        {
            public override string Description => "Save Command history file.";

            public override Ret Run(string cmd, Window owner)
            {
                GeneralManager.Instance.AddDataToCollect("CommandHistorySave");

                var dialog = new Microsoft.Win32.SaveFileDialog()
                {
                    FileName = "CommandHistory_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"),
                    DefaultExt = ".txt",
                    Filter = "Text documents (.txt)|*.txt",
                };

                if (dialog.ShowDialog() != true)
                {
                    return new Ret();
                }

                CommandHistory.Instance.SaveCommandHistoryToFile(dialog.FileName);

                return new Ret();
            }
        }
    }
}
