using System;
using System.IO;
using System.Media;
using System.Text;

namespace SeaBattleApp.Audio
{
    /// <summary>Управляет фоновой музыкой, звуками выстрелов и щелчками кнопок.</summary>
    public sealed class SoundService : IDisposable
    {
        private const string ClickFile = "short-click-of-a-computer-mouse.wav";
        private const string ExplosionFile = "strong-powerful-explosion-in-the-distance.wav";
        private const string SplashFile = "strong-splash-from-diving-man.wav";
        private static readonly string DirectoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", "audio");
        private readonly MusicPlaylist _playlist;
        private int _volume = -1;
        private Clip _explosion, _splash;
        private static Clip _click;
        private static int _clickVolume = -1;
        private static Clip _current; // Какой короткий эффект играет сейчас.

        /// <summary>Готовит звук для окна. Если musicEnabled выключен, будут слышны только кнопки.</summary>
        public SoundService(int volume, bool musicEnabled = true)
        {
            if (musicEnabled) _playlist = new MusicPlaylist(DirectoryPath);
            SetVolume(volume);
        }

        /// <summary>Применяет громкость к музыке и заново готовит короткие эффекты.</summary>
        public void SetVolume(int volume)
        {
            volume = Math.Max(0, Math.Min(100, volume)); // Не выходим за пределы ползунка.
            if (_volume == volume) return;
            _volume = volume;
            // Все формы используют один щелчок. Обновляем его только при смене громкости.
            if (_clickVolume != volume)
            {
                _click?.Dispose();
                _clickVolume = volume;
                _click = Load(ClickFile, volume, 160);
            }
            if (_playlist == null) return; // Для меню и настроек достаточно щелчка.
            _playlist.SetVolume(volume);
            _explosion?.Dispose();
            _splash?.Dispose();
            // Эффекты короче паузы между ходами, чтобы конец звука не мешал следующему ходу.
            _explosion = Load(ExplosionFile, volume, 920);
            _splash = Load(SplashFile, volume, 920);
        }

        /// <summary>Воспроизводит общий звук нажатия кнопки.</summary>
        public void PlayClick() => _click?.Play();

        /// <summary>Выбирает звук по результату выстрела.</summary>
        public void PlayShot(string result)
        {
            if (result == "miss") _splash?.Play(); // При промахе слышен всплеск.
            else if (result == "mine" || result == "hit" || result == "sunk") _explosion?.Play();
        }

        /// <summary>Останавливает всплеск или взрыв при перезапуске боя.</summary>
        public void StopShots()
        {
            _explosion?.Stop();
            _splash?.Stop();
        }

        /// <summary>Выключает музыку и освобождает звуки текущего окна.</summary>
        public void Dispose()
        {
            _playlist?.Dispose();
            _explosion?.Dispose();
            _splash?.Dispose();
            _explosion = _splash = null;
        }

        /// <summary>Освобождает общий звук кнопок при выходе из программы.</summary>
        public static void Shutdown()
        {
            _click?.Dispose();
            _click = null;
            _clickVolume = -1;
        }

