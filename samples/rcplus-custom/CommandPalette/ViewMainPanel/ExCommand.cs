// -----------------------------------------------------------------------
// <copyright file="ExCommand.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using System.Windows;

namespace CommandPalette.ViewMainPanel
{
    public class ExCommand
    {
        public string Name { get; set; } = "";

        public virtual string Description => "";

        public virtual bool IsRecCommandHistory => true;

        public class Ret
        {
            public bool Error { get; set; }

            public string Result { get; set; }

            public string Reply { get; set; }

            public Ret()
            {
                Error = false;
                Result = "Success";
                Reply = "Done";
            }

            public Ret(bool error, string result, string reply)
            {
                Error = error;
                Result = result;
                Reply = reply;
            }
        }

        public bool IsMe(string cmd)
        {
            return Name == cmd.Split(" ")[0];
        }

        public virtual Ret Run(string cmd, Window owner)
        {
            return new Ret(false, "", "");
        }
    }
}
