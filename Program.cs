using System;
using System.Windows.Forms;
using SeaBattleApp.Audio;

namespace SeaBattleApp
{
    /// <summary>Точка входа в игру.</summary>
    internal static class Program
    {
        /// <summary>Открывает главное меню и запускает обработку событий Windows Forms.</summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles(); // Используем стиль элементов Windows.
            Application.SetCompatibleTextRenderingDefault(false);
            try { Application.Run(new Form1()); } // Игра работает, пока открыта Form1.
            // Даже при ошибке освобождаем общий звук нажатия кнопок.
            finally { SoundService.Shutdown(); }
        }
    }
}
