using System;
using System.ComponentModel;
using System.Windows.Forms;
using SeaBattleApp.Audio;

namespace SeaBattleApp
{
    /// <summary>Главное меню. Хранит выбранные настройки до выхода из игры.</summary>
    public partial class Form1 : Form
    {
        /// <summary>Длина стороны квадратного поля.</summary>
        public static int BoardSizeSetting = 12;

        /// <summary>Включены ли мины. По умолчанию играем без них.</summary>
        public static bool UseMinesSetting = false;

        /// <summary>Сложность бота. Значение 0 — легко, 1 — средне, 2 — сложно.</summary>
        public static int BotDifficultySetting = 1;

        /// <summary>Общая громкость в процентах.</summary>
        public static int VolumeSetting = 50;
        private SoundService _sound;

        /// <summary>Создаёт меню по разметке из Form1.Designer.cs.</summary>
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>Подключает оформление, звук и действия кнопок перед первым показом меню.</summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // В конструкторе Visual Studio достаточно самой разметки формы.
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || _sound != null) return;
            SeaBattleApp.UI.ButtonSkin.Attach(this);
            _sound = new SoundService(VolumeSetting, false); // В меню слышны только щелчки.
            btnPlay.Click += Play; // Клик по кнопке вызовет метод Play.
            btnSettings.Click += OpenSettings;
            btnExit.Click += (s, args) => { _sound.PlayClick(); Close(); };
            ShowSettings();
        }

        /// <summary>Открывает игровое окно и возвращает меню после его закрытия.</summary>
        private void Play(object sender, EventArgs e)
        {
            _sound.PlayClick();
            // После закрытия игрового окна блок using освободит его ресурсы.
            using (var game = new Form4())
            {
                Hide(); // Прячем меню, чтобы оно не мешало игре.
                try { game.ShowDialog(); } // Ждём закрытия игрового окна.
                // Возвращаем меню, даже если игровое окно закрылось из-за ошибки.
                finally { if (!IsDisposed && !Disposing) { Show(); Activate(); } }
            }
        }

        /// <summary>Показывает настройки и обновляет меню после закрытия окна.</summary>
        private void OpenSettings(object sender, EventArgs e)
        {
            _sound.PlayClick();
            using (var settings = new Form2()) settings.ShowDialog(this);
            _sound.SetVolume(VolumeSetting); // Применяем выбранную громкость к кнопкам.
            ShowSettings();
        }

        /// <summary>Выводит размер поля, сложность и режим мин одной строкой.</summary>
        private void ShowSettings()
        {
            string difficulty = BotDifficultySetting == 2 ? "Сложно" : BotDifficultySetting == 0 ? "Легко" : "Средне";
            string mines = UseMinesSetting ? "С минами" : "Без мин";
            lblSettings.Text = $"{BoardSizeSetting} × {BoardSizeSetting}      •      {difficulty}      •      {mines}";
        }

        /// <summary>Освобождает звуки главного меню при выходе.</summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _sound?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