        /// <summary>Читает начало WAV-файла, меняет громкость и плавно убавляет звук в конце.</summary>
        private static Clip Load(string name, int volume, int milliseconds)
        {
            if (volume == 0) return null; // При нулевой громкости звук не нужен.
            try
            {
                using (var reader = new BinaryReader(File.OpenRead(Path.Combine(DirectoryPath, name))))
                {
                    Stream file = reader.BaseStream;
                    // Проверяем подписи RIFF и WAVE, по которым узнаём WAV-файл.
                    if (reader.ReadUInt32() != 0x46464952) return null;
                    reader.ReadUInt32(); // Пропускаем общий размер файла.
                    if (reader.ReadUInt32() != 0x45564157) return null;
                    int channels = 0, rate = 0;
                    // В начале каждого блока идут 4 байта имени и 4 байта размера.
                    while (file.Position + 8 <= file.Length)
                    {
                        uint id = reader.ReadUInt32();
                        long size = reader.ReadUInt32();
                        // Если блок занимает нечётное число байтов, после него есть один байт отступа.
                        long next = file.Position + size + (size & 1);
                        if (file.Position + size > file.Length) return null;
                        // В блоке fmt хранятся формат записи, количество каналов и частота звука.
                        if (id == 0x20746d66)
                        {
                            if (size < 16 || reader.ReadUInt16() != 1) return null;
                            channels = reader.ReadUInt16();
                            rate = reader.ReadInt32();
                            file.Position += 6; // Пропускаем скорость потока и размер одного кадра.
                            // В игре используются 16-битные записи с одним или двумя каналами.
                            if (reader.ReadUInt16() != 16 || channels < 1 || channels > 2 || rate < 8000 || rate > 192000) return null;
                        }
                        // Блок data содержит сам звук. Читаем его, только если уже знаем формат.
                        else if (id == 0x61746164 && channels > 0)
                        {
                            // Оставляем только нужное число миллисекунд и не выходим за конец записи.
                            int frames = (int)Math.Min(size / (2 * channels), rate * milliseconds / 1000);
                            if (frames == 0) return null;
                            int bytes = frames * channels * 2; // На один канал приходится два байта.
                            byte[] pcm = reader.ReadBytes(bytes);
                            if (pcm.Length != bytes) return null;
                            int fade = Math.Min(frames / 5, rate / 8);
                            // Готовим короткий WAV в памяти. Первые 44 байта занимает заголовок.
                            using (var output = new MemoryStream(44 + bytes))
                            using (var writer = new BinaryWriter(output))
                            {
                                // Записываем заголовок с размером и форматом укороченной записи.
                                writer.Write(Encoding.ASCII.GetBytes("RIFF"));
                                writer.Write(36 + bytes);
                                writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
                                writer.Write(16);
                                writer.Write((short)1);
                                writer.Write((short)channels);
                                writer.Write(rate);
                                writer.Write(rate * channels * 2);
                                writer.Write((short)(channels * 2));
                                writer.Write((short)16);
                                writer.Write(Encoding.ASCII.GetBytes("data"));
                                writer.Write(bytes);
                                for (int i = 0; i < frames; i++)
                                {
                                    // В конце записи плавно уменьшаем громкость до нуля, чтобы не было щелчка.
                                    int gain = fade == 0 ? volume : volume * Math.Min(fade, frames - 1 - i) / fade;
                                    for (int c = 0; c < channels; c++)
                                        // Пересчитываем громкость каждого канала в процентах от исходной.
                                        writer.Write((short)(BitConverter.ToInt16(pcm, (i * channels + c) * 2) * gain / 100));
                                }
                                return new Clip(output.ToArray());
                            }
                        }
                        file.Position = next; // Переходим к следующему блоку WAV.
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                ex is InvalidOperationException || ex is ArgumentException || ex is TimeoutException)
            {
                System.Diagnostics.Trace.TraceWarning("Ошибка чтения {0}: {1}", name, ex.Message);
            }
            return null;
        }

        /// <summary>Хранит один короткий звук в памяти и умеет его воспроизводить.</summary>
        private sealed class Clip : IDisposable
        {
            private readonly MemoryStream _stream;
            private readonly SoundPlayer _player;

            /// <summary>Подготавливает проигрыватель, чтобы при нажатии не ждать чтения файла.</summary>
            public Clip(byte[] wave)
            {
                _stream = new MemoryStream(wave, false);
                _player = new SoundPlayer(_stream);
                _player.Load();
            }

            /// <summary>Прерывает предыдущий эффект и запускает текущий.</summary>
            public void Play()
            {
                try
                {
                    _current?.Stop(); // Эффекты не накладываются друг на друга.
                    _player.Play(); // Звук играет, а окно продолжает отвечать на клики.
                    _current = this;
                }
                catch (Exception ex) when (ex is InvalidOperationException || ex is IOException ||
                    ex is TimeoutException || ex is System.ComponentModel.Win32Exception)
                {
                    System.Diagnostics.Trace.TraceWarning("Звук недоступен: {0}", ex.Message);
                }
            }

            /// <summary>Останавливает звук, только если он сейчас играет.</summary>
            public void Stop()
            {
                if (_current != this) return;
                _current = null;
                _player.Stop();
            }

            /// <summary>Останавливает эффект и освобождает проигрыватель и память записи.</summary>
            public void Dispose()
            {
                Stop();
                _player.Dispose();
                _stream.Dispose();
            }
        }
    }
}
