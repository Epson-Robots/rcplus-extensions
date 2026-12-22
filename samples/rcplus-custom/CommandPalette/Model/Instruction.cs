// -----------------------------------------------------------------------
// <copyright file="Instruction.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace CommandPalette.Model
{
    /// <summary>
    /// Instruction.
    /// </summary>
    public class Instruction
    {
        /// <summary>
        /// Instruction name.
        /// </summary>
        public string Name { get; set; } = "";

        /// <summary>
        /// Instruction text.
        /// </summary>
        public string InstructionText { get; set; } = "";

        /// <summary>
        /// Constructor.
        /// </summary>
        public Instruction() { }

        /// <summary>
        /// Copy constructor.
        /// </summary>
        /// <param name="src">Source instance.</param>
        public Instruction(Instruction src)
        {
            CopyToMe(src);
        }

        /// <summary>
        /// Copy to me.
        /// </summary>
        /// <param name="src">Source instance.</param>
        public void CopyToMe(Instruction src)
        {
            Name = src.Name;
            InstructionText = src.InstructionText;
        }
    }
}
