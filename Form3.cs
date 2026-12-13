using System;
using System.Drawing;
using System.Windows.Forms;
using SeaBattleApp.Audio;

namespace SeaBattleApp
{
    /// <summary>Показывает результат партии и предлагает сыграть ещё раз.</summary>
    public partial class Form3 : Form
    {
        /// <summary>Создаёт окно с готовой разметкой без данных конкретной партии.</summary>
        public Form3()
        {
            InitializeComponent();
        }

        /// <summary>Подключает оформление и звук обеих кнопок.</summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            SeaBattleApp.UI.ButtonSkin.Attach(this);
            // У кнопок разные ответы для Form4, но звук нажатия одинаковый.
            btnRetry.Click += ResultClick;
            btnOk.Click += ResultClick;
        }

        /// <summary>Заполняет окно результатом боя, числом выстрелов и количеством уцелевших кораблей.</summary>
        public Form3(bool victory, int shots, int playerLeft, int enemyLeft) : this()
        {
            lblTitle.Text = victory ? "ПОБЕДА" : "ПОРАЖЕНИЕ";
            // Зелёный цвет означает победу, красный — поражение.
            lblTitle.ForeColor = victory ? Color.FromArgb(52, 211, 153) : Color.FromArgb(255, 137, 114);
            lblStats.Text = $"Всего выстрелов за бой   {shots}"; // Учитываем выстрелы обеих сторон.
            lblPlayer.Text = $"Твои корабли в строю   {playerLeft}";
            lblEnemy.Text = $"Корабли противника в строю   {enemyLeft}";
        }

        /// <summary>Проигрывает звук кнопки, которую выбрал игрок.</summary>
        private void ResultClick(object sender, EventArgs e)
        {
            using (var sound = new SoundService(Form1.VolumeSetting, false)) sound.PlayClick();
        }
    }
}
