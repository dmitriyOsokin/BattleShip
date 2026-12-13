using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Media;

namespace SeaBattleApp.Audio
{
    /// <summary>Проигрывает музыку по очереди, пока открыто игровое поле.</summary>
    internal sealed class MusicPlaylist : IDisposable
    {
        // Порядок файлов здесь задаёт порядок песен в игре.
        private static readonly string[] Tracks =
        {
            "QuietBay.mp3",                               // Тихая бухта
            "Lighthouse.mp3",                             // Свет маяка
            "Klaus Badelt - Fog Bound (hitmos.fm).mp3"   // Прежняя тема
        };

        private readonly string _folder;
        private MediaPlayer _player;
        private int _nextIndex;
        private int _attemptsLeft;
        private double _volume;
        private bool _disposed;

        /// <summary>Запоминает папку с музыкой. Воспроизведение начнётся при установке громкости.</summary>
        public MusicPlaylist(string folder)
        {
            _folder = folder;
        }

        /// <summary>Меняет громкость фона без перезапуска текущей мелодии.</summary>
        public void SetVolume(int percent)
        {
            if (_disposed) return;
            // Проигрыватель принимает числа от 0 до 1. Делаем фон тише игровых эффектов.
            _volume = Math.Max(0, Math.Min(100, percent)) / 100.0 * 0.55;
            if (_player != null)
            {
                _player.Volume = _volume;
                if (_volume == 0) _player.Pause();
                else _player.Play();
            }
            else if (_volume > 0)
            {
                _attemptsLeft = Tracks.Length;
                PlayNext();
            }
        }

        /// <summary>Ищет следующий доступный файл. Если вся музыка пропала, игра продолжится в тишине.</summary>
        private void PlayNext()
        {
            CloseTrack();
            while (!_disposed && _volume > 0 && _attemptsLeft > 0)
            {
                // Проверяем каждый файл один раз, чтобы не зациклиться на повреждённых MP3.
                _attemptsLeft--;
                string path = Path.Combine(_folder, Tracks[_nextIndex]);
                _nextIndex = (_nextIndex + 1) % Tracks.Length; // После последней песни снова идёт первая.
                if (!File.Exists(path)) continue;

                try
                {
                    _player = new MediaPlayer();
                    _player.Volume = _volume;
                    _player.MediaEnded += TrackEnded;
                    _player.MediaFailed += TrackFailed;
                    _player.Open(new Uri(path));
                    _player.Play();
                    return;
                }
                catch (Exception ex) when (ex is IOException || ex is InvalidOperationException ||
                    ex is NotSupportedException || ex is UnauthorizedAccessException ||
                    ex is System.Runtime.InteropServices.COMException)
                {
                    Trace.TraceWarning("Не удалось открыть музыку. {0}", ex.Message);
                    CloseTrack();
                }
            }
        }

        /// <summary>После успешного воспроизведения снова разрешает проверить весь список.</summary>
        private void TrackEnded(object sender, EventArgs e)
        {
            if (sender != _player) return;
            _attemptsLeft = Tracks.Length;
            PlayNext();
        }

        /// <summary>Пропускает трек, если проигрыватель нашёл ошибку в файле.</summary>
        private void TrackFailed(object sender, System.Windows.Media.ExceptionEventArgs e)
        {
            if (sender != _player) return;
            Trace.TraceWarning("Ошибка воспроизведения музыки. {0}", e.ErrorException.Message);
            PlayNext();
        }

        /// <summary>Отключает обработчики и закрывает файл перед сменой песни.</summary>
        private void CloseTrack()
        {
            if (_player == null) return;
            _player.MediaEnded -= TrackEnded;
            _player.MediaFailed -= TrackFailed;
            _player.Close();
            _player = null;
        }

        /// <summary>Останавливает музыку при выходе из игрового окна.</summary>
        public void Dispose()
        {
            _disposed = true;
            CloseTrack();
        }
    }
}
