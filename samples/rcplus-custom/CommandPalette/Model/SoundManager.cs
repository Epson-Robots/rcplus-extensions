// -----------------------------------------------------------------------
// <copyright file="SoundManager.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using System.Media;

namespace CommandPalette.Model
{
    /// <summary>
    /// Sound manager.
    /// </summary>
    class SoundManager
    {
        /// <summary>
        /// Singleton instance.
        /// </summary>
        public static SoundManager Instance { get; } = new SoundManager();

        private SoundManager()
        {
        }

        /// <summary>
        /// Play sound.
        /// </summary>
        /// <param name="positive">true : Positive sound. / false : Negative sound.</param>
        /// <returns>Task.</returns>
        public Task Play(bool positive = true)
        {
            return Task.Run(() =>
            {
                var player = new SoundPlayer(positive ? Properties.Resources.sound_positive : Properties.Resources.sound_negative);
                player.Play();
            });
        }
    }
}
