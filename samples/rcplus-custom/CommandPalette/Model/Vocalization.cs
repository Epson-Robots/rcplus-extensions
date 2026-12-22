// -----------------------------------------------------------------------
// <copyright file="Vocalization.cs" company="Seiko Epson Corporation">
// Copyright (C) Seiko Epson Corporation 2026, All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using Windows.Foundation;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Media.SpeechSynthesis;

namespace CommandPalette.Model
{
    /// <summary>
    /// Vocalization.
    /// </summary>
    internal class Vocalization
    {
        public static Vocalization Instance { get; } = new Vocalization();

        public Action<string>? VocalizeAction { get; set; }

        public Func<int>? GetConfRate { get; set; }

        public Func<int>? GetConfVolume { get; set; }

        public class VoiceInfo
        {
            public string Name { get; set; } = "";

            public string Culture { get; set; } = "";

            public string Gender { get; set; } = "";

            public string DispStr => $"{Name}: {Gender}";
        }

        private SpeechSynthesizer? _synthesizer;
        private MediaPlayer? _player;

        private bool Init()
        {
            if (_synthesizer == null)
            {
                try
                {
                    _synthesizer = new SpeechSynthesizer();
                }
                catch (Exception)
                {
                }
            }
            if (_synthesizer == null) return false;

            if (_player == null)
            {
                try
                {
                    _player = new MediaPlayer();
                }
                catch (Exception)
                {
                }
            }
            if (_player == null) return false;

            return true;
        }

        /// <summary>
        /// Vocalize.
        /// </summary>
        /// <param name="text">Spoken text.</param>
        /// <param name="sync">Whether to wait for the audio playback to finish.</param>
        /// <returns>Task.</returns>
        public async Task Vocalize(string text, bool sync)
        {
            if (!Init())
            {
                return;
            }

            if (_synthesizer == null) return;
            if (_player == null) return;

            var st = GeneralManager.Instance.Conf.Set;

            if (!string.IsNullOrEmpty(st.SpeechVoiceName))
            {
                foreach (var voice in SpeechSynthesizer.AllVoices)
                {
                    if (voice.DisplayName == st.SpeechVoiceName)
                    {
                        _synthesizer.Voice = voice;
                        break;
                    }
                }
            }
            else
            {
                foreach (var voice in SpeechSynthesizer.AllVoices)
                {
                    if (voice.Language == st.SpeechVoiceCulture)
                    {
                        _synthesizer.Voice = voice;
                        break;
                    }
                }
            }

            _player.Pause();

            VocalizeAction?.Invoke(text);

            if (GetConfRate != null)
            {
                var confRate = (double)GetConfRate(); // -10 to +10
                var rate = 1.0; // 0.5 to 6.0

                if (confRate < 0)
                {
                    rate = 1.0 + 0.5 * confRate / 10.0;
                }
                else
                {
                    rate = 1.0 + 5.0 * confRate / 10.0;
                }

                _synthesizer.Options.SpeakingRate = rate;
            }

            if (GetConfVolume != null)
            {
                _synthesizer.Options.AudioVolume = (double)GetConfVolume() / 100.0;
            }

            CancellationToken cancellationToken = default;
            var tcs = new TaskCompletionSource<int>();

            TypedEventHandler<MediaPlayer, object> onEnded = (s, e) => tcs.TrySetResult(0);
            TypedEventHandler<MediaPlayer, MediaPlayerFailedEventArgs> onFailed = (s, e) => tcs.TrySetResult(0);

            _player.MediaEnded += onEnded;
            _player.MediaFailed += onFailed;

            try
            {
                var stream = await _synthesizer.SynthesizeTextToStreamAsync(text);
                _player.Source = MediaSource.CreateFromStream(stream, stream.ContentType);

                using var reg = cancellationToken.Register(() => tcs.TrySetCanceled());

                var openTimeout = Task.Delay(2000, cancellationToken);
                while (_player.PlaybackSession.NaturalDuration == TimeSpan.Zero && !tcs.Task.IsCompleted && !openTimeout.IsCompleted)
                {
                    await Task.Delay(50, cancellationToken);
                }

                var duration = _player.PlaybackSession.NaturalDuration;
                var timeoutDuration = duration > TimeSpan.Zero
                    ? duration.Add(TimeSpan.FromSeconds(1))
                    : TimeSpan.FromSeconds(2);

                _player.Play();

                if (sync)
                {
                    var completedTask = await Task.WhenAny(tcs.Task, Task.Delay(timeoutDuration, cancellationToken));

                    if (completedTask != tcs.Task)
                    {
                        _player.Pause();
                    }
                }
            }
            finally
            {
                _player.MediaEnded -= onEnded;
                _player.MediaFailed -= onFailed;
            }
        }

        /// <summary>
        /// Pause speaking.
        /// </summary>
        public void Pause()
        {
            _player?.Pause();
        }

        /// <summary>
        /// Get voice culture list.
        /// </summary>
        /// <returns>Culture list.</returns>
        public List<string> GetVoiceCultureList()
        {
            var list = new List<string>();
            list.AddRange(SpeechSynthesizer.AllVoices.Select(v => v.Language).Distinct().ToList());
            return list;
        }

        /// <summary>
        /// Get voice list.
        /// </summary>
        /// <returns>Voice list.</returns>
        public List<VoiceInfo> GetVoiceList()
        {
            var list = new List<VoiceInfo>();

            foreach (var iv in SpeechSynthesizer.AllVoices)
            {
                list.Add(new VoiceInfo()
                {
                    Name = iv.DisplayName,
                    Culture = iv.Language,
                    Gender = $"{iv.Gender}",
                });
            }

            return list;
        }
    }
}
