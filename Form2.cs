using System;
using System.ComponentModel;
using System.Windows.Forms;
using SeaBattleApp.Audio;

namespace SeaBattleApp
{
    /// <summary>Окно выбора размера поля, сложности, мин и громкости.</summary>
    public partial class Form2 : Form
    {
        /// <summary>Создаёт элементы окна настроек.</summary>
        public Form2()
        {
            InitializeComponent();
        }

        /// <summary>Показывает текущие настройки и подключает кнопки.</summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // В конструкторе не подключаем игровые события.
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            SeaBattleApp.UI.ButtonSkin.Attach(this);
            cmbSize.SelectedIndex = Form1.BoardSizeSetting == 17 ? 1 : 0; // Первый пункт — 12×12, второй — 17×17.
            chkMines.Checked = Form1.UseMinesSetting;
            // Ограничиваем индекс диапазоном от 0 до 2. Всего три уровня сложности.
            cmbDiff.SelectedIndex = Math.Max(0, Math.Min(2, Form1.BotDifficultySetting));
            trkVol.Value = Math.Max(0, Math.Min(100, Form1.VolumeSetting));
            lblVolumeValue.Text = trkVol.Value + " %";
            // При перемещении ползунка сразу меняем подпись с процентами.
            trkVol.ValueChanged += (s, args) => lblVolumeValue.Text = trkVol.Value + " %";
            btnSave.Click += SaveSettings;
            // При отмене только воспроизводим звук. Введённые значения не сохраняются.
            btnCancel.Click += (s, args) => PlayClick();
        }

        /// <summary>Запоминает выбранные значения для следующих партий.</summary>
        private void SaveSettings(object sender, EventArgs e)
        {
            Form1.BoardSizeSetting = cmbSize.SelectedIndex == 1 ? 17 : 12;
            Form1.UseMinesSetting = chkMines.Checked; // Галочка означает, что мины включены.
            Form1.BotDifficultySetting = cmbDiff.SelectedIndex;
            Form1.VolumeSetting = trkVol.Value; // Берём число с ползунка.
            PlayClick();
        }

        /// <summary>Воспроизводит щелчок с текущей громкостью.</summary>
        private static void PlayClick()
        {
            using (var sound = new SoundService(Form1.VolumeSetting, false)) sound.PlayClick();
        }
    }
}
